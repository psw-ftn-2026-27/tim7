import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { marked } from 'marked';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { BlogCategory, BlogDto, BlogVoteType } from '../../api/social-api-types';
import { BlogComments, CommentEdit } from '../blog-comments/blog-comments';
import { BlogReading } from '../blog-reading';
import { BlogSections } from '../blog-sections/blog-sections';

@Component({
  imports: [BlogComments, BlogSections, RouterLink],
  selector: 'app-blog-detail',
  styleUrl: './blog-detail.scss',
  templateUrl: './blog-detail.html',
})
export class BlogDetail {
  private readonly blogReading = inject(BlogReading);
  protected readonly auth = inject(Auth);

  readonly id = input.required<string>();

  protected readonly detail = httpResource<BlogDto>(() => `/api/social/blogs/${this.id()}`);

  protected readonly descriptionHtml = computed(() =>
    marked.parse(this.detail.value()?.description ?? '', { async: false }),
  );

  // How the reader sees each category.
  private readonly categoryLabels: Record<BlogCategory, string> = {
    Food: 'hrana',
    Nightlife: 'izlasci',
    Culture: 'kultura',
    Nature: 'priroda',
    Accommodation: 'smeštaj',
  };

  // The blog's categories as the reader sees them; empty when the blog has none.
  protected readonly categoryNames = computed(() =>
    (this.detail.value()?.categories ?? [])
      .map((category) => this.categoryLabels[category])
      .join(', '),
  );

  protected readonly error = signal<string | null>(null);

  protected readonly pending = signal(false);

  protected async add(text: string): Promise<void> {
    this.error.set(null);
    try {
      await this.blogReading.addComment(this.id(), { text });
      this.detail.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not add the comment.'));
    }
  }

  protected async edit(edit: CommentEdit): Promise<void> {
    this.error.set(null);
    try {
      await this.blogReading.updateComment(this.id(), edit.commentId, { text: edit.text });
      this.detail.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not update the comment.'));
      // A rejected change may mean the edit window closed; reloading hides the buttons.
      this.detail.reload();
    }
  }

  protected async remove(commentId: string): Promise<void> {
    this.error.set(null);
    try {
      await this.blogReading.deleteComment(this.id(), commentId);
      this.detail.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not delete the comment.'));
      // A rejected change may mean the edit window closed; reloading hides the buttons.
      this.detail.reload();
    }
  }

  protected async vote(type: BlogVoteType): Promise<void> {
    this.error.set(null);
    this.pending.set(true);
    try {
      await this.blogReading.vote(this.id(), { type });
      this.detail.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not save the vote.'));
    } finally {
      this.pending.set(false);
    }
  }
}

import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { marked } from 'marked';
import { Auth } from '../../../../core/auth/auth';
import { Map, MapPin } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { BlogCategory, BlogDto, BlogVoteType } from '../../api/social-api-types';
import { BlogComments, CommentEdit } from '../blog-comments/blog-comments';
import { BlogReading } from '../blog-reading';
import { BlogSections } from '../blog-sections/blog-sections';

@Component({
  imports: [BlogComments, BlogSections, Map, RouterLink],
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

  // The position of the section a tour blog shows, counted from zero. It is kept outside the
  // resource, so the reload after a vote or a comment leaves the reader on the same section.
  protected readonly shownSection = signal(0);

  // The path grows as the reader moves on: only the key points up to the shown section, in the
  // order of the tour. A key point that is not public has no location, so it gets no pin.
  protected readonly pins = computed<MapPin[]>(() => {
    const sections = this.detail.value()?.sections ?? [];
    const pins: MapPin[] = [];
    for (const section of sections.slice(0, this.shownSection() + 1)) {
      if (section.location) {
        pins.push({
          latitude: section.location.latitude,
          longitude: section.location.longitude,
          label: section.keyPointName,
        });
      }
    }
    return pins;
  });

  protected readonly error = signal<string | null>(null);

  protected readonly pending = signal(false);

  protected previousSection(): void {
    this.shownSection.update((position) => position - 1);
  }

  protected nextSection(): void {
    this.shownSection.update((position) => position + 1);
  }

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

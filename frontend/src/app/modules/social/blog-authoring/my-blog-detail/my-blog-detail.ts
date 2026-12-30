import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { marked } from 'marked';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { serverMessage } from '../../../../shared/util/server-message';
import { BlogCategory, BlogDto } from '../../api/social-api-types';
import { BlogSections } from '../../blog-reading/blog-sections/blog-sections';
import { BlogAuthoring } from '../blog-authoring';

@Component({
  imports: [BlogSections, FormField, ImagePicker, RouterLink],
  selector: 'app-my-blog-detail',
  styleUrl: './my-blog-detail.scss',
  templateUrl: './my-blog-detail.html',
})
export class MyBlogDetail {
  private readonly blogAuthoring = inject(BlogAuthoring);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly detail = httpResource<BlogDto>(() => `/api/social/blogs/mine/${this.id()}`);

  protected readonly descriptionHtml = computed(() =>
    marked.parse(this.detail.value()?.description ?? '', { async: false }),
  );

  // The sections of a tour blog stand in for its description, so the description is optional.
  protected readonly isTourBlog = computed(() => (this.detail.value()?.sections ?? []).length > 0);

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

  protected readonly editing = signal(false);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = form(
    signal({
      title: '',
      description: '',
      city: '',
      food: false,
      nightlife: false,
      culture: false,
      nature: false,
      accommodation: false,
    }),
    (path) => {
      required(path.title, { message: 'Title is required.' });
      required(path.description, {
        message: 'Description is required.',
        when: () => !this.isTourBlog(),
      });
    },
  );

  // Addresses of the blog's current images that the author keeps, and newly picked files.
  protected readonly keptImages = signal<string[]>([]);
  protected readonly newImages = signal<File[]>([]);
  protected readonly newImagesValid = signal(true);

  protected startEdit(blog: BlogDto): void {
    this.error.set(null);
    this.form().reset({
      title: blog.title,
      description: blog.description,
      city: blog.city ?? '',
      food: blog.categories.includes('Food'),
      nightlife: blog.categories.includes('Nightlife'),
      culture: blog.categories.includes('Culture'),
      nature: blog.categories.includes('Nature'),
      accommodation: blog.categories.includes('Accommodation'),
    });
    this.keptImages.set(blog.images);
    this.newImages.set([]);
    this.newImagesValid.set(true);
    this.editing.set(true);
  }

  protected removeImage(address: string): void {
    this.keptImages.update((images) => images.filter((image) => image !== address));
  }

  // Only a tour blog can be saved with an empty description field, which means it has none.
  private description(): string | null {
    const description = this.form.description().value();
    return description === '' ? null : description;
  }

  // An empty city field means the blog has no city.
  private city(): string | null {
    const city = this.form.city().value();
    return city === '' ? null : city;
  }

  // The checked categories, in the order of the list; none checked means the blog has no category.
  private categories(): BlogCategory[] {
    const categories: BlogCategory[] = [];
    if (this.form.food().value()) {
      categories.push('Food');
    }
    if (this.form.nightlife().value()) {
      categories.push('Nightlife');
    }
    if (this.form.culture().value()) {
      categories.push('Culture');
    }
    if (this.form.nature().value()) {
      categories.push('Nature');
    }
    if (this.form.accommodation().value()) {
      categories.push('Accommodation');
    }
    return categories;
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.blogAuthoring.edit(
        this.id(),
        {
          title: this.form.title().value(),
          description: this.description(),
          city: this.city(),
          categories: this.categories(),
          keptImages: this.keptImages(),
        },
        this.newImages(),
      );
      await this.router.navigate(['/social/mine']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not save the changes.'));
    } finally {
      this.pending.set(false);
    }
  }
}

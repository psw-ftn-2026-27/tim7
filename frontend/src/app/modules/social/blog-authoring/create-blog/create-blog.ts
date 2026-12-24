import { Component, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { serverMessage } from '../../../../shared/util/server-message';
import { BlogCategory } from '../../api/social-api-types';
import { BlogAuthoring } from '../blog-authoring';

@Component({
  imports: [FormField, ImagePicker],
  selector: 'app-create-blog',
  styleUrl: './create-blog.scss',
  templateUrl: './create-blog.html',
})
export class CreateBlog {
  private readonly blogAuthoring = inject(BlogAuthoring);
  private readonly router = inject(Router);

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
      required(path.description, { message: 'Description is required.' });
    },
  );

  protected readonly images = signal<File[]>([]);
  protected readonly imagesValid = signal(true);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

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
      await this.blogAuthoring.create(
        {
          title: this.form.title().value(),
          description: this.form.description().value(),
          city: this.city(),
          categories: this.categories(),
        },
        this.images(),
      );
      await this.router.navigate(['/social/mine']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the blog.'));
    } finally {
      this.pending.set(false);
    }
  }
}

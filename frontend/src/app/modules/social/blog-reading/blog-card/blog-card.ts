import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { marked } from 'marked';
import { BlogCategory, BlogDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-blog-card',
  styleUrl: './blog-card.scss',
  templateUrl: './blog-card.html',
})
export class BlogCard {
  readonly blog = input.required<BlogDto>();

  // Why the blog stands out in a city's list ("pratiš autora"); null shows the card plainly.
  readonly reason = input<string | null>(null);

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
    this.blog()
      .categories.map((category) => this.categoryLabels[category])
      .join(', '),
  );

  // The day the blog was written, without the time.
  protected readonly createdOn = computed(() => this.blog().createdAt.slice(0, 10));

  // The images of a tour blog stand in its sections, in the order of the tour; an ordinary blog
  // has no sections, only images of its own.
  protected readonly images = computed(() => [
    ...this.blog().images,
    ...this.blog().sections.flatMap((section) => section.images),
  ]);

  protected readonly descriptionHtml = computed(() =>
    marked.parse(this.blog().description, { async: false }),
  );
}

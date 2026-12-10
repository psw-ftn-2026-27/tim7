import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { BlogCategory, BlogDto, BlogFilterDto, CityBlogDto } from '../../api/social-api-types';
import { BlogCard } from '../blog-card/blog-card';

@Component({
  imports: [BlogCard, FormField, RouterLink],
  selector: 'app-blog-list',
  styleUrl: './blog-list.scss',
  templateUrl: './blog-list.html',
})
export class BlogList {
  protected readonly auth = inject(Auth);

  // An empty category means "all categories".
  protected readonly form = form(signal({ city: '', category: '' as BlogCategory | '' }));

  // The city the reader submitted; an empty city means the list of all published blogs.
  protected readonly searchedCity = signal('');

  // The category the reader submitted together with the city; null means the list is not filtered.
  protected readonly filter = signal<BlogFilterDto>({ category: null });

  // Reads all published blogs only while no city is submitted.
  protected readonly blogs = httpResource<PageResult<BlogDto>>(() => {
    if (this.searchedCity() !== '') {
      return undefined;
    }
    const params = new URLSearchParams();
    const category = this.filter().category;
    if (category !== null) {
      params.set('category', category);
    }
    params.set('page', '1');
    params.set('pageSize', '20');
    return `/api/social/blogs/visible?${params}`;
  });

  // Reads the submitted city's blogs, each with the section it belongs to.
  protected readonly cityBlogs = httpResource<PageResult<CityBlogDto>>(() => {
    const city = this.searchedCity();
    if (city === '') {
      return undefined;
    }
    const params = new URLSearchParams();
    params.set('city', city);
    const category = this.filter().category;
    if (category !== null) {
      params.set('category', category);
    }
    params.set('page', '1');
    params.set('pageSize', '20');
    return `/api/social/blogs/by-city?${params}`;
  });

  // The city and the category apply together, when the reader clicks Show.
  protected search(event: Event): void {
    event.preventDefault();
    this.searchedCity.set(this.form.city().value().trim());
    const category = this.form.category().value();
    this.filter.set({ category: category === '' ? null : category });
  }

  // Why a blog stands out in the city's list; blogs in the Other section get no reason.
  protected reason(cityBlog: CityBlogDto): string | null {
    switch (cityBlog.section) {
      case 'Followed':
        return 'pratiš autora';
      case 'Club':
        return `član kluba ${cityBlog.clubName}`;
      case 'Local':
        return 'lokalac';
      case 'Other':
        return null;
    }
  }
}

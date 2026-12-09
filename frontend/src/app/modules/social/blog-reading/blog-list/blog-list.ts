import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { BlogDto, CityBlogDto } from '../../api/social-api-types';
import { BlogCard } from '../blog-card/blog-card';

@Component({
  imports: [BlogCard, FormField, RouterLink],
  selector: 'app-blog-list',
  styleUrl: './blog-list.scss',
  templateUrl: './blog-list.html',
})
export class BlogList {
  protected readonly auth = inject(Auth);

  protected readonly form = form(signal({ city: '' }));

  // The city the reader submitted; an empty city means the list of all published blogs.
  protected readonly searchedCity = signal('');

  // Reads all published blogs only while no city is submitted.
  protected readonly blogs = httpResource<PageResult<BlogDto>>(() =>
    this.searchedCity() === '' ? '/api/social/blogs/visible?page=1&pageSize=20' : undefined,
  );

  // Reads the submitted city's blogs, each with the section it belongs to.
  protected readonly cityBlogs = httpResource<PageResult<CityBlogDto>>(() => {
    const city = this.searchedCity();
    if (city === '') {
      return undefined;
    }
    return `/api/social/blogs/by-city?city=${encodeURIComponent(city)}&page=1&pageSize=20`;
  });

  protected search(event: Event): void {
    event.preventDefault();
    this.searchedCity.set(this.form.city().value().trim());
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

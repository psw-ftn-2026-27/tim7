import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { BlogCategory, BlogDto, CreateBlogDto, EditBlogDto } from '../api/social-api-types';

const BASE_URL = '/api/social/blogs';

@Injectable({ providedIn: 'root' })
export class BlogAuthoring {
  private readonly http = inject(HttpClient);

  async create(dto: CreateBlogDto, images: File[]): Promise<BlogDto> {
    const body = blogFormData(dto.title, dto.description, dto.city, dto.categories, images);
    return firstValueFrom(this.http.post<BlogDto>(BASE_URL, body));
  }

  async edit(id: string, dto: EditBlogDto, images: File[]): Promise<void> {
    const body = blogFormData(dto.title, dto.description, dto.city, dto.categories, images);
    for (const address of dto.keptImages ?? []) {
      body.append('KeptImages', address);
    }
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, body));
  }

  async publish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, {}));
  }

  async archive(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/archive`, {}));
  }
}

// A blog carries files, so it travels as multipart/form-data instead of JSON:
// every DTO field under the name the server binds, and the images as files next to them.
// A blog without a city leaves the City field out, which the server binds as null;
// a tour blog without a description does the same with the Description field.
// Each category travels as its own Categories field; a blog without a category sends none.
function blogFormData(
  title: string,
  description: string | null,
  city: string | null,
  categories: BlogCategory[] | null,
  images: File[],
): FormData {
  const body = new FormData();
  body.append('Title', title);
  if (description !== null) {
    body.append('Description', description);
  }
  if (city !== null) {
    body.append('City', city);
  }
  for (const category of categories ?? []) {
    body.append('Categories', category);
  }
  for (const image of images) {
    body.append('images', image);
  }
  return body;
}

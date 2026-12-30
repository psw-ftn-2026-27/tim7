import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  PlaceImageDto,
  RenameTourBlogDto,
  UnplaceImageDto,
  WriteSentenceDto,
} from '../api/social-api-types';

const BASE_URL = '/api/social/tour-blogs';

// A prepared blog is addressed by the tour execution it came from.
@Injectable({ providedIn: 'root' })
export class TourBlogPreparation {
  private readonly http = inject(HttpClient);

  async rename(tourExecutionId: string, dto: RenameTourBlogDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${tourExecutionId}/title`, dto));
  }

  // Images are files, so they travel as multipart/form-data instead of JSON.
  async addImages(tourExecutionId: string, images: File[]): Promise<void> {
    const body = new FormData();
    for (const image of images) {
      body.append('images', image);
    }
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tourExecutionId}/images`, body));
  }

  async placeImage(tourExecutionId: string, dto: PlaceImageDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tourExecutionId}/images/place`, dto));
  }

  async unplaceImage(tourExecutionId: string, dto: UnplaceImageDto): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${tourExecutionId}/images/unplace`, dto),
    );
  }

  async writeSentence(
    tourExecutionId: string,
    keyPointId: string,
    dto: WriteSentenceDto,
  ): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(`${BASE_URL}/${tourExecutionId}/sections/${keyPointId}/sentence`, dto),
    );
  }

  async removeSection(tourExecutionId: string, keyPointId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${BASE_URL}/${tourExecutionId}/sections/${keyPointId}`),
    );
  }

  // Returns the ID of the new, published blog.
  async publish(tourExecutionId: string): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${tourExecutionId}/publish`, {}));
  }
}

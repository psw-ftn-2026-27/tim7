import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  RecordLocationSearchDto,
  SaveReviewDto,
  SendMessageDto,
  StartTourDto,
} from '../api/exploration-api-types';

// Starting a tour is served by the backend's TourExecutionTracking group, and writing a review
// by its TourReviewing group, but both commands run from the tour detail page, so they live here.
@Injectable({ providedIn: 'root' })
export class TourBrowsing {
  private readonly http = inject(HttpClient);

  // Returns the id of the session: a new one, or the existing one when this tour is already active.
  async startTour(dto: StartTourDto): Promise<string> {
    return firstValueFrom(this.http.post<string>('/api/exploration/tour-executions', dto));
  }

  async sendMessage(tourId: string, dto: SendMessageDto): Promise<string> {
    return firstValueFrom(
      this.http.post<string>(`/api/exploration/tours/${tourId}/chat/messages`, dto),
    );
  }

  async deleteMessage(tourId: string, messageId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`/api/exploration/tours/${tourId}/chat/messages/${messageId}`),
    );
  }

  async mute(tourId: string, userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`/api/exploration/tours/${tourId}/chat/muted/${userId}`, null),
    );
  }

  async unmute(tourId: string, userId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`/api/exploration/tours/${tourId}/chat/muted/${userId}`),
    );
  }

  async recordLocationSearch(dto: RecordLocationSearchDto): Promise<void> {
    await firstValueFrom(this.http.post<void>('/api/exploration/tours/location-searches', dto));
  }

  // Returns the id of the new review.
  async writeReview(tourId: string, dto: SaveReviewDto, images: File[]): Promise<string> {
    return firstValueFrom(
      this.http.post<string>(
        `/api/exploration/tours/${tourId}/reviews/mine`,
        reviewFormData(dto, images),
      ),
    );
  }

  // Without new images the review keeps its current ones; new images replace all of them.
  async editReview(tourId: string, dto: SaveReviewDto, images: File[]): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(
        `/api/exploration/tours/${tourId}/reviews/mine`,
        reviewFormData(dto, images),
      ),
    );
  }
}

// A review carries files, so it travels as multipart/form-data instead of JSON:
// every field under the name the server binds, and each image as a file next to them.
function reviewFormData(dto: SaveReviewDto, images: File[]): FormData {
  const body = new FormData();
  body.append('Rating', String(dto.rating));
  body.append('Comment', dto.comment);
  for (const image of images) {
    body.append('images', image);
  }
  return body;
}

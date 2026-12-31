import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreatePostcardDto } from '../api/exploration-api-types';

const BASE_URL = '/api/exploration/postcards';

@Injectable({ providedIn: 'root' })
export class PostcardSending {
  private readonly http = inject(HttpClient);

  // Returns the new postcard's id, which is the end of its link.
  async create(
    tourId: string,
    keyPointId: string,
    dto: CreatePostcardDto,
    photo: File | null,
  ): Promise<string> {
    return firstValueFrom(
      this.http.post<string>(
        `${BASE_URL}/tours/${tourId}/key-points/${keyPointId}`,
        postcardFormData(dto, photo),
      ),
    );
  }

  // The server records only the first opening, and never one by the tourist who made the postcard.
  async recordOpening(postcardId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${postcardId}/open`, null));
  }
}

// A postcard may carry a photo, so it travels as multipart/form-data instead of JSON.
// Both text fields are always sent; an empty one means that the tourist entered nothing.
function postcardFormData(dto: CreatePostcardDto, photo: File | null): FormData {
  const body = new FormData();
  body.append('Excerpt', dto.excerpt ?? '');
  body.append('Message', dto.message ?? '');
  if (photo !== null) {
    body.append('photo', photo);
  }
  return body;
}

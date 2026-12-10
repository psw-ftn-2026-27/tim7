import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/social/clubs/outings';

@Injectable({ providedIn: 'root' })
export class ClubOutingRegistration {
  private readonly http = inject(HttpClient);

  async register(outingId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${outingId}/register`, null));
  }

  async unregister(outingId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${outingId}/unregister`, null));
  }
}

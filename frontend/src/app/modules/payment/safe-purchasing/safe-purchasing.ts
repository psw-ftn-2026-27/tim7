import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/payment/safe-purchases';

@Injectable({ providedIn: 'root' })
export class SafePurchasing {
  private readonly http = inject(HttpClient);

  async abandon(tourId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tourId}/abandonment`, null));
  }
}

import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/payment/safe-purchase-tours';

@Injectable({ providedIn: 'root' })
export class SafePurchaseManagement {
  private readonly http = inject(HttpClient);

  async turnOn(tourId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tourId}/turn-on`, null));
  }

  async turnOff(tourId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tourId}/turn-off`, null));
  }
}

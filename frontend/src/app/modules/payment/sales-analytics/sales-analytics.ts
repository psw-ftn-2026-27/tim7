import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AcceptPromotionDto } from '../api/payment-api-types';

@Injectable({ providedIn: 'root' })
export class SalesAnalytics {
  private readonly http = inject(HttpClient);

  async acceptPromotion(dto: AcceptPromotionDto): Promise<void> {
    await firstValueFrom(this.http.post<string>('/api/payment/promotions', dto));
  }
}

import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DiscountInputDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/discounts';

@Injectable({ providedIn: 'root' })
export class DiscountManagement {
  private readonly http = inject(HttpClient);

  async create(dto: DiscountInputDto): Promise<void> {
    await firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async change(discountId: string, dto: DiscountInputDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${discountId}`, dto));
  }

  async delete(discountId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${discountId}`));
  }

  async endEarly(discountId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${discountId}/early-end`, null));
  }
}

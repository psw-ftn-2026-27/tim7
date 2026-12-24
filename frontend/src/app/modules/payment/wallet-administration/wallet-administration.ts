import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DepositDto, RejectRequestDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/wallets';
const TOP_UP_REQUESTS_URL = '/api/payment/top-up-requests';

@Injectable({ providedIn: 'root' })
export class WalletAdministration {
  private readonly http = inject(HttpClient);

  async deposit(userId: string, dto: DepositDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${userId}/deposits`, dto));
  }

  async reverse(userId: string, transactionId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${userId}/deposits/${transactionId}/reversal`, null),
    );
  }

  async approveRequest(requestId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${TOP_UP_REQUESTS_URL}/${requestId}/approval`, null));
  }

  async rejectRequest(requestId: string, dto: RejectRequestDto): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${TOP_UP_REQUESTS_URL}/${requestId}/rejection`, dto),
    );
  }
}

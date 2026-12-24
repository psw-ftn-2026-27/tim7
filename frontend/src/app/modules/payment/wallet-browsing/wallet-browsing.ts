import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RequestTopUpDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/wallet';
const TOP_UP_REQUESTS_URL = '/api/payment/top-up-requests';

@Injectable({ providedIn: 'root' })
export class WalletBrowsing {
  private readonly http = inject(HttpClient);

  async openWallet(): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, {}));
  }

  async requestTopUp(dto: RequestTopUpDto): Promise<void> {
    await firstValueFrom(this.http.post<string>(TOP_UP_REQUESTS_URL, dto));
  }

  async withdrawRequest(requestId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${TOP_UP_REQUESTS_URL}/${requestId}/withdrawal`, null),
    );
  }
}

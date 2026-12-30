import { Component, input } from '@angular/core';
import { ExpiringSafePurchaseDto } from '../../api/payment-api-types';

@Component({
  selector: 'app-expiring-safe-purchases',
  templateUrl: './expiring-safe-purchases.html',
  styleUrl: './expiring-safe-purchases.scss',
})
export class ExpiringSafePurchases {
  readonly purchases = input.required<ExpiringSafePurchaseDto[]>();

  // Less than 24 hours are left, for example "5 h 20 min".
  protected timeLeft(deadline: string): string {
    const totalMinutes = Math.floor((new Date(deadline).getTime() - Date.now()) / 60_000);
    if (totalMinutes < 1) {
      return 'less than a minute';
    }
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    return hours === 0 ? `${minutes} min` : `${hours} h ${minutes} min`;
  }
}

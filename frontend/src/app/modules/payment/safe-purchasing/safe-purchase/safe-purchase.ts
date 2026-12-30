import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ExpiringSafePurchaseDto,
  PricePointDto,
  SafePurchaseDto,
} from '../../api/payment-api-types';
import { ExpiringSafePurchases } from '../expiring-safe-purchases/expiring-safe-purchases';
import { SafePurchasing } from '../safe-purchasing';

@Component({
  imports: [ExpiringSafePurchases],
  selector: 'app-safe-purchase',
  templateUrl: './safe-purchase.html',
  styleUrl: './safe-purchase.scss',
})
export class SafePurchase {
  private readonly safePurchasing = inject(SafePurchasing);

  readonly tourId = input.required<string>();

  protected readonly purchase = httpResource<SafePurchaseDto>(
    () => `/api/payment/safe-purchases/${this.tourId()}`,
  );

  protected readonly expiringPurchases = httpResource<ExpiringSafePurchaseDto[]>(
    () => '/api/payment/safe-purchases/expiring',
  );

  // The page warns only about its own tour; the Payment home page warns about all of them.
  protected readonly ownExpiringPurchases = computed(() =>
    this.expiringPurchases.hasValue()
      ? this.expiringPurchases.value().filter((purchase) => purchase.tourId === this.tourId())
      : [],
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly abandonOpen = signal(false);
  // The point of the price path the tourist has chosen; null until the first click.
  protected readonly selectedPoint = signal<PricePointDto | null>(null);

  // The price path starts with no completed key points, so it has one point more than the tour.
  protected readonly totalKeyPoints = computed(() => {
    const progress = this.purchase.hasValue() ? this.purchase.value().progress : null;
    return progress === null ? 0 : progress.pricePath.length - 1;
  });

  protected readonly isWholeTour = computed(() => {
    const progress = this.purchase.hasValue() ? this.purchase.value().progress : null;
    return progress !== null && progress.completedKeyPoints === this.totalKeyPoints();
  });

  // The purchase can no longer be abandoned and waits for the system to conclude it.
  protected readonly isDue = computed(
    () =>
      this.purchase.hasValue() &&
      (this.isWholeTour() || new Date(this.purchase.value().deadline).getTime() <= Date.now()),
  );

  protected loadError(): string {
    return serverMessage(this.purchase.error(), 'Could not load the safe purchase.');
  }

  protected formatMoment(value: string): string {
    return new Date(value).toLocaleString('en-GB', { dateStyle: 'short', timeStyle: 'short' });
  }

  // Without minutes, for example "13 days 4 h"; the warning shows them in the last 24 hours.
  protected timeLeft(deadline: string): string {
    const totalHours = Math.floor((new Date(deadline).getTime() - Date.now()) / 3_600_000);
    if (totalHours < 1) {
      return 'less than 1 h';
    }
    const days = Math.floor(totalHours / 24);
    const hours = totalHours % 24;
    if (days === 0) {
      return `${hours} h`;
    }
    return `${days === 1 ? '1 day' : `${days} days`} ${hours} h`;
  }

  protected selectPoint(point: PricePointDto): void {
    this.selectedPoint.set(point);
  }

  protected openAbandon(): void {
    this.error.set(null);
    this.abandonOpen.set(true);
  }

  protected closeAbandon(): void {
    this.abandonOpen.set(false);
  }

  // Reloads after a refusal too: the system may have concluded the purchase in the meantime.
  protected async abandon(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.safePurchasing.abandon(this.tourId());
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not give up on the tour.'));
    } finally {
      this.abandonOpen.set(false);
      this.purchase.reload();
      this.expiringPurchases.reload();
      this.pending.set(false);
    }
  }
}

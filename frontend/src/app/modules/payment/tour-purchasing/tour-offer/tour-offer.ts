import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TourOfferDto } from '../../api/payment-api-types';
import { TourPurchasing } from '../tour-purchasing';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-tour-offer',
  templateUrl: './tour-offer.html',
  styleUrl: './tour-offer.scss',
})
export class TourOffer {
  private readonly tourPurchasing = inject(TourPurchasing);

  readonly id = input.required<string>();

  protected readonly offer = httpResource<TourOfferDto>(
    () => `/api/payment/tours/${this.id()}/offer`,
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly added = signal(false);

  // The price the buyer pays: the discounted price while the tour is on a discount, otherwise the price.
  protected readonly payablePrice = computed(() => {
    const offer = this.offer.value();
    return offer === undefined ? null : (offer.discountedPrice ?? offer.price);
  });

  // The top-up request is offered only when the tour costs more than the wallet holds.
  protected readonly canRequestTopUp = computed(() => {
    const price = this.payablePrice();
    const offer = this.offer.value();
    return offer !== undefined && price !== null && price > offer.balance;
  });

  // The discount end is the moment it stops, so the last discounted day is the day before it.
  protected readonly discountLastDay = computed(() => {
    const end = this.offer.value()?.discountEnd;
    return end ? new Date(new Date(end).getTime() - 1).toLocaleDateString('en-GB') : '';
  });

  protected readonly requestOpen = signal(false);
  protected readonly requestError = signal<string | null>(null);
  protected readonly requestSent = signal(false);

  protected readonly requestForm = form(signal({ amount: null as number | null }), (path) => {
    required(path.amount, { message: 'Amount is required.' });
    min(path.amount, 1, { message: 'Amount must be at least 1.' });
    validate(path.amount, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? null
        : { kind: 'integer', message: 'Amount must be a whole number.' },
    );
  });

  protected async addToCart(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.added.set(false);
    try {
      await this.tourPurchasing.addToCart(this.id());
      this.offer.reload();
      this.added.set(true);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not add the tour to the cart.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Opens the form with the missing amount: the payable price minus the balance.
  protected openRequest(): void {
    const price = this.payablePrice();
    const offer = this.offer.value();
    const missing = offer === undefined || price === null ? null : price - offer.balance;
    this.requestError.set(null);
    this.requestSent.set(false);
    this.requestForm().reset({ amount: missing });
    this.requestOpen.set(true);
  }

  protected async requestTopUp(event: Event): Promise<void> {
    event.preventDefault();
    const amount = this.requestForm.amount().value();
    if (amount === null) {
      return;
    }
    this.pending.set(true);
    this.requestError.set(null);
    try {
      await this.tourPurchasing.requestTopUp({ amount, tourId: this.id() });
      this.requestOpen.set(false);
      this.requestSent.set(true);
    } catch (failure) {
      this.requestError.set(serverMessage(failure, 'Could not send the request.'));
    } finally {
      this.pending.set(false);
    }
  }
}

import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { serverMessage } from '../../../../shared/util/server-message';
import { SafePurchaseTourDto, SafePurchaseToursDto } from '../../api/payment-api-types';
import { SafePurchaseManagement } from '../safe-purchase-management';

@Component({
  selector: 'app-my-safe-purchase-tours',
  templateUrl: './my-safe-purchase-tours.html',
})
export class MySafePurchaseTours {
  private readonly safePurchaseManagement = inject(SafePurchaseManagement);

  protected readonly safePurchaseTours = httpResource<SafePurchaseToursDto>(
    () => '/api/payment/safe-purchase-tours/mine',
  );

  protected readonly pending = signal(false);
  // The error of a command and the message after a turn off, both shown above the table.
  protected readonly error = signal<string | null>(null);
  protected readonly turnedOffMessage = signal<string | null>(null);

  protected async turnOn(tour: SafePurchaseTourDto): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.turnedOffMessage.set(null);
    try {
      await this.safePurchaseManagement.turnOn(tour.tourId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not turn on safe purchase.'));
    } finally {
      this.safePurchaseTours.reload();
      this.pending.set(false);
    }
  }

  protected async turnOff(tour: SafePurchaseTourDto): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.turnedOffMessage.set(null);
    try {
      await this.safePurchaseManagement.turnOff(tour.tourId);
      this.turnedOffMessage.set(
        `Safe purchase is off for new purchases of ${tour.name}. Purchases already started finish under the same terms.`,
      );
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not turn off safe purchase.'));
    } finally {
      this.safePurchaseTours.reload();
      this.pending.set(false);
    }
  }
}

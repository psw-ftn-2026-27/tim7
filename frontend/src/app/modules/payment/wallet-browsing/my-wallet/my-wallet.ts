import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TopUpRequestDto, WalletDto } from '../../api/payment-api-types';
import { WalletBrowsing } from '../wallet-browsing';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-my-wallet',
  styleUrl: './my-wallet.scss',
  templateUrl: './my-wallet.html',
})
export class MyWallet {
  private readonly walletBrowsing = inject(WalletBrowsing);

  protected readonly opened = signal(false);
  protected readonly openFailed = signal(false);

  // The URL stays undefined until the wallet is opened, so the read waits for the command.
  protected readonly wallet = httpResource<WalletDto>(() =>
    this.opened() ? '/api/payment/wallet' : undefined,
  );

  protected readonly requests = httpResource<TopUpRequestDto[]>(
    () => '/api/payment/top-up-requests/mine',
  );

  protected readonly pending = signal(false);
  protected readonly requestOpen = signal(false);
  protected readonly requestError = signal<string | null>(null);
  protected readonly withdrawError = signal<string | null>(null);

  protected readonly requestForm = form(signal({ amount: null as number | null }), (path) => {
    required(path.amount, { message: 'Amount is required.' });
    min(path.amount, 1, { message: 'Amount must be at least 1.' });
    validate(path.amount, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? null
        : { kind: 'integer', message: 'Amount must be a whole number.' },
    );
  });

  constructor() {
    this.open();
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }

  protected openRequest(): void {
    this.requestError.set(null);
    this.requestForm().reset({ amount: null });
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
      await this.walletBrowsing.requestTopUp({ amount, tourId: null });
      this.requests.reload();
      this.requestForm().reset({ amount: null });
    } catch (failure) {
      this.requestError.set(serverMessage(failure, 'Could not send the request.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async withdraw(requestId: string): Promise<void> {
    this.pending.set(true);
    this.withdrawError.set(null);
    try {
      await this.walletBrowsing.withdrawRequest(requestId);
    } catch (failure) {
      this.withdrawError.set(serverMessage(failure, 'Could not withdraw the request.'));
    } finally {
      this.requests.reload();
      this.pending.set(false);
    }
  }

  private async open(): Promise<void> {
    try {
      await this.walletBrowsing.openWallet();
      this.opened.set(true);
    } catch {
      this.openFailed.set(true);
    }
  }
}

import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  PendingTopUpRequestDto,
  UserBalanceDto,
  UserDepositDto,
} from '../../api/payment-api-types';
import { WalletAdministration } from '../wallet-administration';

@Component({
  imports: [FormField],
  selector: 'app-user-wallets',
  styleUrl: './user-wallets.scss',
  templateUrl: './user-wallets.html',
})
export class UserWallets {
  private readonly walletAdministration = inject(WalletAdministration);

  private readonly pageSize = 20;

  // A request that waits longer than this is highlighted in the queue.
  private readonly overdueAfterMs = 2 * 60 * 60 * 1000;

  protected readonly pendingRequests = httpResource<PendingTopUpRequestDto[]>(
    () => '/api/payment/top-up-requests/pending',
  );
  // The error and the success of an approval or a rejection, both shown above the queue.
  protected readonly requestError = signal<string | null>(null);
  protected readonly requestSuccess = signal<string | null>(null);
  // The request whose rejection form is open below the queue; null while the form is closed.
  protected readonly rejecting = signal<PendingTopUpRequestDto | null>(null);
  // The server's message about the reason, shown under the reason field.
  protected readonly reasonError = signal<string | null>(null);

  protected readonly rejectForm = form(signal({ reason: '' }));

  protected readonly page = signal(1);
  // The text that was searched for in the e-mails; null while the full list is shown.
  protected readonly searchedEmail = signal<string | null>(null);

  protected readonly searchForm = form(signal({ email: '' }));

  // One resource reads both the full list and the search results: both return one page of users.
  protected readonly users = httpResource<PageResult<UserBalanceDto>>(() => {
    const email = this.searchedEmail();
    const paging = `page=${this.page()}&pageSize=${this.pageSize}`;
    return email === null
      ? `/api/payment/wallets?${paging}`
      : `/api/payment/wallets/search?query=${encodeURIComponent(email)}&${paging}`;
  });

  protected readonly lastPage = computed(() =>
    Math.max(1, Math.ceil((this.users.value()?.totalCount ?? 0) / this.pageSize)),
  );

  protected readonly selectedUser = signal<UserBalanceDto | null>(null);

  // The URL stays undefined until a user is selected, so the read does not fire before that.
  protected readonly deposits = httpResource<UserDepositDto[]>(() => {
    const user = this.selectedUser();
    return user === null ? undefined : `/api/payment/wallets/${user.userId}/deposits`;
  });
  protected readonly pending = signal(false);
  // The error and the success of a deposit or a reversal, both shown above the deposit form.
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);
  // The deposit whose reversal waits for confirmation; null while no question is open.
  protected readonly confirmingId = signal<string | null>(null);

  protected readonly form = form(signal({ amount: null as number | null }), (path) => {
    required(path.amount, { message: 'Amount is required.' });
    min(path.amount, 1, { message: 'Amount must be at least 1.' });
    validate(path.amount, ({ value }) =>
      value() === null || Number.isInteger(value())
        ? null
        : { kind: 'integer', message: 'Amount must be a whole number.' },
    );
  });

  protected search(event: Event): void {
    event.preventDefault();
    const email = this.searchForm.email().value().trim();
    if (email === '') {
      return;
    }
    this.page.set(1);
    this.searchedEmail.set(email);
  }

  protected clearSearch(): void {
    this.page.set(1);
    this.searchedEmail.set(null);
    this.searchForm().reset({ email: '' });
  }

  protected previousPage(): void {
    this.page.update((current) => current - 1);
  }

  protected nextPage(): void {
    this.page.update((current) => current + 1);
  }

  protected select(user: UserBalanceDto): void {
    this.error.set(null);
    this.success.set(null);
    this.confirmingId.set(null);
    this.selectedUser.set(user);
    this.form().reset({ amount: null });
  }

  protected async deposit(event: Event): Promise<void> {
    event.preventDefault();
    const user = this.selectedUser();
    const amount = this.form.amount().value();
    if (user === null || amount === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.walletAdministration.deposit(user.userId, { amount });
      this.users.reload();
      this.deposits.reload();
      this.form().reset({ amount: null });
      this.success.set(`Deposited ${amount} EC.`);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not deposit EC.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected askReverse(transactionId: string): void {
    this.confirmingId.set(transactionId);
  }

  protected cancelReverse(): void {
    this.confirmingId.set(null);
  }

  // Runs only after the administrator confirms the question in the deposit's row.
  protected async reverse(transactionId: string): Promise<void> {
    const user = this.selectedUser();
    if (user === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.walletAdministration.reverse(user.userId, transactionId);
      this.users.reload();
      this.deposits.reload();
      this.success.set('Deposit reversed.');
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not reverse the deposit.'));
    } finally {
      this.confirmingId.set(null);
      this.pending.set(false);
    }
  }

  protected async approve(request: PendingTopUpRequestDto): Promise<void> {
    this.pending.set(true);
    this.requestError.set(null);
    this.requestSuccess.set(null);
    try {
      await this.walletAdministration.approveRequest(request.id);
      this.users.reload();
      this.deposits.reload();
      this.requestSuccess.set(`Approved ${request.amount} EC for ${request.userName ?? '-'}.`);
    } catch (failure) {
      this.requestError.set(serverMessage(failure, 'Could not approve the request.'));
    } finally {
      this.pendingRequests.reload();
      this.pending.set(false);
    }
  }

  protected openReject(request: PendingTopUpRequestDto): void {
    this.requestError.set(null);
    this.requestSuccess.set(null);
    this.reasonError.set(null);
    this.rejectForm().reset({ reason: '' });
    this.rejecting.set(request);
  }

  protected cancelReject(): void {
    this.reasonError.set(null);
    this.rejecting.set(null);
  }

  protected async reject(event: Event): Promise<void> {
    event.preventDefault();
    const request = this.rejecting();
    if (request === null) {
      return;
    }
    const reason = this.rejectForm.reason().value();
    this.pending.set(true);
    this.requestError.set(null);
    this.requestSuccess.set(null);
    this.reasonError.set(null);
    try {
      await this.walletAdministration.rejectRequest(request.id, { reason });
      this.rejecting.set(null);
      this.pendingRequests.reload();
      this.requestSuccess.set(`Rejected the request of ${request.userName ?? '-'}.`);
    } catch (failure) {
      if (reason.trim() === '') {
        // The server refused the empty reason: the form stays open with the message under the field.
        this.reasonError.set(serverMessage(failure, 'Could not reject the request.'));
      } else {
        // The request no longer waits or does not exist: the message goes above the queue.
        this.rejecting.set(null);
        this.pendingRequests.reload();
        this.requestError.set(serverMessage(failure, 'Could not reject the request.'));
      }
    } finally {
      this.pending.set(false);
    }
  }

  // The waiting time is computed from the time the request was sent, when the queue is shown.
  protected waitingTime(createdAt: string): string {
    const minutes = Math.floor((Date.now() - new Date(createdAt).getTime()) / 60000);
    const hours = Math.floor(minutes / 60);
    return hours > 0 ? `${hours} h ${minutes % 60} min` : `${Math.max(0, minutes)} min`;
  }

  protected isOverdue(createdAt: string): boolean {
    return Date.now() - new Date(createdAt).getTime() > this.overdueAfterMs;
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}

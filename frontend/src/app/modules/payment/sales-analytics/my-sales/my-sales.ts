import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  AuthorProductDto,
  PromotionSuggestionDto,
  SalesAnalyticsDto,
} from '../../api/payment-api-types';
import { PromotionSuggestion } from '../promotion-suggestion/promotion-suggestion';
import { SalesAnalytics } from '../sales-analytics';

// Together with the rule that the end is not in the future, stops a mistyped year, such as 0002 or
// 9999, from asking the server for thousands of weeks.
const EARLIEST_START = '2020-01-01';

@Component({
  imports: [FormField, PromotionSuggestion, RouterLink],
  selector: 'app-my-sales',
  styleUrl: './my-sales.scss',
  templateUrl: './my-sales.html',
})
export class MySales {
  private readonly salesAnalytics = inject(SalesAnalytics);

  // The page opens with the last 30 days, today included, for all products ('').
  private readonly model = signal({
    from: this.utcDay(29),
    to: this.utcDay(0),
    productId: '',
  });

  // Days are yyyy-MM-dd strings, so comparing them as text compares them as dates.
  protected readonly form = form(this.model, (path) => {
    required(path.from, { message: 'Start date is required.' });
    required(path.to, { message: 'End date is required.' });
    validate(path.from, ({ value }) =>
      value() !== '' && value() < EARLIEST_START
        ? { kind: 'tooEarly', message: 'Start date cannot be before 01/01/2020.' }
        : null,
    );
    validate(path.to, ({ value }) =>
      value() > this.utcDay(0)
        ? { kind: 'inFuture', message: 'End date cannot be in the future.' }
        : null,
    );
    validate(path.from, ({ value }) => {
      const to = this.model().to;
      return value() !== '' && to !== '' && value() > to
        ? { kind: 'afterEnd', message: 'Start date cannot be after the end date.' }
        : null;
    });
  });

  protected readonly products = httpResource<AuthorProductDto[]>(
    () => '/api/payment/sales-analytics/products',
  );

  // Reloads whenever the form changes. An invalid form returns undefined, which means "do not read".
  protected readonly analytics = httpResource<SalesAnalyticsDto>(() => {
    if (!this.form().valid()) {
      return undefined;
    }
    const { from, to, productId } = this.model();
    const params = new URLSearchParams({ from, to });
    if (productId !== '') {
      params.set('productId', productId);
    }
    return `/api/payment/sales-analytics?${params}`;
  });

  // Computed apart from the resource: when only the product changes, the text stays the same, so the
  // suggestion is not read again.
  protected readonly suggestionUrl = computed(() => {
    if (!this.form().valid()) {
      return undefined;
    }
    const { from, to } = this.model();
    return `/api/payment/promotions/suggestion?${new URLSearchParams({ from, to })}`;
  });

  protected readonly suggestion = httpResource<PromotionSuggestionDto>(() => this.suggestionUrl());

  protected readonly pending = signal(false);
  // What the last acceptance did; both stay visible while the suggestion reloads.
  protected readonly accepted = signal(false);
  protected readonly acceptError = signal<string | null>(null);

  private readonly highestRevenue = computed(() =>
    this.analytics.hasValue()
      ? Math.max(0, ...this.analytics.value().weeklyRevenues.map((week) => week.revenue))
      : 0,
  );

  // Also called when a date changes, because the messages belong to the previous period.
  protected clearMessages(): void {
    this.accepted.set(false);
    this.acceptError.set(null);
  }

  // A rejected suggestion is outdated, so it is read again after a failure too.
  protected async acceptPromotion(productIds: string[]): Promise<void> {
    this.pending.set(true);
    this.clearMessages();
    try {
      await this.salesAnalytics.acceptPromotion({ productIds });
      this.accepted.set(true);
    } catch (failure) {
      this.acceptError.set(serverMessage(failure, 'Could not accept the suggestion.'));
    } finally {
      this.suggestion.reload();
      this.pending.set(false);
    }
  }

  protected analyticsError(): string {
    return serverMessage(this.analytics.error(), 'Could not load your sales.');
  }

  // The week with the highest revenue has a full bar; when every week is 0, no bar is drawn.
  protected barWidth(revenue: number): number {
    return this.highestRevenue() === 0 ? 0 : (revenue / this.highestRevenue()) * 100;
  }

  // The server sends a day without a time, which Date reads as UTC, so it is shown in UTC too.
  protected formatDay(day: string): string {
    return new Date(day).toLocaleDateString('en-GB', { timeZone: 'UTC' });
  }

  protected formatNumber(value: number): string {
    return value.toLocaleString('en-GB', { maximumFractionDigits: 2 });
  }

  // The server counts days in UTC. Returns the UTC day the given number of days ago, as yyyy-MM-dd.
  private utcDay(daysAgo: number): string {
    const day = new Date();
    day.setUTCDate(day.getUTCDate() - daysAgo);
    return day.toISOString().slice(0, 10);
  }
}

import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { serverMessage } from '../../../../shared/util/server-message';
import { AuthorProductDto, SalesAnalyticsDto } from '../../api/payment-api-types';

// Together with the rule that the end is not in the future, stops a mistyped year, such as 0002 or
// 9999, from asking the server for thousands of weeks.
const EARLIEST_START = '2020-01-01';

@Component({
  imports: [FormField],
  selector: 'app-my-sales',
  styleUrl: './my-sales.scss',
  templateUrl: './my-sales.html',
})
export class MySales {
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

  private readonly highestRevenue = computed(() =>
    this.analytics.hasValue()
      ? Math.max(0, ...this.analytics.value().weeklyRevenues.map((week) => week.revenue))
      : 0,
  );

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

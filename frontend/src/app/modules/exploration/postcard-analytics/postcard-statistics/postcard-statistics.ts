import { httpResource } from '@angular/common/http';
import { Component, computed, input, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { PostcardStatisticsDto } from '../../api/exploration-api-types';

// Together with the rule that the end is not in the future, stops a mistyped year, such as 0002 or
// 9999, from asking the server for thousands of weeks.
const EARLIEST_START = '2020-01-01';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-postcard-statistics',
  styleUrl: './postcard-statistics.scss',
  templateUrl: './postcard-statistics.html',
})
export class PostcardStatistics {
  // The tour's id.
  readonly id = input.required<string>();

  // The page opens with the last 30 days, today included.
  private readonly model = signal({
    from: this.utcDay(29),
    to: this.utcDay(0),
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

  // Reloads whenever the period changes. An invalid form returns undefined, which means "do not read".
  protected readonly statistics = httpResource<PostcardStatisticsDto>(() => {
    if (!this.form().valid()) {
      return undefined;
    }
    const { from, to } = this.model();
    const params = new URLSearchParams({ from, to });
    return `/api/exploration/tours/${this.id()}/postcard-statistics?${params}`;
  });

  private readonly highestWeek = computed(() =>
    this.statistics.hasValue()
      ? Math.max(0, ...this.statistics.value().weeklyPostcards.map((week) => week.postcardCount))
      : 0,
  );

  protected statisticsError(): string {
    return serverMessage(this.statistics.error(), 'Could not load the postcard statistics.');
  }

  // The week with the most postcards has a full bar; when every week is 0, no bar is drawn.
  protected barWidth(postcardCount: number): number {
    return this.highestWeek() === 0 ? 0 : (postcardCount / this.highestWeek()) * 100;
  }

  // The server sends a day without a time, which Date reads as UTC, so it is shown in UTC too.
  protected formatDay(day: string): string {
    return new Date(day).toLocaleDateString('en-GB', { timeZone: 'UTC' });
  }

  protected formatPercentage(value: number): string {
    return `${value.toLocaleString('en-GB', { maximumFractionDigits: 1 })}%`;
  }

  // Shows the two largest units, because a postcard may be opened after seconds or after weeks.
  protected formatDuration(seconds: number): string {
    if (seconds < 60) {
      return `${Math.floor(seconds)} s`;
    }
    const minutes = Math.floor(seconds / 60);
    if (minutes < 60) {
      return `${minutes} min`;
    }
    const hours = Math.floor(minutes / 60);
    if (hours < 24) {
      return `${hours} h ${minutes % 60} min`;
    }
    const days = Math.floor(hours / 24);
    return `${days} ${days === 1 ? 'day' : 'days'} ${hours % 24} h`;
  }

  // The server counts days in UTC. Returns the UTC day the given number of days ago, as yyyy-MM-dd.
  private utcDay(daysAgo: number): string {
    const day = new Date();
    day.setUTCDate(day.getUTCDate() - daysAgo);
    return day.toISOString().slice(0, 10);
  }
}

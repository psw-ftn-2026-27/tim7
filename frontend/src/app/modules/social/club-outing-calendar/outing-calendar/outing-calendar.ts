import { httpResource } from '@angular/common/http';
import { Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ClubOutingDto } from '../../api/social-api-types';
import { MonthGrid, departsOn } from '../month-grid/month-grid';

@Component({
  imports: [MonthGrid, RouterLink],
  selector: 'app-outing-calendar',
  styleUrl: './outing-calendar.scss',
  templateUrl: './outing-calendar.html',
})
export class OutingCalendar {
  readonly id = input.required<string>();

  // The first day of the shown month, in the viewer's local time; the page opens on the current month.
  protected readonly month = signal(this.firstDayOfMonth(new Date()));

  // The day of the shown month the member clicked; null until a day is chosen.
  protected readonly selectedDay = signal<number | null>(null);

  // The server expects the start of the month and the start of the next month as UTC instants.
  protected readonly outings = httpResource<ClubOutingDto[]>(() => {
    const month = this.month();
    const from = month.toISOString();
    const to = new Date(month.getFullYear(), month.getMonth() + 1, 1).toISOString();
    return `/api/social/clubs/${this.id()}/outings/calendar?from=${encodeURIComponent(from)}&to=${encodeURIComponent(to)}`;
  });

  protected readonly monthName = computed(() =>
    this.month().toLocaleDateString('en-GB', { month: 'long', year: 'numeric' }),
  );

  // The outings of the chosen day, taken from the already loaded month without a new request.
  protected readonly selectedOutings = computed(() => {
    const day = this.selectedDay();
    const month = this.month();
    return day === null
      ? []
      : (this.outings.value() ?? []).filter((outing) => departsOn(outing, month, day));
  });

  protected selectedDate(): string {
    const month = this.month();
    const date = new Date(month.getFullYear(), month.getMonth(), this.selectedDay() ?? 1);
    return date.toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric' });
  }

  protected selectDay(day: number): void {
    this.selectedDay.set(day);
  }

  protected previousMonth(): void {
    this.changeMonth(-1);
  }

  protected nextMonth(): void {
    this.changeMonth(1);
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
  }

  // Moving to another month loads that month's outings and clears the chosen day.
  private changeMonth(step: number): void {
    const month = this.month();
    this.month.set(new Date(month.getFullYear(), month.getMonth() + step, 1));
    this.selectedDay.set(null);
  }

  private firstDayOfMonth(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), 1);
  }
}

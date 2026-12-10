import { Component, computed, input, output } from '@angular/core';
import { ClubOutingDto } from '../../api/social-api-types';

// An outing falls on the day of its departure in the viewer's local time.
export function departsOn(outing: ClubOutingDto, month: Date, day: number): boolean {
  const departure = new Date(outing.departureAt);
  return (
    departure.getFullYear() === month.getFullYear() &&
    departure.getMonth() === month.getMonth() &&
    departure.getDate() === day
  );
}

@Component({
  selector: 'app-month-grid',
  styleUrl: './month-grid.scss',
  templateUrl: './month-grid.html',
})
export class MonthGrid {
  // The first day of the shown month, in the viewer's local time.
  readonly month = input.required<Date>();
  readonly outings = input.required<ClubOutingDto[]>();
  readonly selectedDay = input<number | null>(null);

  readonly daySelected = output<number>();

  protected readonly weekdays = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

  // The month as rows of seven days, Monday first; null fills the places before the first and after the last day.
  protected readonly weeks = computed(() => {
    const month = this.month();
    const daysInMonth = new Date(month.getFullYear(), month.getMonth() + 1, 0).getDate();
    const blanksBefore = (month.getDay() + 6) % 7;

    const days: (number | null)[] = [];
    for (let i = 0; i < blanksBefore; i++) {
      days.push(null);
    }
    for (let day = 1; day <= daysInMonth; day++) {
      days.push(day);
    }
    while (days.length % 7 !== 0) {
      days.push(null);
    }

    const weeks: (number | null)[][] = [];
    for (let i = 0; i < days.length; i += 7) {
      weeks.push(days.slice(i, i + 7));
    }
    return weeks;
  });

  // A day with at least one outing, cancelled ones included.
  protected hasOutings(day: number): boolean {
    return this.outings().some((outing) => departsOn(outing, this.month(), day));
  }

  // A day with an outing the member is registered for.
  protected isRegisteredOn(day: number): boolean {
    return this.outings().some(
      (outing) => outing.isRegistered && departsOn(outing, this.month(), day),
    );
  }
}

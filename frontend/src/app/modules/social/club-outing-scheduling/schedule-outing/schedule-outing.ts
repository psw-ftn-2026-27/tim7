import { httpResource } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { PublishedTourDto } from '../../api/social-api-types';
import { ClubOutingScheduling } from '../club-outing-scheduling';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-schedule-outing',
  styleUrl: './schedule-outing.scss',
  templateUrl: './schedule-outing.html',
})
export class ScheduleOuting {
  private readonly clubOutingScheduling = inject(ClubOutingScheduling);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly searchForm = form(signal({ name: '' }));

  // Stays null until the first search, so the page loads no tours before that.
  private readonly searchedName = signal<string | null>(null);

  protected readonly tours = httpResource<PageResult<PublishedTourDto>>(() => {
    const name = this.searchedName();
    if (name === null) {
      return undefined;
    }
    return `/api/social/clubs/outings/tours?name=${encodeURIComponent(name)}`;
  });

  // The tour the organizer picked from the search results; null until one is picked.
  protected readonly selectedTour = signal<PublishedTourDto | null>(null);

  protected readonly form = form(signal({ departureAt: '' }), (path) => {
    required(path.departureAt, { message: 'Departure date and time are required.' });
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected search(event: Event): void {
    event.preventDefault();
    this.searchedName.set(this.searchForm.name().value());
  }

  protected select(tour: PublishedTourDto): void {
    this.selectedTour.set(tour);
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const tour = this.selectedTour();
    if (tour === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      // A datetime-local input gives a local date and time; the server expects a moment in UTC.
      await this.clubOutingScheduling.schedule(this.id(), {
        tourId: tour.tourId,
        departureAt: new Date(this.form.departureAt().value()).toISOString(),
      });
      await this.router.navigate(['/social/clubs', this.id()]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not schedule the outing.'));
    } finally {
      this.pending.set(false);
    }
  }
}

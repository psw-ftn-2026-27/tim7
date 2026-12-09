import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { DiscountedTourDto } from '../../api/payment-api-types';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-discounted-tours',
  templateUrl: './discounted-tours.html',
  styleUrl: './discounted-tours.scss',
})
export class DiscountedTours {
  protected readonly tours = httpResource<DiscountedTourDto[]>(
    () => '/api/payment/discounted-tours',
  );

  protected readonly form = form(
    signal({ minPercentage: null as number | null, sortByPercentage: false }),
  );

  // The list is loaded once; the filter and the sorting work on the client.
  protected readonly shownTours = computed(() => {
    const minPercentage = this.form.minPercentage().value() ?? 0;
    const shown = (this.tours.value() ?? []).filter((tour) => tour.percentage >= minPercentage);
    if (this.form.sortByPercentage().value()) {
      return [...shown].sort((first, second) => second.percentage - first.percentage);
    }
    return shown;
  });
}

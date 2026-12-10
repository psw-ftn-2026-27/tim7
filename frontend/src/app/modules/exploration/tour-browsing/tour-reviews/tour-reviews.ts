import { Component, computed, input } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';
import { TourReviewsDto } from '../../api/exploration-api-types';

// The four choices of the "Sort by" list. The page turns each into the server's criterion and direction.
export type ReviewSort = 'newest' | 'oldest' | 'highest' | 'lowest';

export interface ReviewSortModel {
  sort: ReviewSort;
}

// The page owns the sort form, because the address of its reviews resource follows the choice.
@Component({
  imports: [FormField],
  selector: 'app-tour-reviews',
  styleUrl: './tour-reviews.scss',
  templateUrl: './tour-reviews.html',
})
export class TourReviews {
  readonly reviews = input.required<TourReviewsDto>();
  readonly sortForm = input.required<FieldTree<ReviewSortModel>>();

  // The server sends the ratings from 1 to 5; the section shows 5 stars first.
  protected readonly ratingRows = computed(() => [...this.reviews().ratingCounts].reverse());

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}

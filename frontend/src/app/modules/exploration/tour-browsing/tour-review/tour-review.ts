import { Component, computed, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { MyReviewDto, SaveReviewDto } from '../../api/exploration-api-types';

// What the form hands to the page: the review's fields and the newly picked image files.
export interface ReviewSubmission {
  dto: SaveReviewDto;
  images: File[];
}

interface ReviewFormModel {
  rating: number | null;
  comment: string;
}

@Component({
  imports: [FormField, ImagePicker],
  selector: 'app-tour-review',
  styleUrl: './tour-review.scss',
  templateUrl: './tour-review.html',
})
export class TourReview {
  readonly myReview = input.required<MyReviewDto>();
  readonly error = input<string | null>(null);
  readonly pending = input(false);

  readonly save = output<ReviewSubmission>();

  // The page reloads the review after the server accepts the form, which creates this
  // component again with the form closed. After a rejection the form stays open as it is.
  protected readonly editing = signal(false);

  protected readonly stars = [1, 2, 3, 4, 5];

  private readonly model = signal<ReviewFormModel>({ rating: null, comment: '' });

  protected readonly form = form(this.model, (path) => {
    required(path.rating, { message: 'Rating is required.' });
    required(path.comment, { message: 'Comment is required.' });
  });

  protected readonly imageFiles = signal<File[]>([]);
  protected readonly imagesValid = signal(true);

  protected readonly canSave = computed(
    () => this.form().valid() && this.imagesValid() && !this.pending(),
  );

  protected startEdit(): void {
    const review = this.myReview().review;
    this.form().reset({
      rating: review?.rating ?? null,
      comment: review?.comment ?? '',
    });
    this.imageFiles.set([]);
    this.imagesValid.set(true);
    this.editing.set(true);
  }

  // The stars are buttons, so the picked rating is written into the form's model.
  protected pickRating(rating: number): void {
    this.model.update((value) => ({ ...value, rating }));
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const rating = this.form.rating().value();
    if (rating === null || !this.canSave()) {
      return;
    }
    this.save.emit({
      dto: { rating, comment: this.form.comment().value() },
      images: this.imageFiles(),
    });
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}

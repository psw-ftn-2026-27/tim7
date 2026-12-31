import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormField, form, min, required } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { Analytics } from '../../../../shared/analytics/analytics';
import { Map, MapPin } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { TourDifficulty, ZoneDetailsDto } from '../../api/exploration-api-types';
import { TourAuthoring } from '../tour-authoring';

// The zone, the period (yyyy-MM-dd) and the zone's centre arrive in the address as route
// parameters, bound to these inputs as text.
@Component({
  imports: [FormField, Map],
  selector: 'app-create-tour-from-zone',
  styleUrl: './create-tour-from-zone.scss',
  templateUrl: './create-tour-from-zone.html',
})
export class CreateTourFromZone {
  readonly row = input.required<string>();
  readonly column = input.required<string>();
  readonly from = input.required<string>();
  readonly to = input.required<string>();
  readonly latitude = input.required<string>();
  readonly longitude = input.required<string>();

  private readonly tourAuthoring = inject(TourAuthoring);
  private readonly router = inject(Router);
  private readonly analytics = inject(Analytics);

  private readonly model = signal({
    name: '',
    description: '',
    difficulty: 'Easy' as TourDifficulty,
    tags: '',
    groupSizeFrom: 1,
    groupSizeTo: 1,
  });

  protected readonly form = form(this.model, (path) => {
    required(path.name, { message: 'Name is required.' });
    required(path.description, { message: 'Description is required.' });
    required(path.groupSizeFrom, { message: 'From is required.' });
    min(path.groupSizeFrom, 1, { message: 'From must be at least 1.' });
    required(path.groupSizeTo, { message: 'To is required.' });
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // The same details the "Search zones" page reads; used only for the suggestions.
  protected readonly suggestions = httpResource<ZoneDetailsDto>(() => {
    const params = new URLSearchParams({
      from: `${this.from()}T00:00:00Z`,
      to: `${this.to()}T23:59:59.999Z`,
    });
    return `/api/exploration/location-searches/zones/${this.row()}/${this.column()}?${params}`;
  });

  protected readonly pins = computed<MapPin[]>(() => [
    { latitude: Number(this.latitude()), longitude: Number(this.longitude()) },
  ]);

  constructor() {
    // The suggestions arrive after the form exists and write into it once, as starting values.
    let applied = false;
    effect(() => {
      if (applied || !this.suggestions.hasValue()) {
        return;
      }
      applied = true;
      const details = this.suggestions.value();
      const difficulty = details.topDifficulties[0]?.value;
      this.model.update((current) => ({
        ...current,
        difficulty: (difficulty as TourDifficulty | undefined) ?? current.difficulty,
        tags: details.topTags
          .slice(0, 3)
          .map((tag) => tag.value)
          .join(', '),
      }));
    });
  }

  protected suggestionsError(): string {
    return (
      serverMessage(this.suggestions.error(), 'Could not load the suggestions.') +
      ' You can still create the tour; the form keeps its default values.'
    );
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      const tour = await this.tourAuthoring.create({
        name: this.form.name().value(),
        description: this.form.description().value(),
        difficulty: this.form.difficulty().value(),
        tags: this.form
          .tags()
          .value()
          .split(',')
          .map((tag) => tag.trim())
          .filter((tag) => tag !== ''),
        recommendedGroupSize: {
          from: this.form.groupSizeFrom().value(),
          to: this.form.groupSizeTo().value(),
        },
        originZone: { row: Number(this.row()), column: Number(this.column()) },
      });
      this.analytics.record('tour_created', { tour_id: tour.id });
      await this.router.navigate(['/exploration/mine']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the tour.'));
    } finally {
      this.pending.set(false);
    }
  }
}

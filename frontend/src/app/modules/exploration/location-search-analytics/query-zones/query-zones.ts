import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  HighlightedZoneDto,
  QueryZonesOverviewDto,
  ZoneDetailsDto,
} from '../../api/exploration-api-types';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-query-zones',
  styleUrl: './query-zones.scss',
  templateUrl: './query-zones.html',
})
export class QueryZones {
  // The area is typed as its four corners and the period as two days (yyyy-MM-dd).
  private readonly model = signal({
    south: null as number | null,
    west: null as number | null,
    north: null as number | null,
    east: null as number | null,
    from: '',
    to: '',
  });

  // The order of the corners and of the period is checked by the server, which answers 400.
  protected readonly form = form(this.model, (path) => {
    required(path.south, { message: 'South latitude is required.' });
    required(path.west, { message: 'West longitude is required.' });
    required(path.north, { message: 'North latitude is required.' });
    required(path.east, { message: 'East longitude is required.' });
    required(path.from, { message: 'Start date is required.' });
    required(path.to, { message: 'End date is required.' });
  });

  // The selected zone is a row and a column of the fixed grid; null while none is open.
  private readonly selected = signal<{ row: number; column: number } | null>(null);

  // Reloads whenever the form changes. An invalid form returns undefined, which means "do not read".
  protected readonly overview = httpResource<QueryZonesOverviewDto>(() => {
    if (!this.form().valid()) {
      return undefined;
    }
    const { south, west, north, east } = this.model();
    const params = new URLSearchParams({
      south: String(south),
      west: String(west),
      north: String(north),
      east: String(east),
      ...this.periodParams(),
    });
    return `/api/exploration/location-searches/zones?${params}`;
  });

  // The zone is looked up in the current overview, so a zone that is no longer listed closes.
  protected readonly selectedZone = computed(() => {
    const selected = this.selected();
    if (selected === null || !this.overview.hasValue()) {
      return null;
    }
    return (
      this.overview
        .value()
        .zones.find((zone) => zone.row === selected.row && zone.column === selected.column) ?? null
    );
  });

  protected readonly details = httpResource<ZoneDetailsDto>(() => {
    const zone = this.selectedZone();
    if (zone === null) {
      return undefined;
    }
    const params = new URLSearchParams(this.periodParams());
    return `/api/exploration/location-searches/zones/${zone.row}/${zone.column}?${params}`;
  });

  protected select(row: number, column: number): void {
    this.selected.set({ row, column });
  }

  protected overviewError(): string {
    return serverMessage(this.overview.error(), 'Could not load the query overview.');
  }

  protected detailsError(): string {
    return serverMessage(this.details.error(), 'Could not load the zone details.');
  }

  // The new page gets the zone, the period as typed and the zone's centre as route parameters.
  protected createFromZoneLink(zone: HighlightedZoneDto): (string | number)[] {
    const { from, to } = this.model();
    return [
      '/exploration/create-from-zone',
      zone.row,
      zone.column,
      from,
      to,
      (zone.southLatitude + zone.northLatitude) / 2,
      (zone.westLongitude + zone.eastLongitude) / 2,
    ];
  }

  protected formatNumber(value: number): string {
    return value.toLocaleString('en-GB', { maximumFractionDigits: 2 });
  }

  protected formatDay(day: string): string {
    return day.slice(0, 10);
  }

  // Both ends of the period belong to it, so the last day is read up to its end. Days are UTC.
  private periodParams(): { from: string; to: string } {
    const { from, to } = this.model();
    return { from: `${from}T00:00:00Z`, to: `${to}T23:59:59.999Z` };
  }
}

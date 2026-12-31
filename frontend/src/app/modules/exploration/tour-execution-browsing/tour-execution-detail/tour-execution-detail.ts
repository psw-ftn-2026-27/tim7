import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Map, MapPin } from '../../../../shared/map/map';
import { ExecutionKeyPointDto, TourExecutionDetailsDto } from '../../api/exploration-api-types';

@Component({
  imports: [Map, RouterLink],
  selector: 'app-tour-execution-detail',
  styleUrl: './tour-execution-detail.scss',
  templateUrl: './tour-execution-detail.html',
})
export class TourExecutionDetail {
  readonly id = input.required<string>();

  protected readonly execution = httpResource<TourExecutionDetailsDto>(
    () => `/api/exploration/tour-executions/${this.id()}`,
  );

  // The key points come in tour order, so the line through these pins is the planned path.
  protected readonly pins = computed<MapPin[]>(() =>
    (this.execution.value()?.keyPoints ?? []).map((point) => this.toPin(point)),
  );

  // One line per active period, so the map does not join the positions before and after a pause.
  protected readonly walkedPath = computed<MapPin[][]>(() =>
    (this.execution.value()?.walkedPeriods ?? []).map((period) => period.path),
  );

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }

  protected formatDuration(seconds: number): string {
    if (seconds < 60) {
      return `${Math.floor(seconds)} s`;
    }
    const minutes = Math.floor(seconds / 60);
    return `${Math.floor(minutes / 60)} h ${minutes % 60} min`;
  }

  // A point that is neither reached nor missed is still ahead, so its pin has no state.
  private toPin(point: ExecutionKeyPointDto): MapPin {
    const { latitude, longitude } = point.location;
    if (point.completedAt !== null) {
      const label = `${point.name}, reached at ${this.formatTime(point.completedAt)}`;
      return { latitude, longitude, label, state: 'reached' };
    }
    if (point.isMissed) {
      return { latitude, longitude, label: point.name, state: 'missed' };
    }
    return { latitude, longitude, label: point.name };
  }
}

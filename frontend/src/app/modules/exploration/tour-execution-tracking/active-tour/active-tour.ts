import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Map, MapPin } from '../../../../shared/map/map';
import { PositionSimulator } from '../../../../shared/position-simulator/position-simulator';
import { repeatEvery } from '../../../../shared/util/repeat-every';
import { serverMessage } from '../../../../shared/util/server-message';
import { CompletedKeyPointDto, MyActiveTourExecutionDto } from '../../api/exploration-api-types';
import { NarrationPlayer, NarrationPlayerFormModel } from '../narration-player/narration-player';
import { TourExecutionTracking } from '../tour-execution-tracking';

// The next key point as it was at a check, so the page can tell later what was completed on it.
interface AwaitedKeyPoint {
  tourId: string;
  id: string;
  name: string;
  description: string;
  recorded: boolean;
  hasNarration: boolean;
}

// A Listen click, with the number of completed key points at that moment.
interface ListenChoice {
  keyPointId: string;
  completedCount: number;
}

// The key point whose story the player shows.
interface PlayingKeyPoint {
  tourId: string;
  id: string;
  name: string;
  description: string;
  recorded: boolean;
  // Completed while this page was open, and not chosen through Listen.
  justCompleted: boolean;
  chosen: boolean;
}

@Component({
  imports: [Map, NarrationPlayer, PositionSimulator, RouterLink],
  selector: 'app-active-tour',
  styleUrl: './active-tour.scss',
  templateUrl: './active-tour.html',
})
export class ActiveTour {
  private readonly tourExecutionTracking = inject(TourExecutionTracking);
  private readonly router = inject(Router);

  // The server always answers 200; without an active session the execution is null.
  protected readonly active = httpResource<MyActiveTourExecutionDto>(
    () => '/api/exploration/tour-executions/active',
  );

  // The last position the position simulator reported; null until the tourist marks one.
  protected readonly position = signal<MapPin | null>(null);

  // The tour of the last check. When the session is gone after a check, the tour was completed.
  protected readonly checkedTourId = signal<string | null>(null);

  // The session of the last check; Social prepares a blog under this ID once the tour is completed.
  protected readonly checkedExecutionId = signal<string | null>(null);

  // The completed key point whose secret is open in the list.
  protected readonly openedKeyPointId = signal<string | null>(null);

  // The simulator shows the next key point; completed key points come without a location.
  protected readonly keyPoints = computed<MapPin[]>(() => {
    const next = this.active.value()?.execution?.nextKeyPoint;
    if (!next) {
      return [];
    }
    return [
      { latitude: next.location.latitude, longitude: next.location.longitude, label: next.name },
    ];
  });

  // The path goes from the position reported by the simulator to the next key point.
  protected readonly pathToNext = computed<MapPin[]>(() => {
    const pins: MapPin[] = [];
    const position = this.position();
    if (position) {
      pins.push({ latitude: position.latitude, longitude: position.longitude, label: 'You' });
    }
    return [...pins, ...this.keyPoints()];
  });

  // The next key point at the last check, and the ids of every key point awaited since the page
  // was opened. A completed key point in that list was completed during this visit.
  private readonly awaited = signal<AwaitedKeyPoint | null>(null);
  private readonly awaitedIds = signal<string[]>([]);

  // The last Listen click; it counts only until a newer key point is completed.
  private readonly listenChoice = signal<ListenChoice | null>(null);

  // Autoplay is on when the page opens and is not remembered for the next visit.
  protected readonly playerForm = form(signal<NarrationPlayerFormModel>({ autoplay: true }));

  // A Listen button stands next to a completed key point that has a recording, only in a narrated tour.
  protected canListen(keyPointId: string): boolean {
    const execution = this.active.value()?.execution;
    return (
      !!execution && execution.hasNarration && execution.recordedKeyPointIds.includes(keyPointId)
    );
  }

  protected readonly playing = computed<PlayingKeyPoint | null>(() => {
    const execution = this.active.hasValue() ? this.active.value().execution : null;

    // After the last key point the session is gone, so the player keeps that key point.
    if (!execution) {
      const last = this.awaited();
      if (this.checkedTourId() === null || !last || !last.hasNarration) {
        return null;
      }
      return { ...last, justCompleted: true, chosen: false };
    }
    if (!execution.hasNarration) {
      return null;
    }

    const completed = execution.completedKeyPoints;
    const choice = this.listenChoice();
    const chosen =
      choice !== null && choice.completedCount >= completed.length
        ? completed.find((point) => point.id === choice.keyPointId)
        : undefined;
    if (chosen) {
      return {
        tourId: execution.tourId,
        id: chosen.id,
        name: chosen.name,
        description: chosen.description,
        recorded: execution.recordedKeyPointIds.includes(chosen.id),
        justCompleted: false,
        chosen: true,
      };
    }

    // Otherwise the last completed key point, but only when it was completed during this visit.
    let last: CompletedKeyPointDto | undefined;
    for (const point of completed) {
      if (last === undefined || point.order > last.order) {
        last = point;
      }
    }
    if (!last || !this.awaitedIds().includes(last.id)) {
      return null;
    }
    return {
      tourId: execution.tourId,
      id: last.id,
      name: last.name,
      description: last.description,
      recorded: execution.recordedKeyPointIds.includes(last.id),
      justCompleted: true,
      chosen: false,
    };
  });

  // A Listen click plays its key point; a key point just completed plays by itself only with Autoplay on.
  protected readonly autoplay = computed(() => {
    const playing = this.playing();
    if (!playing) {
      return false;
    }
    return playing.chosen || (playing.justCompleted && this.playerForm.autoplay().value());
  });

  // The player shows once a narrated tour has a completed key point, and stays after the tour ends.
  protected readonly showPlayer = computed(() => {
    const execution = this.active.value()?.execution;
    return (
      this.playing() !== null ||
      (!!execution && execution.hasNarration && execution.completedKeyPoints.length > 0)
    );
  });

  // Only the recording being listened to is loaded. Without one no request is sent.
  private readonly recordingAddress = computed(() => {
    const playing = this.playing();
    return playing === null || !playing.recorded
      ? undefined
      : `/api/exploration/tour-executions/tours/${playing.tourId}/key-points/${playing.id}/recording`;
  });

  // The recording is loaded through HttpClient as a blob, so the token is sent with it.
  protected readonly recording = httpResource.blob(() => this.recordingAddress());

  // The audio element plays the loaded blob through a local address made for it in the browser.
  protected readonly recordingUrl = computed(() => {
    const blob = this.recording.value();
    return blob === undefined ? null : URL.createObjectURL(blob);
  });

  // The story is not available when the key point has no recording or the recording failed to load.
  protected readonly recordingUnavailable = computed(() => {
    const playing = this.playing();
    return playing !== null && (!playing.recorded || this.recording.error() !== undefined);
  });

  protected readonly confirming = signal(false);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // Why the server rejected the last check, for example when the purchase of the tour has ended.
  protected readonly checkError = signal<string | null>(null);

  constructor() {
    repeatEvery(10_000, () => this.check());
  }

  protected onPositionChanged(position: MapPin | null): void {
    this.position.set(position);
  }

  protected toggleSecret(keyPointId: string): void {
    this.openedKeyPointId.update((opened) => (opened === keyPointId ? null : keyPointId));
  }

  protected listen(keyPointId: string, completedCount: number): void {
    this.listenChoice.set({ keyPointId, completedCount });
  }

  protected askToAbandon(): void {
    this.error.set(null);
    this.confirming.set(true);
  }

  protected cancel(): void {
    this.confirming.set(false);
  }

  protected async abandon(tourId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.tourExecutionTracking.abandon();
      await this.router.navigate(['/exploration', tourId]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not abandon the tour.'));
      this.confirming.set(false);
      this.active.reload();
    } finally {
      this.pending.set(false);
    }
  }

  // Runs every 10 seconds; skipped while there is no position or no active session.
  private async check(): Promise<void> {
    const position = this.position();
    const execution = this.active.hasValue() ? this.active.value().execution : null;
    if (!position || !execution) {
      return;
    }
    this.checkedTourId.set(execution.tourId);
    this.checkedExecutionId.set(execution.id);
    const next = execution.nextKeyPoint;
    if (next) {
      this.awaited.set({
        tourId: execution.tourId,
        id: next.id,
        name: next.name,
        description: next.description,
        recorded: execution.recordedKeyPointIds.includes(next.id),
        hasNarration: execution.hasNarration,
      });
      if (!this.awaitedIds().includes(next.id)) {
        this.awaitedIds.update((ids) => [...ids, next.id]);
      }
    }
    try {
      await this.tourExecutionTracking.checkPosition({
        latitude: position.latitude,
        longitude: position.longitude,
      });
      this.checkError.set(null);
      this.active.reload();
    } catch (failure) {
      // 404: the session is no longer active, so the reload shows the end of the tour.
      // 400: the position does not count, so the tourist sees why.
      // Any other failure shows nothing; the next check comes in 10 seconds.
      if (failure instanceof HttpErrorResponse && failure.status === 404) {
        this.active.reload();
      }
      if (failure instanceof HttpErrorResponse && failure.status === 400) {
        this.checkError.set(serverMessage(failure, 'Your position does not count on this tour.'));
      }
    }
  }
}

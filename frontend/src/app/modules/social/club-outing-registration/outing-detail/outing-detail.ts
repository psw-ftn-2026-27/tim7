import { httpResource } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { ClubOutingDetailsDto } from '../../api/social-api-types';
import { ClubOutingRegistration } from '../club-outing-registration';

@Component({
  imports: [RouterLink],
  selector: 'app-outing-detail',
  styleUrl: './outing-detail.scss',
  templateUrl: './outing-detail.html',
})
export class OutingDetail {
  private readonly clubOutingRegistration = inject(ClubOutingRegistration);

  readonly id = input.required<string>();
  readonly outingId = input.required<string>();

  protected readonly outing = httpResource<ClubOutingDetailsDto>(
    () => `/api/social/clubs/outings/${this.outingId()}`,
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // Registering and unregistering are possible only on a scheduled outing before it departs.
  protected canChange(outing: ClubOutingDetailsDto): boolean {
    return outing.status === 'Scheduled' && !this.hasDeparted(outing);
  }

  protected hasDeparted(outing: ClubOutingDetailsDto): boolean {
    return new Date(outing.departureAt) <= new Date();
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }

  protected register(): Promise<void> {
    return this.run(
      () => this.clubOutingRegistration.register(this.outingId()),
      'Could not register for the outing.',
    );
  }

  protected unregister(): Promise<void> {
    return this.run(
      () => this.clubOutingRegistration.unregister(this.outingId()),
      'Could not unregister from the outing.',
    );
  }

  // Runs one command, shows the server's message if it fails, and reloads the outing either way.
  private async run(command: () => Promise<void>, fallback: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await command();
    } catch (failure) {
      this.error.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
      this.outing.reload();
    }
  }
}

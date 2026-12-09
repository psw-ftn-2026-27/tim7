import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowCountsDto, ProfileDto } from '../../api/identity-api-types';
import { Profile } from '../profile';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-my-profile',
  styleUrl: './my-profile.scss',
  templateUrl: './my-profile.html',
})
export class MyProfile {
  private readonly profileService = inject(Profile);

  protected readonly profile = httpResource<ProfileDto>(() => '/api/identity/profile');

  protected readonly followCounts = httpResource<FollowCountsDto>(
    () => '/api/identity/follow-counts',
  );

  protected readonly editing = signal(false);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // The birth date is 'YYYY-MM-DD', as the date input gives it.
  protected readonly form = form(
    signal({ firstName: '', lastName: '', birthDate: '', city: '' }),
    (path) => {
      required(path.firstName, { message: 'First name is required.' });
      required(path.lastName, { message: 'Last name is required.' });
      required(path.birthDate, { message: 'Birth date is required.' });
      required(path.city, { message: 'City is required.' });
    },
  );

  // An account made before these data were asked for has none, so its fields start empty.
  protected startEdit(profile: ProfileDto): void {
    this.error.set(null);
    this.form().reset({
      firstName: profile.firstName ?? '',
      lastName: profile.lastName ?? '',
      birthDate: profile.birthDate ?? '',
      city: profile.city ?? '',
    });
    this.editing.set(true);
  }

  protected cancelEdit(): void {
    this.editing.set(false);
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.profileService.update(this.form().value());
      this.editing.set(false);
      this.profile.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not save the profile.'));
    } finally {
      this.pending.set(false);
    }
  }
}

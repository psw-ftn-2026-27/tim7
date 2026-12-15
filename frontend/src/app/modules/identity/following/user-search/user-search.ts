import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { FoundUserDto, SuggestedUserDto } from '../../api/identity-api-types';
import { Following } from '../following';
import { SuggestedUsers } from '../suggested-users/suggested-users';

@Component({
  imports: [FormField, RouterLink, SuggestedUsers],
  selector: 'app-user-search',
  styleUrl: './user-search.scss',
  templateUrl: './user-search.html',
})
export class UserSearch {
  private readonly following = inject(Following);

  protected readonly form = form(signal({ email: '' }));

  // Stays null until the first search, so the page loads no users before that.
  private readonly searchedEmail = signal<string | null>(null);

  protected readonly users = httpResource<PageResult<FoundUserDto>>(() => {
    const email = this.searchedEmail();
    if (email === null) {
      return undefined;
    }
    return `/api/identity/users?email=${encodeURIComponent(email)}&page=1&pageSize=20`;
  });

  protected readonly suggestions = httpResource<SuggestedUserDto[]>(
    () => '/api/identity/suggestions',
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected search(event: Event): void {
    event.preventDefault();
    this.error.set(null);
    this.searchedEmail.set(this.form.email().value());
  }

  protected async sendRequest(userId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.sendRequest(userId);
      // Only a sent request changes the suggestions; a refused one leaves them as they were.
      this.suggestions.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not send the request.'));
    } finally {
      this.users.reload();
      this.pending.set(false);
    }
  }

  protected async unfollow(userId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.unfollow(userId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not unfollow the user.'));
    } finally {
      this.users.reload();
      this.pending.set(false);
    }
  }
}

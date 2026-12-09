import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  FollowRequestDto,
  FollowRequestStatus,
  FollowRequestsDto,
} from '../../api/identity-api-types';
import { Following } from '../following';

@Component({
  imports: [RouterLink],
  selector: 'app-my-following',
  styleUrl: './my-following.scss',
  templateUrl: './my-following.html',
})
export class MyFollowing {
  private readonly following = inject(Following);

  protected readonly requests = httpResource<FollowRequestsDto>(() => '/api/identity/requests');

  protected readonly statusLabels: Record<FollowRequestStatus, string> = {
    Pending: 'Pending',
    Accepted: 'Accepted',
    Rejected: 'Rejected',
  };

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // An account made before names were asked for has none, so it is shown by its e-mail.
  protected nameOf(user: FollowRequestDto): string {
    if (user.firstName && user.lastName) {
      return `${user.firstName} ${user.lastName}`;
    }
    return user.email;
  }

  protected async accept(senderId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.acceptRequest(senderId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not accept the request.'));
    } finally {
      this.requests.reload();
      this.pending.set(false);
    }
  }

  protected async reject(senderId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.rejectRequest(senderId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not reject the request.'));
    } finally {
      this.requests.reload();
      this.pending.set(false);
    }
  }

  protected async withdraw(recipientId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.withdrawRequest(recipientId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not withdraw the request.'));
    } finally {
      this.requests.reload();
      this.pending.set(false);
    }
  }
}

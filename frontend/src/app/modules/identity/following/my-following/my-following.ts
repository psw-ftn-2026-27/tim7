import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  FollowRequestDto,
  FollowRequestStatus,
  FollowRequestsDto,
  UserDto,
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

  protected readonly followers = httpResource<PageResult<UserDto>>(
    () => '/api/identity/followers?page=1&pageSize=20',
  );

  protected readonly followed = httpResource<PageResult<UserDto>>(
    () => '/api/identity/following?page=1&pageSize=20',
  );

  protected readonly statusLabels: Record<FollowRequestStatus, string> = {
    Pending: 'Pending',
    Accepted: 'Accepted',
    Rejected: 'Rejected',
  };

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // An account made before names were asked for has none, so it is shown by its e-mail.
  protected nameOf(user: UserDto | FollowRequestDto): string {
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
      this.reloadAll();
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
      this.reloadAll();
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
      this.reloadAll();
      this.pending.set(false);
    }
  }

  protected async removeFollower(followerId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.removeFollower(followerId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not remove the follower.'));
    } finally {
      this.reloadAll();
      this.pending.set(false);
    }
  }

  protected async unfollow(followedId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.unfollow(followedId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not unfollow the user.'));
    } finally {
      this.reloadAll();
      this.pending.set(false);
    }
  }

  private reloadAll(): void {
    this.requests.reload();
    this.followers.reload();
    this.followed.reload();
  }
}

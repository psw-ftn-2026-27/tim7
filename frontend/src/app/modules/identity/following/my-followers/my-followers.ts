import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { UserDto } from '../../api/identity-api-types';
import { Following } from '../following';

const PAGE_SIZE = 20;

@Component({
  selector: 'app-my-followers',
  styleUrl: './my-followers.scss',
  templateUrl: './my-followers.html',
})
export class MyFollowers {
  private readonly following = inject(Following);

  protected readonly page = signal(1);

  // Reloads from the server whenever the page changes.
  protected readonly followers = httpResource<PageResult<UserDto>>(
    () => `/api/identity/followers?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  protected readonly hasNextPage = computed(() => {
    if (!this.followers.hasValue()) {
      return false;
    }
    return this.page() * PAGE_SIZE < this.followers.value().totalCount;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // An account made before names were asked for has none, so it is shown by its e-mail.
  protected nameOf(user: UserDto): string {
    if (user.firstName && user.lastName) {
      return `${user.firstName} ${user.lastName}`;
    }
    return user.email;
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  // Following back is an ordinary follow request; the server accepts it at once, because the
  // follower already follows the user. The list is reloaded only after a success; a refused
  // command leaves it as it was.
  protected async followBack(followerId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.sendRequest(followerId);
      this.followers.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not follow the user back.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Removing a follower ends only their following of the user; the user's own following of them,
  // if any, stays.
  protected async removeFollower(followerId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.removeFollower(followerId);
      this.followers.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not remove the follower.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Unfollowing a follower ends only the user's own following; the follower stays in the list,
  // no longer marked as mutual.
  protected async unfollow(followerId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.unfollow(followerId);
      this.followers.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not unfollow the user.'));
    } finally {
      this.pending.set(false);
    }
  }
}

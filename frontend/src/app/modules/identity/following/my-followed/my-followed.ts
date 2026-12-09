import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { UserDto } from '../../api/identity-api-types';
import { Following } from '../following';

const PAGE_SIZE = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-my-followed',
  styleUrl: './my-followed.scss',
  templateUrl: './my-followed.html',
})
export class MyFollowed {
  private readonly following = inject(Following);

  protected readonly page = signal(1);

  // Reloads from the server whenever the page changes.
  protected readonly followed = httpResource<PageResult<UserDto>>(
    () => `/api/identity/following?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  protected readonly hasNextPage = computed(() => {
    if (!this.followed.hasValue()) {
      return false;
    }
    return this.page() * PAGE_SIZE < this.followed.value().totalCount;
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

  // The list is reloaded only after a success; a refused command leaves it as it was.
  protected async unfollow(followedId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.unfollow(followedId);
      this.followed.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not unfollow the user.'));
    } finally {
      this.pending.set(false);
    }
  }
}

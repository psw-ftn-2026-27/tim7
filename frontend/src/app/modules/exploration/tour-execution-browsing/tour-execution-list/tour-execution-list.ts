import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  TourExecutionStatisticsDto,
  TourExecutionSummaryDto,
} from '../../api/exploration-api-types';
import { TourExecutionBrowsing } from '../tour-execution-browsing';

const PAGE_SIZE = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-tour-execution-list',
  styleUrl: './tour-execution-list.scss',
  templateUrl: './tour-execution-list.html',
})
export class TourExecutionList {
  private readonly tourExecutionBrowsing = inject(TourExecutionBrowsing);
  private readonly router = inject(Router);

  protected readonly page = signal(1);

  // The tourist's own executions in every status, newest first.
  protected readonly executions = httpResource<PageResult<TourExecutionSummaryDto>>(
    () => `/api/exploration/tour-executions?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  // Covers every ended execution, so it does not depend on the page of the table.
  protected readonly statistics = httpResource<TourExecutionStatisticsDto>(
    () => '/api/exploration/tour-executions/statistics',
  );

  protected readonly hasNextPage = computed(() => {
    if (!this.executions.hasValue()) {
      return false;
    }
    return this.page() * PAGE_SIZE < this.executions.value().totalCount;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // The purchase and another active tour are checked by the server only now, so it may still refuse.
  protected async resume(executionId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.tourExecutionBrowsing.resume(executionId);
      await this.router.navigate(['/exploration/active']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not continue the tour.'));
      this.executions.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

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
}

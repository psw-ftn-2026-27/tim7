import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { TourExecutionSummaryDto } from '../../api/exploration-api-types';

const PAGE_SIZE = 20;

@Component({
  imports: [RouterLink],
  selector: 'app-tour-execution-list',
  styleUrl: './tour-execution-list.scss',
  templateUrl: './tour-execution-list.html',
})
export class TourExecutionList {
  protected readonly page = signal(1);

  // The tourist's own executions in every status, newest first.
  protected readonly executions = httpResource<PageResult<TourExecutionSummaryDto>>(
    () => `/api/exploration/tour-executions?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  protected readonly hasNextPage = computed(() => {
    if (!this.executions.hasValue()) {
      return false;
    }
    return this.page() * PAGE_SIZE < this.executions.value().totalCount;
  });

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

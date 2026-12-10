import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import {
  GoalHistoryItemDto,
  GoalKind,
  GoalStatisticsDto,
  GoalStatus,
} from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-goal-history',
  styleUrl: './goal-history.scss',
  templateUrl: './goal-history.html',
})
export class GoalHistory {
  private readonly pageSize = 20;

  protected readonly statistics = httpResource<GoalStatisticsDto>(
    () => '/api/games/goals/statistics',
  );

  protected readonly page = signal(1);
  protected readonly history = httpResource<PageResult<GoalHistoryItemDto>>(
    () => `/api/games/goals/history?page=${this.page()}&pageSize=${this.pageSize}`,
  );

  protected readonly kindNames: Record<GoalKind, string> = {
    Xp: 'Sakupiti XP',
    Challenges: 'Rešiti izazove',
    TreasureHunts: 'Završiti potrage za blagom',
  };

  protected readonly statusNames: Record<GoalStatus, string> = {
    Active: 'Aktivan',
    Expired: 'Istekao',
    Fulfilled: 'Ispunjen',
  };

  protected readonly hasNextPage = computed(
    () => this.page() * this.pageSize < (this.history.value()?.totalCount ?? 0),
  );

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  protected formatDate(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }

  protected formatPercent(value: number | null): string {
    return value === null ? 'nema podataka' : `${Math.round(value)}%`;
  }

  protected formatHours(hours: number | null): string {
    if (hours === null) {
      return 'nema podataka';
    }
    if (hours < 1) {
      return `${Math.round(hours * 60)} min`;
    }
    return hours < 48 ? `${Math.round(hours * 10) / 10} h` : `${Math.round(hours / 24)} d`;
  }
}

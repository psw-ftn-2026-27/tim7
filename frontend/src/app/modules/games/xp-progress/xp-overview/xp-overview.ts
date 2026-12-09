import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { XpGainDto, XpOverviewDto, XpSource } from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-xp-overview',
  styleUrl: './xp-overview.scss',
  templateUrl: './xp-overview.html',
})
export class XpOverview {
  private readonly pageSize = 20;

  protected readonly overview = httpResource<XpOverviewDto>(() => '/api/games/xp');

  protected readonly page = signal(1);
  protected readonly history = httpResource<PageResult<XpGainDto>>(
    () => `/api/games/xp/history?page=${this.page()}&pageSize=${this.pageSize}`,
  );

  protected readonly sourceNames: Record<XpSource, string> = {
    Quiz: 'Kviz',
    LocationChallenge: 'Lokacijski izazov',
    SocialChallenge: 'Društveni izazov',
    TreasureHunt: 'Potraga za blagom',
  };

  // The bar shows TotalXp / (TotalXp + XpToNextTitle); the highest title has no next one.
  protected readonly barMax = computed(() => {
    const overview = this.overview.value();
    return overview ? overview.totalXp + (overview.xpToNextTitle ?? 0) : 0;
  });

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
}

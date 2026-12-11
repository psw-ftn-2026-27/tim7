import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { PageResult } from '../../../shared/api/page-result';
import { serverMessage } from '../../../shared/util/server-message';
import { Auth } from '../../auth/auth';
import { Jobs } from '../jobs';
import { JobDetailsDto, JobGroup, JobListItemDto } from '../jobs-api-types';

// The administrator's overview of the one-off background jobs, a platform page.
@Component({
  selector: 'app-job-overview',
  styleUrl: './job-overview.scss',
  templateUrl: './job-overview.html',
})
export class JobOverview {
  private readonly jobs = inject(Jobs);
  private readonly auth = inject(Auth);

  private readonly pageSize = 20;

  protected readonly isAdministrator = computed(
    () => this.auth.user()?.roles.includes('administrator') ?? false,
  );

  protected readonly groups: { value: JobGroup; label: string }[] = [
    { value: 'Waiting', label: 'Zakazani' },
    { value: 'Succeeded', label: 'Izvršeni' },
    { value: 'Failed', label: 'Neuspešni' },
  ];

  protected readonly group = signal<JobGroup>('Waiting');
  protected readonly page = signal(1);

  // The URL stays undefined for a non-administrator, so the read does not fire.
  protected readonly list = httpResource<PageResult<JobListItemDto>>(() =>
    this.isAdministrator()
      ? `/api/platform/jobs?group=${this.group()}&page=${this.page()}&pageSize=${this.pageSize}`
      : undefined,
  );

  protected readonly lastPage = computed(() =>
    Math.max(1, Math.ceil((this.list.value()?.totalCount ?? 0) / this.pageSize)),
  );

  // The failed job whose attempts are shown below the table; null while none is selected.
  protected readonly selectedId = signal<string | null>(null);

  // The URL stays undefined until a job is selected, so the read does not fire before that.
  protected readonly details = httpResource<JobDetailsDto>(() => {
    const id = this.selectedId();
    return id === null ? undefined : `/api/platform/jobs/${id}`;
  });

  protected readonly pending = signal(false);
  // The error and the success of a retry, both shown above the attempts section.
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  protected selectGroup(group: JobGroup): void {
    this.group.set(group);
    this.page.set(1);
    this.selectedId.set(null);
    this.error.set(null);
    this.success.set(null);
  }

  protected previousPage(): void {
    this.page.update((current) => current - 1);
  }

  protected nextPage(): void {
    this.page.update((current) => current + 1);
  }

  protected select(job: JobListItemDto): void {
    this.error.set(null);
    this.success.set(null);
    this.selectedId.set(job.id);
  }

  protected async retry(jobId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.success.set(null);
    try {
      await this.jobs.retry(jobId);
      // The job waits again, so it is no longer in this group and its section closes.
      this.selectedId.set(null);
      this.success.set('Posao je ponovo pokrenut');
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Posao nije moguće ponovo pokrenuti.'));
    } finally {
      this.list.reload();
      this.pending.set(false);
    }
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }
}

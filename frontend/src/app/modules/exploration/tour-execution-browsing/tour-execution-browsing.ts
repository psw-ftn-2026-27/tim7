import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

// Resuming is served by the backend's TourExecutionTracking group, but the command runs from
// the list of executions, so it lives here.
@Injectable({ providedIn: 'root' })
export class TourExecutionBrowsing {
  private readonly http = inject(HttpClient);

  async resume(executionId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`/api/exploration/tour-executions/${executionId}/resume`, null),
    );
  }
}

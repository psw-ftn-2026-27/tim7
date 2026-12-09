import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/platform/jobs';

// The commands of the jobs overview. The reads are resources in the page.
@Injectable({ providedIn: 'root' })
export class Jobs {
  private readonly http = inject(HttpClient);

  async retry(jobId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${jobId}/retry`, null));
  }
}

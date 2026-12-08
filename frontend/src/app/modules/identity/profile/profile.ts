import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { UpdateProfileDto } from '../api/identity-api-types';

const BASE_URL = '/api/identity/profile';

@Injectable({ providedIn: 'root' })
export class Profile {
  private readonly http = inject(HttpClient);

  async update(dto: UpdateProfileDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(BASE_URL, dto));
  }
}

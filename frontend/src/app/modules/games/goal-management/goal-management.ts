import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreateGoalDto, UpdateGoalDto } from '../api/games-api-types';

const BASE_URL = '/api/games/goals';

@Injectable({ providedIn: 'root' })
export class GoalManagement {
  private readonly http = inject(HttpClient);

  async create(dto: CreateGoalDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async update(id: string, dto: UpdateGoalDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async remove(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}

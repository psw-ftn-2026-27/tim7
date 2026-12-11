import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { GoalDto } from '../../api/games-api-types';
import { GoalCard } from '../goal-card/goal-card';
import { GoalManagement } from '../goal-management';

@Component({
  imports: [GoalCard, RouterLink],
  selector: 'app-goal-list',
  styleUrl: './goal-list.scss',
  templateUrl: './goal-list.html',
})
export class GoalList {
  private readonly goalManagement = inject(GoalManagement);

  protected readonly goals = httpResource<GoalDto[]>(() => '/api/games/goals');

  // The server message above the list.
  protected readonly error = signal<string | null>(null);

  protected async remove(id: string): Promise<void> {
    this.error.set(null);
    try {
      await this.goalManagement.remove(id);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Cilj nije moguće obrisati.'));
    }
    this.goals.reload();
  }
}

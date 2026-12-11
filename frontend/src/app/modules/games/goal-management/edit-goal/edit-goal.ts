import { httpResource } from '@angular/common/http';
import { Component, effect, inject, input, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { GoalDto } from '../../api/games-api-types';
import {
  GoalForm,
  GoalFormValue,
  deadlineToInput,
  deadlineToIso,
  emptyGoal,
  goalRules,
} from '../goal-form/goal-form';
import { GoalManagement } from '../goal-management';

@Component({
  imports: [GoalForm],
  selector: 'app-edit-goal',
  styleUrl: './edit-goal.scss',
  templateUrl: './edit-goal.html',
})
export class EditGoal {
  private readonly goalManagement = inject(GoalManagement);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly goal = httpResource<GoalDto>(() => `/api/games/goals/${this.id()}`);

  protected readonly form = form(signal<GoalFormValue>({ ...emptyGoal }), goalRules);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // Fills the form once the goal arrives; the form is written, not a template value.
    effect(() => {
      const goal = this.goal.value();
      if (goal) {
        this.form().reset({
          kind: goal.kind,
          challengeKind: goal.challengeKind ?? '',
          targetValue: goal.targetValue,
          deadline: deadlineToInput(goal.deadline),
        });
      }
    });
  }

  protected async save(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      const value = this.form().value();
      await this.goalManagement.update(this.id(), {
        targetValue: value.targetValue,
        deadline: deadlineToIso(value.deadline),
      });
      await this.router.navigate(['/games/goals']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Cilj nije moguće sačuvati.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async cancel(): Promise<void> {
    await this.router.navigate(['/games/goals']);
  }
}

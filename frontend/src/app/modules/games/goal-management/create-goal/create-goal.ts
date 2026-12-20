import { Component, inject, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  GoalForm,
  GoalFormValue,
  deadlineToIso,
  emptyGoal,
  goalRules,
} from '../goal-form/goal-form';
import { GoalManagement } from '../goal-management';

@Component({
  imports: [GoalForm],
  selector: 'app-create-goal',
  styleUrl: './create-goal.scss',
  templateUrl: './create-goal.html',
})
export class CreateGoal {
  private readonly goalManagement = inject(GoalManagement);
  private readonly router = inject(Router);

  protected readonly form = form(signal<GoalFormValue>({ ...emptyGoal }), goalRules);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async save(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      const value = this.form().value();
      await this.goalManagement.create({
        kind: value.kind,
        challengeKind:
          value.kind === 'Challenges' && value.challengeKind !== '' ? value.challengeKind : null,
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

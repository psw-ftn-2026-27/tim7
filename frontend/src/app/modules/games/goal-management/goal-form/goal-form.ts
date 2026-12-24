import { Component, input, output } from '@angular/core';
import { FieldTree, FormField, SchemaPathTree, min, required } from '@angular/forms/signals';
import { GoalChallengeKind, GoalKind } from '../../api/games-api-types';

// The values of the form. The deadline is "YYYY-MM-DDTHH:mm" in the user's time,
// as the datetime-local input gives it. The challenge kind is '' until chosen.
export interface GoalFormValue {
  kind: GoalKind;
  challengeKind: GoalChallengeKind | '';
  targetValue: number;
  deadline: string;
}

export const emptyGoal: GoalFormValue = {
  kind: 'Xp',
  challengeKind: '',
  targetValue: 1,
  deadline: '',
};

// The field rules shown under the fields. "The deadline must be in the future"
// and the limit of 5 active goals are checked by the server.
export function goalRules(path: SchemaPathTree<GoalFormValue>): void {
  min(path.targetValue, 1, { message: 'Ciljna vrednost mora biti ceo broj veći od nule.' });
  required(path.deadline, { message: 'Rok je obavezan.' });
}

// The ISO string with a zone that the server accepts, from the datetime-local value.
export function deadlineToIso(value: string): string {
  return new Date(value).toISOString();
}

// The datetime-local value, from a deadline sent by the server.
export function deadlineToInput(iso: string): string {
  const date = new Date(iso);
  const offsetMs = date.getTimezoneOffset() * 60000;
  return new Date(date.getTime() - offsetMs).toISOString().slice(0, 16);
}

@Component({
  imports: [FormField],
  selector: 'app-goal-form',
  styleUrl: './goal-form.scss',
  templateUrl: './goal-form.html',
})
export class GoalForm {
  readonly form = input.required<FieldTree<GoalFormValue>>();
  readonly error = input<string | null>(null);
  readonly pending = input(false);
  // On the edit page only the target value and the deadline can change.
  readonly typeReadOnly = input(false);

  readonly save = output<void>();
  readonly dismiss = output<void>();

  protected typeLabel(): string {
    const kind = this.form().kind().value();
    if (kind === 'Xp') {
      return 'Sakupiti XP';
    }
    if (kind === 'TreasureHunts') {
      return 'Završiti potrage za blagom';
    }
    const challengeKinds = { Social: 'društveni', Quiz: 'kviz', Location: 'lokacijski', '': '' };
    return `Rešiti izazove: ${challengeKinds[this.form().challengeKind().value()]}`;
  }

  protected submit(event: Event): void {
    event.preventDefault();
    this.save.emit();
  }
}

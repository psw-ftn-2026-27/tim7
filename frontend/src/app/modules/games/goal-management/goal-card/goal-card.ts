import { Component, computed, input, output, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GoalDto } from '../../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-goal-card',
  styleUrl: './goal-card.scss',
  templateUrl: './goal-card.html',
})
export class GoalCard {
  readonly goal = input.required<GoalDto>();
  readonly currentValue = input(0);

  readonly remove = output<void>();

  protected readonly confirming = signal(false);

  protected readonly title = computed(() => {
    const goal = this.goal();
    if (goal.kind === 'Xp') {
      return 'Sakupiti XP';
    }
    if (goal.kind === 'TreasureHunts') {
      return 'Završiti potrage za blagom';
    }
    const challengeKinds = { Social: 'društveni', Quiz: 'kviz', Location: 'lokacijski' };
    const kind = goal.challengeKind ? challengeKinds[goal.challengeKind] : '';
    return `Rešiti izazove: ${kind}`;
  });

  // The time left until the deadline, in days and hours; computed when the card is shown.
  protected readonly remaining = computed(() => {
    const minutes = Math.floor((new Date(this.goal().deadline).getTime() - Date.now()) / 60000);
    if (minutes <= 0) {
      return 'Rok je istekao';
    }
    const days = Math.floor(minutes / 1440);
    const hours = Math.floor((minutes % 1440) / 60);
    return days > 0
      ? `Preostalo: ${days} d ${hours} h`
      : `Preostalo: ${hours} h ${minutes % 60} min`;
  });

  protected confirm(): void {
    this.confirming.set(false);
    this.remove.emit();
  }
}

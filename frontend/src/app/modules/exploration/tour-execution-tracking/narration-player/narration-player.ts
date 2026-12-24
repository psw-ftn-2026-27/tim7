import { Component, input } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';

export interface NarrationPlayerFormModel {
  autoplay: boolean;
}

// The page owns the Autoplay form and decides what plays; the player only shows it.
@Component({
  imports: [FormField],
  selector: 'app-narration-player',
  styleUrl: './narration-player.scss',
  templateUrl: './narration-player.html',
})
export class NarrationPlayer {
  readonly form = input.required<FieldTree<NarrationPlayerFormModel>>();
  // The key point being listened to; null until a key point is completed or chosen.
  readonly name = input<string | null>(null);
  readonly transcript = input<string | null>(null);
  // The address of the loaded recording; null while it loads or when it is not available.
  readonly audioUrl = input<string | null>(null);
  // Whether a newly loaded recording starts by itself.
  readonly autoplay = input(false);
  readonly loading = input(false);
  readonly unavailable = input(false);
}

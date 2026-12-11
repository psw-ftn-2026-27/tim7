import { Component, computed, input, output } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';
import { NarrationDto, NarrationSpeed } from '../../api/exploration-api-types';

// The narration commands, so the section can tell which one is running.
export type NarrationAction = 'enable' | 'voice' | 'generate' | 'disable';

export interface VoiceFormModel {
  voice: string;
  speed: NarrationSpeed;
}

// The page owns the voice form and runs the commands; the section only shows them and reports the clicks.
@Component({
  imports: [FormField],
  selector: 'app-narration-section',
  styleUrl: './narration-section.scss',
  templateUrl: './narration-section.html',
})
export class NarrationSection {
  readonly narration = input.required<NarrationDto>();
  readonly voiceForm = input.required<FieldTree<VoiceFormModel>>();
  readonly voices = input.required<string[]>();
  // Commands are available in a draft or archived tour; a published tour only shows the settings.
  readonly canChange = input(false);
  readonly pending = input(false);
  readonly running = input<NarrationAction | null>(null);
  // What the last command did, shown under its buttons.
  readonly notice = input<string | null>(null);
  // The voice preview: whether it is loading, the address of the loaded audio, and whether the service refused it.
  readonly previewLoading = input(false);
  readonly previewUrl = input<string | null>(null);
  readonly previewFailed = input(false);

  // Generating is the next step while a key point that can be narrated has no current recording.
  protected readonly needsGenerating = computed(() =>
    this.narration().keyPoints.some(
      (keyPoint) => keyPoint.state !== 'Current' && !keyPoint.descriptionTooLong,
    ),
  );

  readonly saveVoice = output<void>();
  readonly generate = output<void>();
  readonly disable = output<void>();
  readonly preview = output<void>();

  protected submit(event: Event): void {
    event.preventDefault();
    this.saveVoice.emit();
  }
}

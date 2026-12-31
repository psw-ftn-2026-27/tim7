import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PostcardDto } from '../../api/exploration-api-types';
import { PostcardSending } from '../postcard-sending';
import { PostcardSide, PostcardSides } from '../postcard-sides/postcard-sides';

@Component({
  imports: [PostcardSides, RouterLink],
  selector: 'app-postcard-detail',
  styleUrl: './postcard-detail.scss',
  templateUrl: './postcard-detail.html',
})
export class PostcardDetail {
  private readonly postcardSending = inject(PostcardSending);

  readonly id = input.required<string>();

  // Open without sign-in, so the recipient and the tourist see the same page.
  protected readonly postcard = httpResource<PostcardDto>(
    () => `/api/exploration/postcards/${this.id()}`,
  );

  protected readonly visibleSide = signal<PostcardSide>('front');

  protected readonly link = computed(
    () => `${window.location.origin}/exploration/postcards/${this.id()}`,
  );

  // What happened with the last "Copy link" click; null before the first one.
  protected readonly copyResult = signal<'copied' | 'refused' | null>(null);

  constructor() {
    // Only a postcard that has loaded counts as opened, and httpResource tells only through its
    // signals when that happens. So an effect watches the status and sends the command once for
    // each loaded postcard. The command also reads signals; untracked keeps them from repeating it.
    effect(() => {
      if (this.postcard.status() === 'resolved') {
        untracked(() => this.recordOpening());
      }
    });
  }

  protected turnOver(): void {
    this.visibleSide.update((side) => (side === 'front' ? 'back' : 'front'));
  }

  // The browser may refuse the clipboard; the link is on the page, so it can be copied by hand.
  protected async copyLink(): Promise<void> {
    this.copyResult.set(null);
    try {
      await navigator.clipboard.writeText(this.link());
      this.copyResult.set('copied');
    } catch {
      this.copyResult.set('refused');
    }
  }

  protected print(): void {
    window.print();
  }

  private async recordOpening(): Promise<void> {
    try {
      await this.postcardSending.recordOpening(this.id());
    } catch {
      // The record is for the tourist and the author, so the viewer keeps the postcard without a message.
    }
  }
}

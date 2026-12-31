import { httpResource } from '@angular/common/http';
import { Component, computed, input, signal } from '@angular/core';
import { PostcardDto } from '../../api/exploration-api-types';
import { PostcardSide, PostcardSides } from '../postcard-sides/postcard-sides';

@Component({
  imports: [PostcardSides],
  selector: 'app-postcard-detail',
  styleUrl: './postcard-detail.scss',
  templateUrl: './postcard-detail.html',
})
export class PostcardDetail {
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
}

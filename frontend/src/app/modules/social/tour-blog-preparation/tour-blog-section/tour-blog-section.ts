import { Component, input, output, signal } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';
import { TourBlogSectionDto } from '../../api/social-api-types';
import { TourBlogImages } from '../tour-blog-images/tour-blog-images';

export interface SentenceFormModel {
  sentence: string;
}

@Component({
  imports: [FormField, TourBlogImages],
  selector: 'app-tour-blog-section',
  styleUrl: './tour-blog-section.scss',
  templateUrl: './tour-blog-section.html',
})
export class TourBlogSection {
  readonly section = input.required<TourBlogSectionDto>();
  // The page has one sentence form, shown in the section whose sentence is being written.
  readonly sentenceForm = input.required<FieldTree<SentenceFormModel>>();
  readonly editing = input(false);
  // True while the sentence form is open in any section.
  readonly sentenceOpen = input(false);
  // The image waiting for its new place; null when none is selected.
  readonly selectedImage = input<string | null>(null);
  readonly pending = input(false);

  readonly selectImage = output<string>();
  // The position of the selected image in this section, counted from zero without that image.
  readonly placeImage = output<number>();
  readonly openSentence = output<void>();
  readonly saveSentence = output<void>();
  readonly closeSentence = output<void>();
  readonly removeSection = output<void>();

  protected readonly confirmingRemoval = signal(false);

  protected submit(event: Event): void {
    event.preventDefault();
    this.saveSentence.emit();
  }

  protected confirmRemoval(): void {
    this.confirmingRemoval.set(false);
    this.removeSection.emit();
  }
}

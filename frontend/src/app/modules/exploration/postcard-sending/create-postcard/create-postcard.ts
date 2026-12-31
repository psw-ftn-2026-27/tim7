import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { serverMessage } from '../../../../shared/util/server-message';
import { PostcardDraftDto } from '../../api/exploration-api-types';
import { PostcardSending } from '../postcard-sending';
import { PostcardSides } from '../postcard-sides/postcard-sides';

// The same limits the server checks.
const MAX_EXCERPT_LENGTH = 300;
const MAX_MESSAGE_LENGTH = 200;

@Component({
  imports: [FormField, ImagePicker, PostcardSides, RouterLink],
  selector: 'app-create-postcard',
  styleUrl: './create-postcard.scss',
  templateUrl: './create-postcard.html',
})
export class CreatePostcard {
  private readonly postcardSending = inject(PostcardSending);
  private readonly router = inject(Router);

  readonly tourId = input.required<string>();
  readonly keyPointId = input.required<string>();

  // The key point's data with its whole story; 400 when the tourist has not completed it.
  protected readonly draft = httpResource<PostcardDraftDto>(
    () => `/api/exploration/postcards/tours/${this.tourId()}/key-points/${this.keyPointId()}/draft`,
  );

  protected readonly form = form(signal({ message: '' }), (path) => {
    validate(path.message, ({ value }) =>
      sentLength(value()) > MAX_MESSAGE_LENGTH
        ? {
            kind: 'tooLong',
            message: `The message can have at most ${MAX_MESSAGE_LENGTH} characters.`,
          }
        : null,
    );
  });

  // The part of the story the tourist selected; null until then, and the server's excerpt is used.
  protected readonly selection = signal<string | null>(null);
  protected readonly selectionTooLong = computed(
    () => sentLength(this.selection() ?? '') > MAX_EXCERPT_LENGTH,
  );

  protected readonly photos = signal<File[]>([]);
  protected readonly photosValid = signal(true);

  // The picker allows several images, and a postcard has at most one photo.
  protected readonly tooManyPhotos = computed(() => this.photos().length > 1);

  // The chosen photo gets a local address in the browser, so the postcard shows it before the upload.
  protected readonly photoUrl = computed(() => {
    const photo = this.photos()[0];
    return photo === undefined ? null : URL.createObjectURL(photo);
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly canCreate = computed(
    () =>
      this.form().valid() &&
      !this.selectionTooLong() &&
      this.photosValid() &&
      !this.tooManyPhotos() &&
      !this.pending(),
  );

  // Selected blanks count as no selection, as on the server.
  protected onStorySelected(event: Event): void {
    const story = event.target as HTMLTextAreaElement;
    const selected = story.value.slice(story.selectionStart, story.selectionEnd);
    this.selection.set(selected.trim() === '' ? null : selected);
  }

  protected async create(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.canCreate()) {
      return;
    }
    const message = this.form.message().value();
    this.pending.set(true);
    this.error.set(null);
    try {
      const id = await this.postcardSending.create(
        this.tourId(),
        this.keyPointId(),
        { excerpt: this.selection(), message: message === '' ? null : message },
        this.photos()[0] ?? null,
      );
      await this.router.navigate(['/exploration/postcards', id]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the postcard.'));
    } finally {
      this.pending.set(false);
    }
  }
}

// The browser sends every line break of a form field as two characters (CR and LF), and the
// server counts both, so a line break counts as two here as well.
function sentLength(text: string): number {
  return text.replace(/\r\n|\r|\n/g, '\r\n').length;
}

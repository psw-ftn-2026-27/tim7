import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { FormField, form, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { Map, MapPin } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import { PreparedTourBlogDto, TourBlogSectionDto } from '../../api/social-api-types';
import { TourBlogImages } from '../tour-blog-images/tour-blog-images';
import { TourBlogPreparation } from '../tour-blog-preparation';
import { SentenceFormModel, TourBlogSection } from '../tour-blog-section/tour-blog-section';

@Component({
  imports: [FormField, ImagePicker, Map, RouterLink, TourBlogImages, TourBlogSection],
  selector: 'app-prepare-tour-blog',
  styleUrl: './prepare-tour-blog.scss',
  templateUrl: './prepare-tour-blog.html',
})
export class PrepareTourBlog {
  private readonly tourBlogPreparation = inject(TourBlogPreparation);
  private readonly router = inject(Router);

  // The ID of the completed tour execution, not of a blog.
  readonly id = input.required<string>();

  protected readonly preparedBlog = httpResource<PreparedTourBlogDto>(
    () => `/api/social/tour-blogs/${this.id()}`,
  );

  protected readonly pins = computed<MapPin[]>(() =>
    (this.preparedBlog.hasValue() ? this.preparedBlog.value().sections : []).map((section) => ({
      latitude: section.location.latitude,
      longitude: section.location.longitude,
      label: section.keyPointName,
    })),
  );

  private readonly pending = signal(false);
  // A command is running or its result is still loading, so no other command may be sent.
  protected readonly busy = computed(() => this.pending() || this.preparedBlog.isLoading());

  protected readonly error = signal<string | null>(null);
  protected readonly publishError = signal<string | null>(null);

  protected readonly titleForm = form(signal({ title: '' }), (path) => {
    validate(path.title, ({ value }) => {
      if (value().trim() === '') {
        return { kind: 'required', message: 'Title is required.' };
      }
      return null;
    });
  });

  private readonly savedTitle = computed(() =>
    this.preparedBlog.hasValue() ? this.preparedBlog.value().title : '',
  );

  // The key point whose sentence is being written; null when the sentence form is closed.
  protected readonly editingKeyPointId = signal<string | null>(null);
  protected readonly sentenceForm = form(signal<SentenceFormModel>({ sentence: '' }));

  private readonly pickedImages = signal<File[]>([]);
  protected readonly pickedImagesValid = signal(true);
  protected readonly savingImages = signal(false);

  // The image that goes where the explorer clicks next; null when none is selected.
  protected readonly selectedImage = signal<string | null>(null);
  protected readonly selectedImageIsPlaced = computed(
    () =>
      this.preparedBlog.hasValue() &&
      this.preparedBlog
        .value()
        .sections.some((section) => section.images.some((image) => image === this.selectedImage())),
  );

  constructor() {
    // The title stands in its field from the start, but it arrives only with the response, so an
    // effect fills the form. It follows the saved title alone: a reload after another action
    // keeps what the explorer is typing.
    effect(() => {
      this.titleForm().reset({ title: this.savedTitle() });
    });
  }

  protected async rename(event: Event): Promise<void> {
    event.preventDefault();
    await this.run(
      () => this.tourBlogPreparation.rename(this.id(), { title: this.titleForm.title().value() }),
      'Could not save the title.',
    );
  }

  protected onImagesPicked(images: File[]): void {
    this.pickedImages.set(images);
  }

  // The picker reports the files first and then whether all of them are valid, so the images are
  // saved here. While they are being saved the picker is not shown, and it comes back empty.
  protected async onImagesChecked(valid: boolean): Promise<void> {
    this.pickedImagesValid.set(valid);
    if (!valid || this.pickedImages().length === 0) {
      return;
    }
    this.savingImages.set(true);
    await this.run(
      () => this.tourBlogPreparation.addImages(this.id(), this.pickedImages()),
      'Could not save the images.',
    );
    this.pickedImages.set([]);
    this.savingImages.set(false);
  }

  // A second click on the selected image gives up moving it.
  protected toggleImage(address: string): void {
    this.selectedImage.update((selected) => (selected === address ? null : address));
  }

  protected async placeImage(keyPointId: string, position: number): Promise<void> {
    const address = this.selectedImage();
    if (address === null) {
      return;
    }
    const placed = await this.run(
      () => this.tourBlogPreparation.placeImage(this.id(), { address, keyPointId, position }),
      'Could not move the image.',
    );
    if (placed) {
      this.selectedImage.set(null);
    }
  }

  protected async unplaceImage(): Promise<void> {
    const address = this.selectedImage();
    if (address === null) {
      return;
    }
    const unplaced = await this.run(
      () => this.tourBlogPreparation.unplaceImage(this.id(), { address }),
      'Could not move the image.',
    );
    if (unplaced) {
      this.selectedImage.set(null);
    }
  }

  protected openSentence(section: TourBlogSectionDto): void {
    this.sentenceForm().reset({ sentence: section.sentence ?? '' });
    this.editingKeyPointId.set(section.keyPointId);
  }

  // A refused sentence stays in the open form, so the explorer does not lose it.
  protected async saveSentence(keyPointId: string): Promise<void> {
    const saved = await this.run(
      () =>
        this.tourBlogPreparation.writeSentence(this.id(), keyPointId, {
          sentence: this.sentenceForm.sentence().value(),
        }),
      'Could not save the sentence.',
    );
    if (saved) {
      this.editingKeyPointId.set(null);
    }
  }

  // The selected image may disappear with the key point, so nothing stays selected.
  protected async removeSection(keyPointId: string): Promise<void> {
    const removed = await this.run(
      () => this.tourBlogPreparation.removeSection(this.id(), keyPointId),
      'Could not remove the key point.',
    );
    if (removed) {
      this.selectedImage.set(null);
    }
  }

  protected async publish(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.publishError.set(null);
    try {
      const blogId = await this.tourBlogPreparation.publish(this.id());
      await this.router.navigate(['/social', blogId]);
    } catch (failure) {
      this.publishError.set(serverMessage(failure, 'Could not publish the blog.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Runs one change and reloads the blog; a refused change only shows the server's message.
  private async run(command: () => Promise<void>, fallback: string): Promise<boolean> {
    this.pending.set(true);
    this.error.set(null);
    this.publishError.set(null);
    try {
      await command();
      this.preparedBlog.reload();
      return true;
    } catch (failure) {
      this.error.set(serverMessage(failure, fallback));
      return false;
    } finally {
      this.pending.set(false);
    }
  }
}

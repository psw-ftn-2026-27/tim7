import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { Chat, ChatMessage, ChatMutedUser, chatMessageForm } from '../../../../shared/chat/chat';
import { ImagePicker } from '../../../../shared/image-picker/image-picker';
import { Map, MapPin } from '../../../../shared/map/map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  AuthorTourDto,
  KeyPointDto,
  KeyPointRecordingDto,
  NarrationDto,
  TourChatDto,
} from '../../api/exploration-api-types';
import {
  NarrationAction,
  NarrationSection,
  VoiceFormModel,
} from '../narration-section/narration-section';
import { TourAuthoring } from '../tour-authoring';

const EMPTY_KEY_POINT = {
  name: '',
  description: '',
  secret: '',
  isPublic: false,
  latitude: null as number | null,
  longitude: null as number | null,
};

// The server accepts any voice name; the page offers a few English voices of the speech service.
const VOICES = ['en-US-JennyNeural', 'en-US-GuyNeural', 'en-GB-SoniaNeural'];

@Component({
  imports: [Chat, FormField, ImagePicker, Map, NarrationSection, RouterLink],
  selector: 'app-my-tour-detail',
  styleUrl: './my-tour-detail.scss',
  templateUrl: './my-tour-detail.html',
})
export class MyTourDetail {
  private readonly tourAuthoring = inject(TourAuthoring);
  protected readonly auth = inject(Auth);

  readonly id = input.required<string>();

  protected readonly tour = httpResource<AuthorTourDto>(
    () => `/api/exploration/tours/mine/${this.id()}`,
  );

  // The server returns the key points in their order, so the path follows the array.
  protected readonly pins = computed<MapPin[]>(() =>
    (this.tour.value()?.keyPoints ?? []).map((point) => ({
      latitude: point.location.latitude,
      longitude: point.location.longitude,
      label: point.name,
    })),
  );

  // The form is open while adding (no key point) or while changing a key point.
  protected readonly formOpen = signal(false);
  protected readonly editing = signal<KeyPointDto | null>(null);

  // While changing a key point the map starts with the selected pin on its location.
  protected readonly initialLocation = computed<MapPin | null>(() => {
    const point = this.editing();
    return point === null
      ? null
      : { latitude: point.location.latitude, longitude: point.location.longitude };
  });

  protected readonly narration = httpResource<NarrationDto>(
    () => `/api/exploration/tours/${this.id()}/narration`,
  );

  // The recording state of each key point, found by the key point's id.
  protected readonly recordings = computed(() => {
    const byKeyPoint: Record<string, KeyPointRecordingDto> = {};
    for (const recording of this.narration.value()?.keyPoints ?? []) {
      byKeyPoint[recording.keyPointId] = recording;
    }
    return byKeyPoint;
  });

  // Narration commands are available in a draft or archived tour; a published tour only shows the state.
  protected readonly canChangeNarration = computed(() => {
    const status = this.tour.value()?.status;
    return status === 'Draft' || status === 'Archived';
  });

  protected readonly voices = VOICES;

  protected readonly voiceForm = form(
    signal<VoiceFormModel>({ voice: VOICES[0], speed: 'Normal' }),
    (path) => {
      required(path.voice, { message: 'Pick a voice.' });
    },
  );

  // The key point whose recording is playing. Without one no request is sent.
  protected readonly listening = signal<string | null>(null);

  // The narration command that is running, so its button can say so, and what the last one did.
  protected readonly narrationAction = signal<NarrationAction | null>(null);
  protected readonly narrationNotice = signal<string | null>(null);

  // The recording is loaded through HttpClient as a blob, so the token is sent with it.
  protected readonly recording = httpResource.blob(() => {
    const keyPointId = this.listening();
    return keyPointId === null
      ? undefined
      : `/api/exploration/tours/${this.id()}/narration/key-points/${keyPointId}/recording`;
  });

  // The audio element plays the loaded blob through a local address made for it in the browser.
  protected readonly recordingUrl = computed(() => {
    const blob = this.recording.value();
    return blob === undefined ? null : URL.createObjectURL(blob);
  });

  // The voice and speed of the last "Preview voice" click. Without one no request is sent;
  // every click sets a new value, so every click is a new request to the speech service.
  protected readonly previewing = signal<VoiceFormModel | null>(null);

  // The preview is loaded as a blob, like a recording, so the token is sent with it.
  protected readonly voicePreview = httpResource.blob(() => {
    const settings = this.previewing();
    return settings === null
      ? undefined
      : `/api/exploration/tours/${this.id()}/narration/voice/preview?voice=${encodeURIComponent(settings.voice)}&speed=${settings.speed}`;
  });

  protected readonly voicePreviewUrl = computed(() => {
    const blob = this.voicePreview.value();
    return blob === undefined ? null : URL.createObjectURL(blob);
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);

  // A draft tour has no chat, so no request is sent for it. The chat of an archived tour is locked.
  protected readonly chat = httpResource<TourChatDto>(() => {
    const status = this.tour.value()?.status;
    return status === undefined || status === 'Draft'
      ? undefined
      : `/api/exploration/tours/${this.id()}/chat`;
  });

  protected readonly chatMessages = computed<ChatMessage[]>(() =>
    (this.chat.value()?.messages.items ?? []).map((message) => ({
      id: message.id,
      authorId: message.authorId,
      authorEmail: message.authorEmail ?? message.authorId,
      text: message.text,
      sentAt: message.sentAt,
      authorCanBeMuted: message.authorCanBeMuted,
    })),
  );

  protected readonly chatMutedUsers = computed<ChatMutedUser[]>(() =>
    (this.chat.value()?.mutedUsers ?? []).map((user) => ({
      userId: user.userId,
      email: user.email ?? user.userId,
    })),
  );

  protected readonly chatForm = chatMessageForm();
  protected readonly chatPending = signal(false);
  protected readonly chatError = signal<string | null>(null);

  private readonly model = signal({ ...EMPTY_KEY_POINT });

  protected readonly form = form(this.model, (path) => {
    required(path.name, { message: 'Name is required.' });
    required(path.description, { message: 'Description is required.' });
    required(path.latitude, { message: 'Pick the location on the map.' });
    required(path.longitude, { message: 'Pick the location on the map.' });
  });

  protected readonly imageFiles = signal<File[]>([]);
  protected readonly imagesValid = signal(true);

  // A key point has exactly one image: a new key point needs one, a change may keep the current one.
  protected readonly tooManyImages = computed(() => this.imageFiles().length > 1);
  protected readonly imageMissing = computed(
    () => this.editing() === null && this.imageFiles().length === 0,
  );

  protected readonly canSave = computed(
    () =>
      this.form().valid() &&
      this.imagesValid() &&
      !this.tooManyImages() &&
      !this.imageMissing() &&
      !this.pending(),
  );

  constructor() {
    const timer = setInterval(() => this.chat.reload(), 5000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  protected async sendMessage(text: string): Promise<void> {
    const sent = await this.runChat(
      () => this.tourAuthoring.sendMessage(this.id(), { text }),
      'Could not send the message.',
    );
    if (sent) {
      this.chatForm().reset({ text: '' });
    }
  }

  protected deleteMessage(messageId: string): Promise<boolean> {
    return this.runChat(
      () => this.tourAuthoring.deleteMessage(this.id(), messageId),
      'Could not delete the message.',
    );
  }

  protected muteAuthor(userId: string): Promise<boolean> {
    return this.runChat(
      () => this.tourAuthoring.mute(this.id(), userId),
      'Could not mute the participant.',
    );
  }

  protected unmuteUser(userId: string): Promise<boolean> {
    return this.runChat(
      () => this.tourAuthoring.unmute(this.id(), userId),
      'Could not lift the mute.',
    );
  }

  // Runs one chat command, shows the server's message if it fails, and reloads the chat either way.
  private async runChat(command: () => Promise<unknown>, fallback: string): Promise<boolean> {
    this.chatPending.set(true);
    this.chatError.set(null);
    try {
      await command();
      return true;
    } catch (failure) {
      this.chatError.set(serverMessage(failure, fallback));
      return false;
    } finally {
      this.chatPending.set(false);
      this.chat.reload();
    }
  }

  protected listen(keyPointId: string): void {
    this.listening.set(keyPointId);
  }

  // Listen is offered for a key point whose recording matches its current description and the voice settings.
  protected canListen(keyPointId: string): boolean {
    return this.recordings()[keyPointId]?.state === 'Current';
  }

  // The preview uses the voice and speed currently chosen in the form, saved or not.
  protected previewVoice(): void {
    this.previewing.set({
      voice: this.voiceForm.voice().value(),
      speed: this.voiceForm.speed().value(),
    });
  }

  protected async saveVoice(): Promise<void> {
    const dto = {
      voice: this.voiceForm.voice().value(),
      speed: this.voiceForm.speed().value(),
    };
    if (this.narration.value()?.isEnabled) {
      await this.runNarration(
        'voice',
        async () => {
          await this.tourAuthoring.changeVoice(this.id(), dto);
          return 'Voice changed. Generate the audio again to use it.';
        },
        'Could not change the voice.',
      );
    } else {
      await this.runNarration(
        'enable',
        async () => {
          await this.tourAuthoring.enableNarration(this.id(), dto);
          return 'Narration enabled. Generate the audio for the key points.';
        },
        'Could not enable the narration.',
      );
    }
  }

  protected generateAudio(): Promise<void> {
    return this.runNarration(
      'generate',
      async () => {
        const generation = await this.tourAuthoring.generateAudio(this.id());
        if (!generation.isCompleted) {
          this.error.set(
            'Audio generation did not finish. The key points without current audio were not generated; try again later.',
          );
          return null;
        }
        return 'Audio generated. Every key point that could be narrated now has current audio.';
      },
      'Could not generate the audio.',
    );
  }

  protected disableNarration(): Promise<void> {
    return this.runNarration(
      'disable',
      async () => {
        await this.tourAuthoring.disableNarration(this.id());
        return 'Narration disabled and its audio deleted.';
      },
      'Could not disable the narration.',
    );
  }

  // Runs one narration command: the section shows which command is running and, on success, what it did;
  // a failure shows the server's message above the key point list. The page's resources reload either way.
  private async runNarration(
    action: NarrationAction,
    command: () => Promise<string | null>,
    fallback: string,
  ): Promise<void> {
    this.pending.set(true);
    this.narrationAction.set(action);
    this.narrationNotice.set(null);
    this.error.set(null);
    this.listening.set(null);
    try {
      this.narrationNotice.set(await command());
    } catch (failure) {
      this.error.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
      this.narrationAction.set(null);
      this.tour.reload();
      this.narration.reload();
    }
  }

  protected startAdd(): void {
    this.formError.set(null);
    this.editing.set(null);
    this.form().reset({ ...EMPTY_KEY_POINT });
    this.formOpen.set(true);
  }

  protected startEdit(point: KeyPointDto): void {
    this.formError.set(null);
    this.editing.set(point);
    this.form().reset({
      name: point.name,
      description: point.description,
      secret: point.secret ?? '',
      isPublic: point.isPublic,
      latitude: point.location.latitude,
      longitude: point.location.longitude,
    });
    this.formOpen.set(true);
  }

  protected onLocationPicked(location: MapPin): void {
    this.model.update((value) => ({
      ...value,
      latitude: location.latitude,
      longitude: location.longitude,
    }));
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const latitude = this.form.latitude().value();
    const longitude = this.form.longitude().value();
    if (latitude === null || longitude === null) {
      return;
    }
    const secret = this.form.secret().value();
    const dto = {
      name: this.form.name().value(),
      description: this.form.description().value(),
      location: { latitude, longitude },
      secret: secret === '' ? null : secret,
      isPublic: this.form.isPublic().value(),
    };
    const image = this.imageFiles()[0] ?? null;
    const point = this.editing();
    this.pending.set(true);
    this.formError.set(null);
    try {
      if (point !== null) {
        await this.tourAuthoring.changeKeyPoint(this.id(), point.id, dto, image);
      } else if (image !== null) {
        await this.tourAuthoring.addKeyPoint(this.id(), dto, image);
      }
      this.formOpen.set(false);
      this.editing.set(null);
      this.imageFiles.set([]);
      this.imagesValid.set(true);
      this.tour.reload();
      this.narration.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not save the key point.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async remove(point: KeyPointDto): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.tourAuthoring.removeKeyPoint(this.id(), point.id);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not delete the key point.'));
    } finally {
      this.tour.reload();
      this.narration.reload();
      this.pending.set(false);
    }
  }
}

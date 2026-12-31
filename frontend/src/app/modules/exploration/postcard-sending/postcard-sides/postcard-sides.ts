import { Component, computed, input } from '@angular/core';
import { Map, MapPin } from '../../../../shared/map/map';
import { LocationDto } from '../../api/exploration-api-types';

export type PostcardSide = 'front' | 'back';

@Component({
  imports: [Map],
  selector: 'app-postcard-sides',
  styleUrl: './postcard-sides.scss',
  templateUrl: './postcard-sides.html',
})
export class PostcardSides {
  readonly keyPointName = input.required<string>();
  readonly image = input.required<string>();
  readonly location = input.required<LocationDto>();
  readonly excerpt = input.required<string>();
  readonly message = input.required<string | null>();

  // The side turned toward the viewer; without it both sides are shown, one below the other.
  readonly visibleSide = input<PostcardSide | null>(null);

  protected readonly pins = computed<MapPin[]>(() => [
    {
      latitude: this.location().latitude,
      longitude: this.location().longitude,
      label: this.keyPointName(),
    },
  ]);
}

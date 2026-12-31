import { Component, computed, input, output } from '@angular/core';

// The images of one place in a prepared blog, in order: a key point, or the images on no key point yet.
// An image is moved in two clicks: first on the image, then on the place where it should stand.
@Component({
  selector: 'app-tour-blog-images',
  styleUrl: './tour-blog-images.scss',
  templateUrl: './tour-blog-images.html',
})
export class TourBlogImages {
  readonly images = input.required<string[]>();
  readonly alt = input.required<string>();
  // The image waiting for its new place, wherever it stands now; null when none is selected.
  readonly selectedImage = input<string | null>(null);
  // Whether the selected image can be placed among these images.
  readonly placing = input(false);
  readonly pending = input(false);

  readonly selectImage = output<string>();
  // The position is counted from zero among the images without the moved one, as the server counts it.
  readonly placeImage = output<number>();

  // -1 when the selected image stands somewhere else.
  private readonly selectedIndex = computed(() =>
    this.images().findIndex((image) => image === this.selectedImage()),
  );

  // Gap 0 is before the first image. The two gaps next to the selected image would leave it where it is.
  protected canPlaceAt(gap: number): boolean {
    const selected = this.selectedIndex();
    return this.placing() && (selected === -1 || (gap !== selected && gap !== selected + 1));
  }

  protected placeAt(gap: number): void {
    const selected = this.selectedIndex();
    this.placeImage.emit(selected !== -1 && gap > selected ? gap - 1 : gap);
  }
}

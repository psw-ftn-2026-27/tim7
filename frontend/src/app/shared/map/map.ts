import {
  Component,
  ElementRef,
  OnDestroy,
  effect,
  inject,
  input,
  output,
  signal,
  untracked,
} from '@angular/core';
import * as L from 'leaflet';
import { pathLengthKm } from './path-length';

export interface MapPin {
  latitude: number;
  longitude: number;
  label?: string;
  // Whether the user reached this point; without it the pin looks ordinary.
  state?: 'reached' | 'missed';
}

const NOVI_SAD: L.LatLngTuple = [45.2671, 19.8335];
const DEFAULT_ZOOM = 13;

@Component({
  selector: 'app-map',
  styleUrl: './map.scss',
  templateUrl: './map.html',
})
export class Map implements OnDestroy {
  readonly pins = input<MapPin[]>([]);
  readonly showPath = input(false);
  readonly picking = input(false);
  readonly initialLocation = input<MapPin | null>(null);
  readonly selectedIcon = input<'pin' | 'person'>('pin');
  readonly circleCenter = input<MapPin | null>(null);
  readonly circleRadiusKm = input(0);
  readonly userPosition = input<MapPin | null>(null);
  readonly walkedPath = input<MapPin[][]>([]);
  readonly framePins = input(false);

  readonly pathLength = output<number>();
  readonly locationPicked = output<MapPin>();

  // Platform-approved deviation from the Angular subset: Leaflet draws into the host
  // element, so every <app-map> gets its own map. Modules must not copy this.
  private readonly host: HTMLElement = inject(ElementRef).nativeElement;
  private readonly map = L.map(this.host);
  private readonly pinLayer = L.layerGroup().addTo(this.map);
  private selectedMarker: L.Layer | null = null;
  // Where the selected pin is, so the circle can follow it in picking mode.
  private readonly selectedLocation = signal<MapPin | null>(null);
  private circle: L.Circle | null = null;
  // The points last framed with framePins, so the same points do not move the view again.
  private framedPoints = '';

  constructor() {
    L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
      maxZoom: 19,
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
    }).addTo(this.map);

    this.map.on('click', (event: L.LeafletMouseEvent) => {
      if (!this.picking()) {
        return;
      }
      const location = { latitude: event.latlng.lat, longitude: event.latlng.lng };
      this.placeSelectedMarker(location);
      this.locationPicked.emit(location);
    });

    // Leaflet lives outside the component tree, so an effect redraws it when the inputs change.
    // Pins, user and path: redraw them, report the length, and frame the view.
    // With a user position the path starts at the user, but the length counts only the pins.
    // The walked path is one line per active period, never joined across a pause: its points get
    // no pins and do not count in the length.
    effect(() => {
      const pins = this.pins();
      const showPath = this.showPath();
      const user = this.userPosition();
      const walkedPath = this.walkedPath();
      this.pinLayer.clearLayers();
      if (showPath) {
        const pathPoints = user ? [user, ...pins] : pins;
        this.pinLayer.addLayer(
          L.polyline(pathPoints.map(toLatLng), {
            color: this.token('--color-accent'),
            weight: 4,
            opacity: 0.6,
            interactive: false,
          }),
        );
        this.pathLength.emit(pathLengthKm(pins));
      }
      for (const period of walkedPath) {
        this.pinLayer.addLayer(
          L.polyline(period.map(toLatLng), {
            color: this.token('--color-danger'),
            weight: 3,
            dashArray: '6 6',
            interactive: false,
          }),
        );
      }
      pins.forEach((pin, index) => {
        this.pinLayer.addLayer(this.pinMarker(pin, showPath ? index + 1 : null, pins.length));
      });
      if (user) {
        this.pinLayer.addLayer(
          L.marker(toLatLng(user), {
            icon: this.personIcon(),
            interactive: false,
            keyboard: false,
          }),
        );
      }
      untracked(() => this.frameView());
    });

    // Picking: show the selected pin at the initial location, or no selected pin without one.
    effect(() => {
      this.placeSelectedMarker(this.picking() ? this.initialLocation() : null);
    });

    // Circle: redraw it when its centre or radius changes. In picking mode the centre is the
    // selected pin, so the circle follows every click; otherwise it is the circleCenter input.
    effect(() => {
      const center = this.picking() ? this.selectedLocation() : this.circleCenter();
      const radiusKm = this.circleRadiusKm();
      untracked(() => this.drawCircle(center, radiusKm));
    });
  }

  ngOnDestroy(): void {
    this.map.remove();
  }

  private placeSelectedMarker(location: MapPin | null): void {
    this.selectedMarker?.remove();
    this.selectedMarker = null;
    this.selectedLocation.set(location);
    if (!location) {
      return;
    }
    // The selected pin ignores clicks, so a click on it reaches the map and moves it.
    if (this.selectedIcon() === 'person') {
      this.selectedMarker = L.marker(toLatLng(location), {
        icon: this.personIcon(),
        interactive: false,
        keyboard: false,
      }).addTo(this.map);
    } else {
      this.selectedMarker = L.circleMarker(toLatLng(location), {
        radius: 11,
        color: this.token('--color-surface'),
        weight: 3,
        fillColor: this.token('--color-danger'),
        fillOpacity: 1,
        interactive: false,
      }).addTo(this.map);
    }
  }

  // At most one circle: the old one is always removed first. Leaflet takes the radius in metres.
  private drawCircle(center: MapPin | null, radiusKm: number): void {
    const previousRadius = this.circle?.getRadius() ?? null;
    this.circle?.remove();
    this.circle = null;
    if (!center || radiusKm <= 0) {
      return;
    }
    const radius = radiusKm * 1000;
    // The circle ignores clicks, so a click inside it still reaches the map or the pin below.
    this.circle = L.circle(toLatLng(center), {
      radius,
      color: this.token('--color-accent'),
      weight: 2,
      fillColor: this.token('--color-accent'),
      fillOpacity: 0.1,
      interactive: false,
    }).addTo(this.map);
    this.circle.bringToBack();
    // When the circle appears or its radius changes, frame it whole; a new centre keeps the view.
    if (radius !== previousRadius) {
      this.map.fitBounds(this.circle.getBounds(), { padding: [24, 24] });
    }
  }

  // A figure of a person, for the user's own position. The markup is a constant, never user text.
  private personIcon(): L.DivIcon {
    const fill = this.token('--color-danger');
    const outline = this.token('--color-surface');
    return L.divIcon({
      className: '',
      iconSize: [28, 36],
      iconAnchor: [14, 34],
      html:
        `<svg width="28" height="36" viewBox="0 0 28 36" aria-label="Your position">` +
        `<circle cx="14" cy="7" r="5.5" fill="${fill}" stroke="${outline}" stroke-width="2"/>` +
        `<path d="M5 33 L8 16 Q14 12 20 16 L23 33 Z" fill="${fill}" stroke="${outline}" stroke-width="2"/>` +
        `</svg>`,
    });
  }

  // A click on a pin opens its popup and does not reach the map, so it never picks a location.
  private pinMarker(pin: MapPin, order: number | null, count: number): L.CircleMarker {
    // A missed point is hollow and grey, so it differs from the others by more than colour.
    const missed = pin.state === 'missed';
    const marker = L.circleMarker(toLatLng(pin), {
      radius: 8,
      color: this.token(missed ? '--color-text-muted' : '--color-surface'),
      weight: 3,
      fillColor: this.token(missed ? '--color-surface' : '--color-accent'),
      fillOpacity: 1,
      bubblingMouseEvents: false,
    });
    marker.bindPopup(popupContent(pin, order, count), { offset: [0, -6] });
    if (pin.label) {
      marker.bindTooltip(textElement('span', pin.label), { direction: 'top', offset: [0, -8] });
    }
    return marker;
  }

  // Picking centres on the initial location, or on the default centre without one.
  // Otherwise the view frames every pin, the user position and the walked path. With framePins it
  // does so in picking mode too, but only when a point changed, so a user who is looking for a
  // place to click keeps the view when the page only reloads the same pins.
  private frameView(): void {
    const initialLocation = this.initialLocation();
    const user = this.userPosition();
    let points = [...(user ? [user] : []), ...this.pins(), ...this.walkedPath().flat()].map(
      toLatLng,
    );
    if (this.framePins()) {
      const newPoints = JSON.stringify(points);
      if (newPoints === this.framedPoints) {
        return;
      }
      this.framedPoints = newPoints;
    } else if (this.picking()) {
      points = initialLocation ? [toLatLng(initialLocation)] : [];
    }
    if (points.length === 0) {
      this.map.setView(NOVI_SAD, DEFAULT_ZOOM);
    } else if (points.length === 1) {
      this.map.setView(points[0], DEFAULT_ZOOM);
    } else {
      this.map.fitBounds(L.latLngBounds(points), { padding: [24, 24] });
    }
  }

  // Leaflet draws SVG outside the component's styles, so colours are read from the tokens.
  private token(name: string): string {
    return getComputedStyle(this.host).getPropertyValue(name).trim();
  }
}

function toLatLng(pin: MapPin): L.LatLngTuple {
  return [pin.latitude, pin.longitude];
}

// The popup shows the order (only with a path), the label, the state (only when set) and the coordinates.
function popupContent(pin: MapPin, order: number | null, count: number): HTMLElement {
  const content = document.createElement('div');
  if (order !== null) {
    content.append(textElement('div', `Point ${order} of ${count}`));
  }
  if (pin.label) {
    const line = document.createElement('div');
    line.append(textElement('strong', pin.label));
    content.append(line);
  }
  if (pin.state) {
    content.append(textElement('div', pin.state === 'reached' ? 'Reached' : 'Missed'));
  }
  content.append(textElement('div', `${pin.latitude.toFixed(5)}, ${pin.longitude.toFixed(5)}`));
  return content;
}

// Leaflet treats a string as HTML, so labels written by users are passed as text in an element.
function textElement(tag: string, text: string): HTMLElement {
  const element = document.createElement(tag);
  element.textContent = text;
  return element;
}

import { Routes } from '@angular/router';
import { CreateTour } from './tour-authoring/create-tour/create-tour';
import { CreateTourFromZone } from './tour-authoring/create-tour-from-zone/create-tour-from-zone';
import { MyTourDetail } from './tour-authoring/my-tour-detail/my-tour-detail';
import { MyTours } from './tour-authoring/my-tours/my-tours';
import { TourDetail } from './tour-browsing/tour-detail/tour-detail';
import { TourList } from './tour-browsing/tour-list/tour-list';
import { TourMapSearch } from './tour-browsing/tour-map-search/tour-map-search';
import { QueryZones } from './location-search-analytics/query-zones/query-zones';
import { ActiveTour } from './tour-execution-tracking/active-tour/active-tour';
import { TourPreferences } from './tour-preference-setup/tour-preferences/tour-preferences';

export const explorationRoutes: Routes = [
  { path: '', component: TourList },
  { path: 'mine', component: MyTours },
  { path: 'mine/:id', component: MyTourDetail },
  { path: 'create', component: CreateTour },
  { path: 'preferences', component: TourPreferences },
  { path: 'map', component: TourMapSearch },
  // Before ':id', which would otherwise take 'active' as a tour id.
  { path: 'active', component: ActiveTour },
  { path: 'query-zones', component: QueryZones },
  {
    path: 'create-from-zone/:row/:column/:from/:to/:latitude/:longitude',
    component: CreateTourFromZone,
  },
  { path: ':id', component: TourDetail },
];

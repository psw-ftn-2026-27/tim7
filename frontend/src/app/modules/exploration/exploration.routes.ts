import { Routes } from '@angular/router';
import { CreateTour } from './tour-authoring/create-tour/create-tour';
import { MyTourDetail } from './tour-authoring/my-tour-detail/my-tour-detail';
import { MyTours } from './tour-authoring/my-tours/my-tours';
import { TourDetail } from './tour-browsing/tour-detail/tour-detail';
import { TourList } from './tour-browsing/tour-list/tour-list';
import { TourMapSearch } from './tour-browsing/tour-map-search/tour-map-search';
import { TourExecutionDetail } from './tour-execution-browsing/tour-execution-detail/tour-execution-detail';
import { TourExecutionList } from './tour-execution-browsing/tour-execution-list/tour-execution-list';
import { ActiveTour } from './tour-execution-tracking/active-tour/active-tour';
import { TourPreferences } from './tour-preference-setup/tour-preferences/tour-preferences';

export const explorationRoutes: Routes = [
  { path: '', component: TourList },
  { path: 'mine', component: MyTours },
  { path: 'mine/:id', component: MyTourDetail },
  { path: 'create', component: CreateTour },
  { path: 'preferences', component: TourPreferences },
  { path: 'map', component: TourMapSearch },
  // Before ':id', which would otherwise take 'active' or 'executions' as a tour id.
  { path: 'active', component: ActiveTour },
  { path: 'executions', component: TourExecutionList },
  { path: 'executions/:id', component: TourExecutionDetail },
  { path: ':id', component: TourDetail },
];

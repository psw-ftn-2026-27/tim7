import { Routes } from '@angular/router';
import { PostcardStatistics } from './postcard-analytics/postcard-statistics/postcard-statistics';
import { CreatePostcard } from './postcard-sending/create-postcard/create-postcard';
import { MyPostcards } from './postcard-sending/my-postcards/my-postcards';
import { PostcardDetail } from './postcard-sending/postcard-detail/postcard-detail';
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
  { path: 'mine/:id/postcards', component: PostcardStatistics },
  { path: 'create', component: CreateTour },
  { path: 'preferences', component: TourPreferences },
  { path: 'map', component: TourMapSearch },
  // Before ':id', which would otherwise take 'active', 'postcards' or 'executions' as a tour id.
  { path: 'active', component: ActiveTour },
  { path: 'postcards', component: MyPostcards },
  { path: 'postcards/create/:tourId/:keyPointId', component: CreatePostcard },
  // The link a tourist sends: this page opens without sign-in.
  { path: 'postcards/:id', component: PostcardDetail },
  { path: 'executions', component: TourExecutionList },
  { path: 'executions/:id', component: TourExecutionDetail },
  { path: ':id', component: TourDetail },
  // The same page, opened from a postcard: a tour started there remembers the postcard.
  { path: ':id/from-postcard/:postcardId', component: TourDetail },
];

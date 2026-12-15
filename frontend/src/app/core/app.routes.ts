import { Routes } from '@angular/router';
import { ChatDemo } from './chat-demo/chat-demo';
import { Home } from './home/home';
import { JobOverview } from './jobs/job-overview/job-overview';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { MapDemo } from './map-demo/map-demo';
import { Privacy } from './privacy/privacy';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'map-demo', component: MapDemo },
  { path: 'chat-demo', component: ChatDemo },
  { path: 'privacy', component: Privacy },
  { path: 'jobs', component: JobOverview },
  {
    path: 'exploration',
    loadChildren: () =>
      import('../modules/exploration/exploration.routes').then((m) => m.explorationRoutes),
  },
  {
    path: 'games',
    loadChildren: () => import('../modules/games/games.routes').then((m) => m.gamesRoutes),
  },
  {
    path: 'social',
    loadChildren: () => import('../modules/social/social.routes').then((m) => m.socialRoutes),
  },
  {
    path: 'identity',
    loadChildren: () =>
      import('../modules/identity/identity.routes').then((m) => m.identityRoutes),
  },
  {
    path: 'payment',
    loadChildren: () => import('../modules/payment/payment.routes').then((m) => m.paymentRoutes),
  },
];

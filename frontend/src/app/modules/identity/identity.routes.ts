import { Routes } from '@angular/router';
import { MyFollowing } from './following/my-following/my-following';
import { UserSearch } from './following/user-search/user-search';
import { MyProfile } from './profile/my-profile/my-profile';

export const identityRoutes: Routes = [
  { path: 'users', component: UserSearch },
  { path: 'following', component: MyFollowing },
  { path: 'profile', component: MyProfile },
];

import { Routes } from '@angular/router';
import { MyFollowed } from './following/my-followed/my-followed';
import { MyFollowers } from './following/my-followers/my-followers';
import { MyFollowing } from './following/my-following/my-following';
import { UserSearch } from './following/user-search/user-search';
import { MyProfile } from './profile/my-profile/my-profile';

export const identityRoutes: Routes = [
  { path: 'users', component: UserSearch },
  { path: 'following', component: MyFollowing },
  { path: 'followers', component: MyFollowers },
  { path: 'followed', component: MyFollowed },
  { path: 'profile', component: MyProfile },
];

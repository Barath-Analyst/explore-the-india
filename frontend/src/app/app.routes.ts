import { Routes } from '@angular/router';
import { roleGuard } from './core/guards';
import { AccountPage } from './pages/account.page';
import { AdminPage } from './pages/admin.page';
import { DetailPage } from './pages/detail.page';
import { FavouritesPage } from './pages/favorites.page';
import { HomePage } from './pages/home.page';
import { PlacesPage } from './pages/places.page';

export const routes: Routes = [
  { path: '', component: HomePage, title: 'Explore the India | Find your somewhere' },
  { path: 'places', component: PlacesPage, title: 'Places | Explore the India' },
  { path: 'places/:id', component: DetailPage, title: 'Place details | Explore the India' },
  { path: 'login/user', component: AccountPage, data: { role: 'User' }, title: 'Traveller sign in | Explore the India' },
  { path: 'login/admin', component: AccountPage, data: { role: 'Admin' }, title: 'Admin sign in | Explore the India' },
  { path: 'register/user', component: AccountPage, data: { role: 'User' }, title: 'Join the journey | Explore the India' },
  { path: 'register/admin', component: AccountPage, data: { role: 'Admin' }, title: 'Admin registration | Explore the India' },
  { path: 'favourites', component: FavouritesPage, canActivate: [roleGuard], data: { role: 'User' }, title: 'My favourites | Explore the India' },
  { path: 'admin', component: AdminPage, canActivate: [roleGuard], data: { role: 'Admin' }, title: 'Admin dashboard | Explore the India' },
  { path: '**', redirectTo: '' }
];

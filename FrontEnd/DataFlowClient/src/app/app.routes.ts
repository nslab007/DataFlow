import { Routes } from '@angular/router';
import { FeedListComponent } from './features/feed-list/feed-list/feed-list.component';
import { authGuard } from './guard/auth.guard';
import { LoginComponent } from './features/login/login/login.component';

export const routes: Routes = [
  { path: "", redirectTo: "feeds", pathMatch: "full" },
  { path: "feeds", component: FeedListComponent, canActivate: [authGuard] },
  { path: "login", component: LoginComponent },
];

import { Routes } from '@angular/router';
import { FeedListComponent } from './features/feed-list/feed-list/feed-list.component';
import { authGuard } from './guard/auth.guard';
import { LoginComponent } from './features/login/login/login.component';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { SecondaryLayoutComponent } from './layouts/secondary-layout/secondary-layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { SentimentsComponent } from './features/sentiments/sentiments.component';
import { MarketComponent } from './features/market/market.component';
import { LogScreenComponent } from './features/log-screen/log-screen.component';
import { SettingsModule } from './features/settings/settings.module';
export const routes: Routes = [
  // MainLayoutComponent is containing the topbar
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: 'dashboard', component: DashboardComponent },
      { path: 'feeds', component: FeedListComponent },
      { path: 'sentiments', component: SentimentsComponent },
      { path: 'market', component: MarketComponent },
      { path: 'logs', component: LogScreenComponent },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'settings',
        loadChildren: () =>
          import('./features/settings/settings.module').then(
            (x) => x.SettingsModule
          ),
      },
    ],
    canActivate: [authGuard],
  },

  // SecondaryLayoutComponent do not have topbar, it's used for transversal pages like errors, logins, ...
  {
    path: '',
    component: SecondaryLayoutComponent,
    children: [{ path: 'login', component: LoginComponent }],
  },
];

import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { IngestionSettingsComponent } from './ingestion-settings/ingestion-settings.component';
import { SettingsLayoutComponent } from './settings-layout/settings-layout.component';
import { PreferencesComponent } from './preferences/preferences.component';

const routes: Routes = [
  {
    path: '',
    component: SettingsLayoutComponent,
    children: [
      { path: '', redirectTo: 'tickers', pathMatch: 'full' },
      { path: 'tickers', component: IngestionSettingsComponent },
      { path: 'preferences', component: PreferencesComponent },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class SettingsRoutingModule {}

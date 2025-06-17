import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SettingsComponent } from './settings/settings.component';
import { IngestionSettingsComponent } from './settings/ingestion/ingestion-settings/ingestion-settings.component';

const routes: Routes = [
  { path: '', component: SettingsComponent },
  { path: 'ingestion', component: IngestionSettingsComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class SettingsRoutingModule {}

import { Component, OnInit } from '@angular/core';
import { IngestionConfigurationService } from '../../../services/features/settings/ingestion-configuration.service';
import { IngestionConfigurationResource } from '../../../models/ingestion-configuration.resource';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import {
  MatButtonToggleChange,
  MatButtonToggleModule,
} from '@angular/material/button-toggle';

import { MatSidenavModule } from '@angular/material/sidenav';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';


@Component({
  selector: 'app-ingestion-settings',
  standalone: true,
  imports: [
    FormsModule,
    MatToolbarModule,
    MatListModule,
    MatButtonToggleModule,
    MatIconModule,
    MatSidenavModule,
    MatFormField,
    MatLabel,
    MatCheckboxModule,
    MatButtonModule
  ],
  templateUrl: './ingestion-settings.component.html',
  styleUrl: './ingestion-settings.component.scss',
})
export class IngestionSettingsComponent implements OnInit {
  public ingestionConfigs: IngestionConfigurationResource[] = [];
  constructor(private ingestionConfigService: IngestionConfigurationService) {}
  ngOnInit(): void {
    this.ingestionConfigService
      .getAllIngestionConfigurations$()
      .subscribe((x) => (this.ingestionConfigs = x));
  }

  onToggleChanged(
    event: MatButtonToggleChange,
    configuration: IngestionConfigurationResource
  ) {
    configuration.enabled = event.value === 'true';
    this.ingestionConfigService
      .updateConfiguration$(configuration)
      .subscribe((x) => console.log('updated', x));
  }

  onDeleteClick(configuration: IngestionConfigurationResource): void {
    
  }

  onAddClicked() {

  }
}

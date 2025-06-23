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
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { IngestionSettingsCreationDialogComponent } from './ingestion-settings-creation-dialog/ingestion-settings-creation-dialog.component';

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
    MatCheckboxModule,
    MatButtonModule,
    MatDialogModule,
  ],
  templateUrl: './ingestion-settings.component.html',
  styleUrl: './ingestion-settings.component.scss',
})
export class IngestionSettingsComponent implements OnInit {
  public ingestionConfigs: IngestionConfigurationResource[] = [];

  constructor(
    private ingestionConfigService: IngestionConfigurationService,
    public matDialog: MatDialog
  ) {}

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
    this.ingestionConfigService
      .deleteConfiguration$(configuration.id)
      .subscribe((x) => {
        this.ingestionConfigs = this.ingestionConfigs.filter(
          (x) => x.id != configuration.id
        );
      });
  }

  protected onAddClicked() {
    const dialogRef = this.matDialog.open(
      IngestionSettingsCreationDialogComponent
    );
    dialogRef
      .afterClosed()
      .subscribe(
        (x) => (this.ingestionConfigs = [x, ...this.ingestionConfigs])
      );
  }
}

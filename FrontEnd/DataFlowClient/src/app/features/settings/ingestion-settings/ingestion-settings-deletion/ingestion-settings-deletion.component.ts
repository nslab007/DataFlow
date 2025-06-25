import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
  selector: 'app-ingestion-settings-deletion',
  standalone: true,
  imports: [
    MatDialogModule,
    MatButtonModule,
    CommonModule,
    MatFormFieldModule,
    FormsModule,
  ],
  templateUrl: './ingestion-settings-deletion.component.html',
  styleUrl: './ingestion-settings-deletion.component.scss',
})
export class IngestionSettingsDeletionComponent {
  constructor(
    public matDialogRef: MatDialogRef<IngestionSettingsDeletionComponent>
  ) {}

  protected YesClicked(): void {
    this.matDialogRef.close(true);
  }

  protected NoClicked(): void {
    this.matDialogRef.close(false);
  }
}

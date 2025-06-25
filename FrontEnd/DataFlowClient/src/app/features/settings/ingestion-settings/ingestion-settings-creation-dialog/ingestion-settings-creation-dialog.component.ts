import { Component, Inject } from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { IngestionConfigurationResource } from '../../../../models/ingestion-configuration.resource';
import { MatFormFieldModule } from '@angular/material/form-field';
import {
  FormBuilder,
  FormGroup,
  FormsModule,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatIconModule } from '@angular/material/icon';
import { IngestionConfigurationService } from '../../../../services/features/settings/ingestion-configuration.service';
@Component({
  selector: 'app-ingestion-settings-creation-dialog',
  standalone: true,
  imports: [
    MatFormFieldModule,
    FormsModule,
    MatInputModule,
    MatButtonModule,
    MatFormFieldModule,
    ReactiveFormsModule,
    CommonModule,
    MatDialogModule,
    MatButtonToggleModule,
    MatIconModule,
  ],
  templateUrl: './ingestion-settings-creation-dialog.component.html',
  styleUrl: './ingestion-settings-creation-dialog.component.scss',
})
export class IngestionSettingsCreationDialogComponent {
  protected form: FormGroup;
  protected updateMode: boolean = false;
  protected buttonText: string = 'Create';
  constructor(
    public matDaliogRef: MatDialogRef<IngestionSettingsCreationDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: IngestionConfigurationResource,
    private formBuilder: FormBuilder,
    private ingestionConfigurationService: IngestionConfigurationService
  ) {
    if (data != null) {
      this.updateMode = true;
      this.buttonText = 'Update';
    }
    this.form = this.formBuilder.group({
      function: [
        data?.function ?? '',
        [Validators.required, Validators.minLength(3)],
      ],
      tickers: [
        data?.tickers ?? '',
        [Validators.required, Validators.minLength(3)],
      ],
      active: [data?.enabled?.toString() ?? 'false '],
    });
  }

  protected onSubmit(): void {
    if (this.form.valid) {
      const resource = {
        tickers: this.form.value.tickers,
        enabled: this.form.value.active === 'true',
        function: this.form.value.function,
      } as IngestionConfigurationResource;

      if (this.updateMode) {
        resource.id = this.data.id;
        this.ingestionConfigurationService
          .updateConfiguration$(resource)
          .subscribe((x) => this.matDaliogRef.close(x));
        return;
      }

      this.ingestionConfigurationService
        .createConfiguration$(resource)
        .subscribe((x) => this.matDaliogRef.close(x));
    }
  }
}

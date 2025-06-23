import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IngestionSettingsCreationDialogComponent } from './ingestion-settings-creation-dialog.component';

describe('IngestionSettingsCreationDialogComponent', () => {
  let component: IngestionSettingsCreationDialogComponent;
  let fixture: ComponentFixture<IngestionSettingsCreationDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IngestionSettingsCreationDialogComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IngestionSettingsCreationDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IngestionSettingsComponent } from './ingestion-settings.component';

describe('IngestionSettingsComponent', () => {
  let component: IngestionSettingsComponent;
  let fixture: ComponentFixture<IngestionSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IngestionSettingsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IngestionSettingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

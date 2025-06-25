import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IngestionSettingsDeletionComponent } from './ingestion-settings-deletion.component';

describe('IngestionSettingsDeletionComponent', () => {
  let component: IngestionSettingsDeletionComponent;
  let fixture: ComponentFixture<IngestionSettingsDeletionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IngestionSettingsDeletionComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IngestionSettingsDeletionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

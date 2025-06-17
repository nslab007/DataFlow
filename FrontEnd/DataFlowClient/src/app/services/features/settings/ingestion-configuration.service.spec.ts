import { TestBed } from '@angular/core/testing';

import { IngestionConfigurationService } from './ingestion-configuration.service';

describe('IngestionConfigurationService', () => {
  let service: IngestionConfigurationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(IngestionConfigurationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

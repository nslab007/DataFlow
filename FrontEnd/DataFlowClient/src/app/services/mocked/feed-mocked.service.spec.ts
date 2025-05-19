import { TestBed } from '@angular/core/testing';

import { FeedMockedService } from './feed-mocked.service';

describe('FeedMockedService', () => {
  let service: FeedMockedService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FeedMockedService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

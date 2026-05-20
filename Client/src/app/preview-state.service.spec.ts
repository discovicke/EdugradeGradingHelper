import { TestBed } from '@angular/core/testing';

import { PreviewStateService } from './preview-state.service';

describe('PreviewStateService', () => {
  let service: PreviewStateService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PreviewStateService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

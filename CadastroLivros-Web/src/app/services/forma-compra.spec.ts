import { TestBed } from '@angular/core/testing';

import { FormaCompra } from './forma-compra';

describe('FormaCompra', () => {
  let service: FormaCompra;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FormaCompra);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FormaCompraForm } from './forma-compra-form';

describe('FormaCompraForm', () => {
  let component: FormaCompraForm;
  let fixture: ComponentFixture<FormaCompraForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormaCompraForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FormaCompraForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

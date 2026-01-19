import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FormaCompraLista } from './forma-compra-lista';

describe('FormaCompraLista', () => {
  let component: FormaCompraLista;
  let fixture: ComponentFixture<FormaCompraLista>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FormaCompraLista]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FormaCompraLista);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

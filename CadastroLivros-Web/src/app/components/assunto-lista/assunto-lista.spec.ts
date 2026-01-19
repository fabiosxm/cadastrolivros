import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssuntoLista } from './assunto-lista';

describe('AssuntoLista', () => {
  let component: AssuntoLista;
  let fixture: ComponentFixture<AssuntoLista>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssuntoLista]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssuntoLista);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

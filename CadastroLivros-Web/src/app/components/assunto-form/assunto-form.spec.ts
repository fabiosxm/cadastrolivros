import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssuntoForm } from './assunto-form';

describe('AssuntoForm', () => {
  let component: AssuntoForm;
  let fixture: ComponentFixture<AssuntoForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AssuntoForm]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssuntoForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

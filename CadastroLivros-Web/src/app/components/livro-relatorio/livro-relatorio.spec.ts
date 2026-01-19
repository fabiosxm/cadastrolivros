import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LivroRelatorio } from './livro-relatorio';

describe('LivroRelatorio', () => {
  let component: LivroRelatorio;
  let fixture: ComponentFixture<LivroRelatorio>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LivroRelatorio],
    }).compileComponents();

    fixture = TestBed.createComponent(LivroRelatorio);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

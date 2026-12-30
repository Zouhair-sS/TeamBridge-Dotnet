import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EvenementForm } from './evenement-form';

describe('EvenementForm', () => {
  let component: EvenementForm;
  let fixture: ComponentFixture<EvenementForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EvenementForm],
    }).compileComponents();

    fixture = TestBed.createComponent(EvenementForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

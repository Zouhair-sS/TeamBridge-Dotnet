import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EvenementCalendar } from './evenement-calendar';

describe('EvenementCalendar', () => {
  let component: EvenementCalendar;
  let fixture: ComponentFixture<EvenementCalendar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EvenementCalendar],
    }).compileComponents();

    fixture = TestBed.createComponent(EvenementCalendar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

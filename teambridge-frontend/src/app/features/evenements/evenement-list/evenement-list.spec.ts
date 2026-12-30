import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EvenementList } from './evenement-list';

describe('EvenementList', () => {
  let component: EvenementList;
  let fixture: ComponentFixture<EvenementList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EvenementList],
    }).compileComponents();

    fixture = TestBed.createComponent(EvenementList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompetenceMatrix } from './competence-matrix';

describe('CompetenceMatrix', () => {
  let component: CompetenceMatrix;
  let fixture: ComponentFixture<CompetenceMatrix>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompetenceMatrix],
    }).compileComponents();

    fixture = TestBed.createComponent(CompetenceMatrix);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

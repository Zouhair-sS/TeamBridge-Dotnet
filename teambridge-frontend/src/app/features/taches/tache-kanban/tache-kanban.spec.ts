import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TacheKanban } from './tache-kanban';

describe('TacheKanban', () => {
  let component: TacheKanban;
  let fixture: ComponentFixture<TacheKanban>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TacheKanban],
    }).compileComponents();

    fixture = TestBed.createComponent(TacheKanban);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

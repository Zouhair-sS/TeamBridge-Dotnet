import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EquipeList } from './equipe-list';

describe('EquipeList', () => {
  let component: EquipeList;
  let fixture: ComponentFixture<EquipeList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EquipeList],
    }).compileComponents();

    fixture = TestBed.createComponent(EquipeList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

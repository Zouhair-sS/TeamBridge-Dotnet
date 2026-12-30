import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EquipeDetail } from './equipe-detail';

describe('EquipeDetail', () => {
  let component: EquipeDetail;
  let fixture: ComponentFixture<EquipeDetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EquipeDetail],
    }).compileComponents();

    fixture = TestBed.createComponent(EquipeDetail);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FindOrder } from './find-order';

describe('FindOrder', () => {
  let component: FindOrder;
  let fixture: ComponentFixture<FindOrder>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FindOrder],
    }).compileComponents();

    fixture = TestBed.createComponent(FindOrder);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

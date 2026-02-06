import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HarimResultComponent } from './harim-result.component';

describe('HarimResultComponent', () => {
  let component: HarimResultComponent;
  let fixture: ComponentFixture<HarimResultComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HarimResultComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HarimResultComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

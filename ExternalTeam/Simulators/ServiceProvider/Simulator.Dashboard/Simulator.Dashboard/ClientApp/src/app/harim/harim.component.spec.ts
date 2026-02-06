import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HarimComponent } from './harim.component';

describe('HarimComponent', () => {
  let component: HarimComponent;
  let fixture: ComponentFixture<HarimComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HarimComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HarimComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

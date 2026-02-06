import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SahandComponent } from './sahand.component';

describe('SahandComponent', () => {
  let component: SahandComponent;
  let fixture: ComponentFixture<SahandComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SahandComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SahandComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

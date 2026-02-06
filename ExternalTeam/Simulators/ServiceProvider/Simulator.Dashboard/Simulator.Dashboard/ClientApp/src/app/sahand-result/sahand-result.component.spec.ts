import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SahandResultComponent } from './sahand-result.component';

describe('SahandResultComponent', () => {
  let component: SahandResultComponent;
  let fixture: ComponentFixture<SahandResultComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SahandResultComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SahandResultComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

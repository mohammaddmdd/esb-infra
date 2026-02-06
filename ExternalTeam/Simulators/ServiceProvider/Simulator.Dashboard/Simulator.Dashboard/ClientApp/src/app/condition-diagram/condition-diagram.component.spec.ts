import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConditionDiagramComponent } from './condition-diagram.component';

describe('ConditionDiagramComponent', () => {
  let component: ConditionDiagramComponent;
  let fixture: ComponentFixture<ConditionDiagramComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ConditionDiagramComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ConditionDiagramComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

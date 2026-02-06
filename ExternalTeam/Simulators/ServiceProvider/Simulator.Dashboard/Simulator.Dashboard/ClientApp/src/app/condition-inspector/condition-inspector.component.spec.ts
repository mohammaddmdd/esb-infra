import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConditionInspectorComponent } from './condition-inspector.component';

describe('ConditionInspectorComponent', () => {
  let component: ConditionInspectorComponent;
  let fixture: ComponentFixture<ConditionInspectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ConditionInspectorComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ConditionInspectorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

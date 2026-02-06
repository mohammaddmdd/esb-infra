import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GenerateSimulationComponent } from './generate-simulation.component';

describe('GenerateSimulationComponent', () => {
  let component: GenerateSimulationComponent;
  let fixture: ComponentFixture<GenerateSimulationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ GenerateSimulationComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(GenerateSimulationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SearchPostmanComponent } from './search-postman.component';

describe('SearchPostmanComponent', () => {
  let component: SearchPostmanComponent;
  let fixture: ComponentFixture<SearchPostmanComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SearchPostmanComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SearchPostmanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

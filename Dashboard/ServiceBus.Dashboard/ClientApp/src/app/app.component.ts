import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { Location } from '@angular/common';
import { MenuModel } from './shared/models/menu.model';
import { MenuComponent } from './shared/template/menu/menu.component';
import { TranslateService } from '@ngx-translate/core';
import { ToastrService } from 'ngx-toastr';
import { BaseComponent } from './shared/base.component';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent extends BaseComponent implements OnInit  {
  public componentName: string = "App";

  public searchInput = '';
  @ViewChild('menu') menuComponent: MenuComponent;

  public getIsComponentDirty(): boolean {
    return false;
  }

  ngOnInit(): void {
  }


}

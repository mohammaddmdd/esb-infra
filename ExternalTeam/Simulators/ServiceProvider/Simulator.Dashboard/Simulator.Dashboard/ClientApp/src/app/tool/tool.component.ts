import {Component, OnInit} from '@angular/core';
import {SelectEvent} from "@progress/kendo-angular-layout";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";

const defaultItems: BreadCrumbItem[] = [
  {
    text: "Tools",
    title: "tools",
    icon: "home",
  },
];

@Component({
  selector: 'app-tool',
  templateUrl: './tool.component.html',
  styleUrls: ['./tool.component.css']
})

export class ToolComponent implements OnInit {

  constructor() {
  }


  ngOnInit(): void {}


  public items: BreadCrumbItem[] = [...defaultItems];

  public onTabSelect(e: SelectEvent): void {
    console.log(e);
  }
}

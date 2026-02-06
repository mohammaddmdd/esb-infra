import { NgModule } from "@angular/core";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { BrowserModule } from "@angular/platform-browser";
import { CommonModule } from "@angular/common";
import { LoginComponent } from "./login/login.component";
import { LoginService } from "./login/login.service";
import { LoginManagement } from "./login/login.management";
import { ComponentModule } from "./Components/component.module";
import { SharedModule } from "../shared/shared.module";


@NgModule({
  declarations: [
    LoginComponent,

  ],
  imports: [
    CommonModule,
    ComponentModule,
    FormsModule,
    SharedModule
  ],
  providers: [
    LoginService,
    LoginManagement

  ]
})
export class EsbModule { }

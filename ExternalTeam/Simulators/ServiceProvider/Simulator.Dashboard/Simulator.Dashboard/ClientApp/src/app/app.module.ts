import {RouterModule} from "@angular/router";
import {AppComponent} from './app.component';
import {NgHttpLoaderModule} from "ng-http-loader";
import {ApiComponent} from './api/api.component';
import {CookieService} from "ngx-cookie-service";
import {NgbModule} from '@ng-bootstrap/ng-bootstrap';
import {AppRoutingModule} from "./app-routing.module";
import {LoginComponent} from './login/login.component';
import {GlobalService} from "./_services/global-service";
import {BrowserModule} from '@angular/platform-browser';
import {GridModule} from "@progress/kendo-angular-grid";
import {FooterComponent} from './footer/footer.component';
import {PopupModule} from "@progress/kendo-angular-popup";
import {LabelModule} from "@progress/kendo-angular-label";
import {ModuleComponent} from './module/module.component';
import {InputsModule} from "@progress/kendo-angular-inputs";
import {ButtonModule} from "@progress/kendo-angular-buttons";
import {FormsModule, ReactiveFormsModule} from "@angular/forms";
import {ScenarioComponent} from './scenario/scenario.component';
import {NotFoundComponent} from './not-found/not-found.component';
import {ApiModalComponent} from './api-modal/api-modal.component';
import { FileUploadComponent } from './file-upload/file-upload.component';
import {ConditionComponent} from './condition/condition.component';
import {NavigationModule} from "@progress/kendo-angular-navigation";
import {AuthorizationService} from "./_services/authorization.service";
import {AppSettingsService} from "./_services/appSettings.service";
import {HashLocationStrategy, LocationStrategy} from "@angular/common";
import {ModuleNameComponent} from './module-name/module-name.component';
import {DialogModule, DialogsModule} from "@progress/kendo-angular-dialog";
import {BrowserAnimationsModule} from "@angular/platform-browser/animations";
import {CUSTOM_ELEMENTS_SCHEMA, NgModule, NO_ERRORS_SCHEMA} from '@angular/core';
import {ScenarioModalComponent} from './scenario-modal/scenario-modal.component';
import {ConditionModalComponent} from './condition-modal/condition-modal.component';
import {DropDownListModule, DropDownsModule} from "@progress/kendo-angular-dropdowns";
import {HttpClient, HttpClientJsonpModule, HttpClientModule} from "@angular/common/http";
import {ConditionDiagramComponent} from './condition-diagram/condition-diagram.component';
import {ConditionInspectorComponent} from "./condition-inspector/condition-inspector.component";
import {JwtModule} from "@auth0/angular-jwt";
import {UserComponent} from './user/user.component';
import {AreaComponent} from './area/area.component';
import {HeaderComponent} from './header/header.component';
import {ApiKeyComponent} from './api-key/api-key.component';
import {ForbiddenComponent} from './forbidden/forbidden.component';
import {UserModalComponent} from './user-modal/user-modal.component';
import {UnauthorizeComponent} from './unauthorize/unauthorize.component';
import {PasswordModalComponent} from './password-modal/password-modal.component';
import {SearchPostmanComponent} from './search-postman/search-postman.component';
import {GenerateSimulationComponent} from './generate-simulation/generate-simulation.component';
import { ToolComponent } from './tool/tool.component';
import {LayoutModule} from "@progress/kendo-angular-layout";
import { HarimResultComponent } from './harim-result/harim-result.component';
import { HarimComponent } from './harim/harim.component';

import { CommonModule } from '@angular/common';
import {NgxJsonViewerModule} from "ngx-json-viewer";
import { TemplateComponent } from './template/template.component';
import { TemplateModalComponent } from './template-modal/template-modal.component';
import { DeleteDialogComponent } from './delete-dialog/delete-dialog.component';
import { SearchApiComponent } from './search-api/search-api.component';
import {SahandComponent} from "./sahand/sahand.component";
import {SahandResultComponent} from "./sahand-result/sahand-result.component";
export function tokenGetter() {
  return localStorage.getItem("jwt");
}

@NgModule({
  declarations: [
    AppComponent,
    ModuleComponent,
    LoginComponent,
    NotFoundComponent,
    ApiComponent,
    ScenarioComponent,
    ConditionComponent,
    ConditionDiagramComponent,
    ConditionInspectorComponent,
    ConditionModalComponent,
    ApiModalComponent,
    FileUploadComponent,
    ScenarioModalComponent,
    ModuleNameComponent,
    FooterComponent,
    UserComponent,
    UserModalComponent,
    PasswordModalComponent,
    HeaderComponent,
    ForbiddenComponent,
    UnauthorizeComponent,
    AreaComponent,
    SearchPostmanComponent,
    ApiKeyComponent,
    GenerateSimulationComponent,
    ToolComponent,
    HarimResultComponent,
    HarimComponent,
    TemplateComponent,
    TemplateModalComponent,
    DeleteDialogComponent,
    SearchApiComponent,
    SahandComponent,
    SahandResultComponent,
  ],
  imports: [
    BrowserModule,
    NgbModule,
    CommonModule,
    ReactiveFormsModule,
    HttpClientModule,
    GridModule,
    ButtonModule,
    DialogsModule,
    LabelModule,
    InputsModule,
    RouterModule.forRoot([]),
    HttpClientJsonpModule,
    AppRoutingModule,
    AppRoutingModule,
    PopupModule,
    LayoutModule,
    DropDownListModule,
    BrowserAnimationsModule,
    FormsModule,
    DropDownsModule,
    DialogModule,
    NavigationModule,
    NgxJsonViewerModule,
    NgHttpLoaderModule.forRoot(),
    JwtModule.forRoot({
      config: {
        tokenGetter: tokenGetter,
        allowedDomains: ["localhost:5001"],
        disallowedRoutes: []
      }
    })
  ],
  providers: [
    CookieService,
    AppSettingsService,
    AuthorizationService,
    {deps: [HttpClient], provide: GlobalService},
    {provide: LocationStrategy, useClass: HashLocationStrategy},
  ],
  schemas: [
    CUSTOM_ELEMENTS_SCHEMA,
    NO_ERRORS_SCHEMA
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
}

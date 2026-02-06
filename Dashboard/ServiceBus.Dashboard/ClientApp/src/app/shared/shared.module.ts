import { NgModule } from "@angular/core";
import { RouterModule } from "@angular/router";
import { FormsModule } from "@angular/forms";
import { BrowserModule } from "@angular/platform-browser";
import { CommonModule } from "@angular/common";
import { ServerMessageViewerComponent } from "../shared/controls/serverMessageViewer/serverMessageViewer.component";
import { ComponentModule } from "../ESB/Components/component.module";
import { LoginService } from "../ESB/login/login.service";
import { ApiViewerComponent } from "./controls/apiViewer/apiViewer.component";
import { ModuleViewerComponent } from "./controls/moduleViewer/moduleViewer.component";
import { MediatorViewerComponent } from "./controls/mediatorViewer/mediatorViewer.component";
import { JalaliPipe } from "./pipes/jalaliDate.pipe";
import { ApiModuleDetailComponent } from "../ESB/Components/modules/modulesApi/moduleApiDetails/moduleApiDetails.component";
import { ApiModuleParamsComponent } from "../ESB/Components/modules/modulesApi/moduleApiParams/moduleApiParams.component";
import { ModuleApiParamsMappingComponent } from "../ESB/Components/modules/modulesApi/moduleApiParamsMapping/moduleApiParamsMapping.component";
import { ModuleApiDataMappingComponent } from "../ESB/Components/modules/modulesApi/moduleApiDataMapping/moduleApiDataMapping.component";
import { ModuleApiDecisionComponent } from "../ESB/Components/modules/modulesApi/moduleApiDecision/moduleApiDecision.component";
import { ModuleApiStepDetailComponent } from "../ESB/Components/modules/modulesApi/moduleApiStepDetail/moduleApiStepDetail.component";


@NgModule({
  declarations: [
    ServerMessageViewerComponent,
    ModuleViewerComponent,
    ApiViewerComponent,
    MediatorViewerComponent,
    ApiModuleDetailComponent,
    ApiModuleParamsComponent,
    ModuleApiParamsMappingComponent,
    ModuleApiDataMappingComponent,
    ModuleApiStepDetailComponent,
    ModuleApiDecisionComponent,
    JalaliPipe
  ],
  imports: [
    CommonModule,
    FormsModule
  ],
  exports: [
    ServerMessageViewerComponent,
    ModuleViewerComponent,
    ApiViewerComponent,
    ApiModuleDetailComponent,
    ApiModuleParamsComponent,
    ModuleApiParamsMappingComponent,
    ModuleApiDataMappingComponent,
    ModuleApiStepDetailComponent,
    ModuleApiDecisionComponent,
    MediatorViewerComponent,
    JalaliPipe
  ],
  providers: [

  ]
})
export class SharedModule { }

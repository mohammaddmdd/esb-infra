import {NgModule} from "@angular/core";
import {ApiComponent} from "./api/api.component";
import {UserComponent} from "./user/user.component";
import {RouterModule, Routes} from "@angular/router";
import {LoginComponent} from "./login/login.component";
import {ModuleComponent} from "./module/module.component";
import {ScenarioComponent} from "./scenario/scenario.component";
import {NotFoundComponent} from "./not-found/not-found.component";
import {ConditionComponent} from "./condition/condition.component";
import {AuthGuard} from "./guards/authGuard";
import {ForbiddenComponent} from "./forbidden/forbidden.component";
import {UnauthorizeComponent} from "./unauthorize/unauthorize.component";
import { AreaComponent } from "./area/area.component";
import { ApiKeyComponent } from "./api-key/api-key.component";
import {ToolComponent} from "./tool/tool.component";
import {TemplateComponent} from "./template/template.component";

const routes: Routes = [
  {path: '', component: LoginComponent},
  {path: 'login', component: LoginComponent},
  {path: 'areas', component: AreaComponent},
   {path: 'apiKeys', component: ApiKeyComponent},
  {path: 'area/:id', component: ApiKeyComponent},
  {path: 'users', component: UserComponent, canActivate: [AuthGuard]},
  {path: 'modules', component: ModuleComponent, canActivate: [AuthGuard] },
  {path: 'templates', component: TemplateComponent, canActivate: [AuthGuard] },
  {path: 'modules/:id', component: ApiComponent, canActivate: [AuthGuard]},
  {path: 'modules/:moduleId/apis/:id', component: ScenarioComponent, canActivate: [AuthGuard]},
  {path: 'modules/:moduleId/apis/:apiId/scenarios/:id', component: ConditionComponent, canActivate: [AuthGuard]},
  {path: 'not-found', component: NotFoundComponent},
  {path: 'forbidden', component: ForbiddenComponent},
  {path: 'unauthorize', component: UnauthorizeComponent},
  {path: 'tools', component: ToolComponent},
  {path: '**', redirectTo: 'not-found'}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {

}

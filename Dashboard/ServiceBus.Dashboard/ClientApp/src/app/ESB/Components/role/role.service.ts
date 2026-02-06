import { Injectable, ApplicationModule } from "@angular/core";
import { Http, Response } from "@angular/http";
import { Subject } from 'rxjs/Subject';
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { RoleModel } from "../../../shared/models/role/role.model";
import { ControllerModel } from "../../../shared/models/role/controller.model";
import { AddRoleModel } from "../../../shared/models/role/addRole.model";
import { UpdateRoleModel } from "../../../shared/models/role/updateRole.model";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { RoleViewModel } from "../../../shared/models/role/roleView.model";
import { ActionModel } from "../../../shared/models/role/action.model";


@Injectable()
export class RoleService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getRoleList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/roles')
      .map((response: any) => {
        const data: RoleModel[] = response;
        return data;
      });
  }

  public getSuperAdminRoleList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/roles/GetSuperAdminRoles')
      .map((response: any) => {
        const data: RoleModel[] = response;
        return data;
      });
  }

  public getControllerList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/roles/getControllers')
      .map((response: any) => {
        const data: ControllerModel[] = response;
        return data;
      });
  }

  public getControllersActionList(controllersId : string[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/roles', controllersId)
      .map((response: any) => {
        const data: ActionModel[] = response;
        return data;
      }
      );
  }

  public insertRole(roleModel: AddRoleModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/roles', roleModel)
      .map((response: any) => {
        const data: RoleModel = response;
        return data;
      }
      );
  }

  getRolesById(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/roles/' + id)
      .map(
        (response: any) => {
          let data: RoleViewModel = new RoleViewModel();
          data = response;
          return data;
        });
  }
  public updateRole(roleModel: UpdateRoleModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/roles', roleModel)
      .map((response: any) => {
        const data: RoleModel = response;
        return data;
      }
      );
  }

  public deleteRole(roleId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/roles/' + roleId)
  }
}

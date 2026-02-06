import { Injectable } from "@angular/core";
import { RoleService } from "./role.service";
import { Observable } from "rxjs/Observable";
import { RoleViewModel } from "../../../shared/models/role/roleView.model";
import { ControllerModel } from "../../../shared/models/role/controller.model";
import { AddRoleModel } from "../../../shared/models/role/addRole.model";
import { UpdateRoleModel } from "../../../shared/models/role/updateRole.model";
import { JalaliPipe } from "../../../shared/pipes/jalaliDate.pipe";
import { isListEmpty, sortByRowNumberDescending } from "../../../shared/common/utility";
import { ActionModel } from "../../../shared/models/role/action.model";

@Injectable()
export class RoleManagment {

  constructor(private roleService: RoleService, private jalaliPipe: JalaliPipe) {
  }

  public getRoleList(): Observable<RoleViewModel[]> {
    return this.roleService.getRoleList().map((data) => {
      let list: RoleViewModel[] = data;
      if (list) {
        sortByRowNumberDescending(list);
        list.forEach(item => { this.castRoleModelToRoleViewModel(item); });
      }
      return list;
    });
  }

  public getSuperAdminRoleList(): Observable<RoleViewModel[]> {
    return this.roleService.getSuperAdminRoleList().map((data) => {
      let list: RoleViewModel[] = data;
      if (list) {
        sortByRowNumberDescending(list);
        list.forEach(item => { this.castRoleModelToRoleViewModel(item); });
      }
      return list;
    });
  }

  public getControllerList(): Observable<ControllerModel[]> {
    return this.roleService.getControllerList().map((data) => {
      let list: ControllerModel[] = data;
      return list;
    });
  }

  public getControllersActionList(selectedControllers: string[]): Observable<ActionModel[]> {
    return this.roleService.getControllersActionList(selectedControllers).map((data) => {
      let list: ActionModel[] = data;
      return list;
    });
  }

  public getRole(id: number): Observable<RoleViewModel> {
    return this.roleService.getRolesById(id).map((data) => {
      let item: RoleViewModel = this.castRoleModelToRoleViewModel(data);
      return item;
    });
  }

  public insertRole(roleView: RoleViewModel): Observable<RoleViewModel> {
    let addRoleModel: AddRoleModel = roleView;
    return this.roleService.insertRole(addRoleModel).map((data) => {
      let item: RoleViewModel = this.castRoleModelToRoleViewModel(data);
      return item;
    });
  }

  public updateRole(roleView: RoleViewModel): Observable<RoleViewModel> {
    let updateRole: UpdateRoleModel = roleView;
    return this.roleService.updateRole(updateRole).map((data) => {
      let item: RoleViewModel = this.castRoleModelToRoleViewModel(data);
      return item;
    });
  }

  public deleteRole(id: number): Observable<any> {
    return this.roleService.deleteRole(id).map((data) => { return true; });
  }

  private castRoleModelToRoleViewModel(roleModel) {
    let item: RoleViewModel = roleModel;
    return item;
  }

}

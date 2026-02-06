import { BaseModel } from "../base.Model";
import { ControllerModel } from "./controller.model";
import { ActionModel } from "./action.model";

export class RoleModel extends BaseModel {
  public name: string;
  public description: string;
  public controllers: ControllerModel[];
  public actions: ActionModel[];
}

import { ControllerModel } from "./controller.model";

export class AddOrUpdateRoleModel {
  public name: string;
  public description: string;
  public controllers: ControllerModel[];
}

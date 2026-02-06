import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ScopeModel } from "./scope.model";

export class ScopeViewModel extends ScopeModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

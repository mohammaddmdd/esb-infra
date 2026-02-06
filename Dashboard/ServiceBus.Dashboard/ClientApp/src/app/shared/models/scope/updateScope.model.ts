import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ScopeModel } from "./scope.model";

export class UpdateScopeModel extends ScopeModel {
  public entityStatus: EntityStatusEnum;
}

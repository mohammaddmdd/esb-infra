import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ScopeModuleApisModel } from "./scopeModuleApis.model";

export class ScopeModuleApisViewModel extends ScopeModuleApisModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

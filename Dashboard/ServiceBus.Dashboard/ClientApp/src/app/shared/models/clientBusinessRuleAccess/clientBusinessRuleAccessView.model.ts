import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientBusinessRuleAccessModel } from "./clientBusinessRuleAccess.model";

export class ClientBusinessRuleAccessViewModel extends ClientBusinessRuleAccessModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

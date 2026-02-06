import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientBusinessRuleAccessModel } from "./clientBusinessRuleAccess.model";

export class UpdateClientBusinessRuleAccesscModel extends ClientBusinessRuleAccessModel {
  public entityStatus: EntityStatusEnum;
}

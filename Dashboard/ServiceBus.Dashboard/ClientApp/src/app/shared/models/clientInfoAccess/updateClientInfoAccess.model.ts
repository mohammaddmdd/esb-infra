import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientInfoAccessModel } from "./clientInfoAccess.model";

export class UpdateClientInfoAccessModel extends ClientInfoAccessModel {
  public entityStatus: EntityStatusEnum;
}

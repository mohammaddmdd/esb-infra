import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientInfoAccessDetailModel } from "./clientInfoAccessDetail.model";

export class UpdateClientInfoAccessDetailModel extends ClientInfoAccessDetailModel {
  public entityStatus: EntityStatusEnum;
}

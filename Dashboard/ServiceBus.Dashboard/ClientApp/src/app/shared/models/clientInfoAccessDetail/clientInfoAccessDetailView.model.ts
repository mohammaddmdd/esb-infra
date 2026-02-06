import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientInfoAccessDetailModel } from "./clientInfoAccessDetail.model";

export class ClientInfoAccessDetailViewModel extends ClientInfoAccessDetailModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

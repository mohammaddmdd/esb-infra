import { ClientInfoAccessDetailModel } from "./clientInfoAccessDetail.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class ClientInfoAccessDetailWithState extends ClientInfoAccessDetailModel {
  public isEditMode: boolean;
  public zoneTypeText: string;

  public EntityStatus: EntityStatusEnum;
  constructor() {
    super();
    this.EntityStatus = EntityStatusEnum.Unchange;
  }
}


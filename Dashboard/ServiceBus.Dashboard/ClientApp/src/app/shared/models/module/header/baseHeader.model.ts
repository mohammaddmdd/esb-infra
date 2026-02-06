import { BaseModel } from "../../base.Model";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class BaseHeaderModel extends BaseModel {
  public outgoingName: string;

  public entityStatus: EntityStatusEnum;
  public isEditMode: boolean;
  public isActive: boolean;

  constructor() {
    super();
    this.entityStatus = EntityStatusEnum.Unchange;
    this.isEditMode = false;
    this.isActive = true;
  }
}

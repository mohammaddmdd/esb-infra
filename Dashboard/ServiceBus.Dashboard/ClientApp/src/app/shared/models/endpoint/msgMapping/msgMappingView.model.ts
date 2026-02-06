import { EntityStatusEnum } from "../../enum/entityStatus.enum";
import { MsgMappingModel } from "./msgMapping.model";

export class MsgMappingViewModel extends MsgMappingModel {
  public entityStatus: EntityStatusEnum;
  public isEditMode: boolean;

  constructor() {
    super();
    this.entityStatus = EntityStatusEnum.Unchange;
    this.isEditMode = false;
  }
}

import { EntityStatusEnum } from "../../enum/entityStatus.enum";
import { ApiModel } from "./apiGetOutput";

export class ApiWithState extends ApiModel {
  public isEditMode: boolean;
  public zoneTypeText: string;
  public runningStrategyText: string;
  public reverseGroupConfigText: string;
  public moduleNameAndApiNameAndOperationId: string
  public sendAckBeforeProcessText: string;

  public EntityStatus: EntityStatusEnum;
  constructor() {
    super();
    this.EntityStatus = EntityStatusEnum.Unchange;
  }
}


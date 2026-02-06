import { EntityStatusEnum } from "../../enum/entityStatus.enum";
import { EndpointModel } from "./endpoint.model";

export class EndpointViewModel extends EndpointModel {
  public entityStatus: EntityStatusEnum;
  public isEditMode: boolean;
  public sSLPolicyName: string;

  constructor() {
    super();
    this.entityStatus = EntityStatusEnum.Unchange;
    this.isEditMode = false;
  }
}

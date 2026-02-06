import { SubscriptionModuleEndpointModel } from "./subscriptionModuleEndpoint.model";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class SubscriptionModuleEndpointViewModel extends SubscriptionModuleEndpointModel {
  public isEditMode: boolean;
  public uniqueRowId: string;
  public isChanged: boolean;
  public wasNullOnInit: boolean;
  public entityStatus: EntityStatusEnum;
}

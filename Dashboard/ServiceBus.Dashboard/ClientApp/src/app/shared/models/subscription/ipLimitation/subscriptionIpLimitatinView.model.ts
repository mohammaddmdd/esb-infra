import { SubscriptionIpLimitatinModel } from "./subscriptionIpLimitatin.model";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class SubscriptionIpLimitatinViewModel extends SubscriptionIpLimitatinModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

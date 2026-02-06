import { SubscriptionModel } from "./subscription.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class UpdateSubscriptionModel extends SubscriptionModel {
  public entityStatus: EntityStatusEnum;
}

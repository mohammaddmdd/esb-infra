import { SubscriptionModel } from "./subscription.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class SubscriptionViewModel extends SubscriptionModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

import { SubscriptionApiRuleModel } from "./subscriptionApiRule.model";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class UpdateSubscriptionApiRuleModel extends SubscriptionApiRuleModel {
  public entityStatus: EntityStatusEnum;
}

import { SubscriptionApiRuleModel } from "./subscriptionApiRule.model";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class SubscriptionApiRuleViewModel extends SubscriptionApiRuleModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
  public isUnlimited: boolean;
  public callsCountText: string;

  constructor(private isUnLimitedPara: boolean) {
    super();
    this.isUnlimited = isUnLimitedPara;
  }
}

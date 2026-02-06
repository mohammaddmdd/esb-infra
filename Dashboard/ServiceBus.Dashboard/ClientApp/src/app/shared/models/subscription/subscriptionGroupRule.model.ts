import { BaseModel } from "../base.Model";
import { UpdateSubscriptionApiRuleModel } from "./apiRule/updateSubscriptionApiRule.model";

export class SubscriptionGroupRuleModel extends BaseModel {
  public updateSubscriptionApiRule: UpdateSubscriptionApiRuleModel[];
  public isOverride: boolean;
  constructor() {
    super();
    this.isOverride = false;
  }


}

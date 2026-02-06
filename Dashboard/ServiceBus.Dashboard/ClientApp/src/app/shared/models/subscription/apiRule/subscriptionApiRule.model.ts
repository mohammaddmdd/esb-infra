import { BaseModel } from "../../base.Model";

export class SubscriptionApiRuleModel extends BaseModel {
  public callsCount ?: number;
  public periodType: number;
  public periodTypeText: string;
  public serviceName: string;
  public callsCountText: string;
}

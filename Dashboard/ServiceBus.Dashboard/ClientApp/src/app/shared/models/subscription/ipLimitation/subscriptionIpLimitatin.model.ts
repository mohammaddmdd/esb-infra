import { BaseModel } from "../../base.Model";

export class SubscriptionIpLimitatinModel extends BaseModel {
  public subscriptionIpLimitationId: number;
  public fromIpAddress: string;
  public toIpAddress: string;
}

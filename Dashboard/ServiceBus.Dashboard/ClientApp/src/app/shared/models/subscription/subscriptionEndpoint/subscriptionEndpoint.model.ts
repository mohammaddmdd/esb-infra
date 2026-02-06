import { BaseModel } from "../../base.Model";

export class SubscriptionEndpointModel extends BaseModel {
  public subscriptionEndpointId: number;
  public order: number;
  public weight: number;
  public isActive: boolean;
}

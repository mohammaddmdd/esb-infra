import { SubscriptionApiModel } from "./subscriptionApi.model";
import { ApiModel } from "../../module/api/apiGetOutput";
import { BaseModel } from "../../base.Model";

export class SubscriptionAndModuleApiModel extends BaseModel {
  public subscriptionApi: SubscriptionApiModel;
  public moduleApi: ApiModel;
}

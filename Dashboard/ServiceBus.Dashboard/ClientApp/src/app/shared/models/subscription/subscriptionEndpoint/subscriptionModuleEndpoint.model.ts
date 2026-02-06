import { SubscriptionEndpointModel } from "./subscriptionEndpoint.model";
import { ModuleEndpointModel } from "./moduleEndpoint.model";
import { BaseModel } from "../../base.Model";

export class SubscriptionModuleEndpointModel  extends BaseModel{
  public subscriptionEndpoint: SubscriptionEndpointModel;
  public moduleEndpoint: ModuleEndpointModel;
}

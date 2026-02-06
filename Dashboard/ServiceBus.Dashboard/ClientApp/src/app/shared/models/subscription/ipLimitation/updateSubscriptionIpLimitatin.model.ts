import { AddSubscriptionIpLimitationModel } from "./addSubscriptionIpLimitation.model";
import { ModifySubscriptionIpLimitationModel } from "./modifySubscriptionIpLimitation.model";

export class UpdateSubscriptionIpLimitatinModel {
  public addedIpLimitations: AddSubscriptionIpLimitationModel[] = [];
  public modifiedIpLimitations: ModifySubscriptionIpLimitationModel[] = [];
  public deletedIpLimitationIds: number[] = [];
}

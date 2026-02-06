import { BaseModel } from "../../base.Model";

export class SubscriptionApiModel extends BaseModel {
  public subscriptionApiId: number;
  public port?: number;
  public isResponseSignMandatory: boolean
  public isRequestEncryptionMandatory: boolean;
  public isResponseEncryptionMandatory: boolean;
  public isActive: boolean;
}

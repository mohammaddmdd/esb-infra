export class UpdateSubscriptionApiModel {
  public subscriptionApiId: number;
  public port: number;
  public isResponseSignMandatory: boolean;
  public isRequestEncryptionMandatory: boolean;
  public isResponseEncryptionMandatory: boolean;
  public isActive: boolean;
}

import { SubscriptionAndModuleApiModel } from "./subscriptionAndModuleApi.model";

export class SubscriptionAndModuleApiViewModel extends SubscriptionAndModuleApiModel {
  public isEditMode: boolean;
  public isChanged: boolean;
  public wasNullOnInit: boolean;
}

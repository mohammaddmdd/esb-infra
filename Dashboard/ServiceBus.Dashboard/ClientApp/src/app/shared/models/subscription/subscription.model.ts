import { BaseModel } from "../base.Model";

export class SubscriptionModel extends BaseModel{
  public subscriptionId: number;
  public customerName: string;
  public customerId: number;
  public clientName: string;
  public clientId: number;
  public moduleName: string;
  public moduleId: number;
  public isActive: boolean;
}

import { BaseModel } from "../base.Model";

export class BusinessRuleApiAndSubscriptionModel extends BaseModel {
  public guid: string;
  public title: string;
  public brtTitle: string;
  public brtRuleTypeText: string;
  public apiId?: number;
  public subApiId?: number;
  public brtId: string;
  public brId: string;
  public isOriginal: boolean;
  public generalError: string;
  public errorStatusCode: string;
  public errorContentType: string;
  public moduleId?: number;
  public subscriptionId?: number;
  public apiName: string;
  public apiUrl: string;
  public productionId: string;
  public customerName: string;
  public clientName: string;
  public isActive: boolean;
}

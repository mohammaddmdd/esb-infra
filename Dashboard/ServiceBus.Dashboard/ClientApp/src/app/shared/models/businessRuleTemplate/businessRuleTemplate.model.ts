import { BaseModel } from "../base.Model";

export class BusinessRuleTemplateModel extends BaseModel {
  public guid: string;
  public title: string;
  public ruleType: number;
  public isActive: boolean;
  public webServiceAccess: boolean;
}

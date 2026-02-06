import { BaseModel } from "../../base.Model";

export class BusinessRuleBaseModel extends BaseModel {  
  public title: string;
  public brtId:string;
  public isActive:boolean;
  public generalError: string;
  public errorStatusCode: number;
  public specialError: string;
  public webServiceAccess: boolean;
}

import { BaseModel } from "../../base.Model";

export class BusinessRuleMapModel extends BaseModel {  
    public title: string;
    public apiId: number;
    public subApiId: number;
    public brId:string;
    public brtId:string;
    public isActive:boolean;
    public generalError:string
    public errorStatusCode:number
    public specialError:string
    public isOriginal: boolean;
    public webServiceAccess: boolean;
  }

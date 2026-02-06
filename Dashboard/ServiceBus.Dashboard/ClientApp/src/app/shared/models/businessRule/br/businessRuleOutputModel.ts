import { BaseModel } from "../../base.Model";

export class BusinessRuleOutputModel extends BaseModel {  
    public brId: string;
    public items: string;    
    public isBlackList:boolean;    
    public moduleApiId:number;
    public subscriptionApiId:number;

}
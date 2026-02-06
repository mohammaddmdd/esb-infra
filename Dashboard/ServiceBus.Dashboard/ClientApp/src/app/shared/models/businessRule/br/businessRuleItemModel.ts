import { BaseModel } from "../../base.Model";

export class businessRuleItemModel extends BaseModel {  
   
    public businessRuleId:string;    
    public inputPlace :number;
    public inputSelectorString :string;
    public specificError :string;
    public errorStatusCode :number;
    public errorContentType :number;    
    public deletePath: string;
    public isActive: boolean;
    public isMandetory: boolean;
}

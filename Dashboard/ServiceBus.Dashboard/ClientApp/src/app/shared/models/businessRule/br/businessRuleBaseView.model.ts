import { BusinessRuleBaseModel } from "./businessRuleBaseModel";


export class BusinessRuleBaseViewModel extends BusinessRuleBaseModel {
    public brmId:string;
    public brtTitle:string;
    public brtRuleTypeText:string;
    public brtRuleType:number;
    public isEditMode: boolean;
  
}

import { BaseModel } from "../../base.Model";
import { BusinessRuleTemplatePropTypeOperatorModel } from "./businessRuleTemplatePropTypeOperatorModel";

export class BusinessRuleTemplatePropTypeInternalModel extends BaseModel { 
    public typeTitle: string;
    public typeName: string;
    public operators: Array<BusinessRuleTemplatePropTypeOperatorModel>;    
 }
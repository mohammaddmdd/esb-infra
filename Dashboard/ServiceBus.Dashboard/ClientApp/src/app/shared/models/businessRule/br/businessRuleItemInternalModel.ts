import { businessRuleItemModel } from "./businessRuleItemModel";
import { BusinessRuleItemTemplatePropTypeOperatorModel } from "./businessRuleItemTemplatePropTypeOperatorModel";

export class BusinessRuleItemInternalModel extends businessRuleItemModel {  
    public brtPropOperatorId :string;
    public expectedValue :string ;    
    public expectedValueDoubleFirst :string ;
    public expectedValueDoubleSecond :string ;
    public expectedValueList :string ;
    public operator:BusinessRuleItemTemplatePropTypeOperatorModel;
}
import { BusinessRuleModel } from "./businessRuleModel";
import { BusinessRuleItemInternalModel } from "./businessRuleItemInternalModel";
import { BusinessRuleTemplatePropTypeInternalModel } from "./businessRuleTemplatePropTypeInternalModel";

export class BusinessRuleInternalModel extends BusinessRuleModel { 
    public propTypes:Array<BusinessRuleTemplatePropTypeInternalModel>;
    public items:Array<BusinessRuleItemInternalModel>;
 }

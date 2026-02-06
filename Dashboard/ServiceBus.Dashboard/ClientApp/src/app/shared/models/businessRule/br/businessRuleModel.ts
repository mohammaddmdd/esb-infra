import { BaseModel } from "../../base.Model";
import { BusinessRuleTemplatePropModel } from "./businessRuleTemplatePropModel";
import { BusinessRuleInputOutputAssembly } from "./businessRuleInputOutputAssembly";

export class BusinessRuleModel extends BaseModel {  
    public title: string;
    public ruleType: string;
    public templateTitle: string;
    public isActive:boolean;   
    public inputs:Array<BusinessRuleInputOutputAssembly>;
    public clientEntity:Array<BusinessRuleInputOutputAssembly>;
    public outPuts: Array<BusinessRuleInputOutputAssembly>;
}

import { BaseModel } from "../base.Model";

export class ScopeModuleApisModel extends BaseModel{
  public scopeModuleApisId: number;
  public moduleId: number;
  public moduleName: string;
  public apiId: number;
  public apiName: string;
  public moduleApiId: string;
  public scopeId: string;
  public operationId: string;

}

import { BaseModel } from "../../../base.Model";

export class ApiInputOutputTypeModel extends BaseModel {

  public guid: string;
  public cs: string;
  public description: string;
  public bankId: string;
  public bankName: string;
  public isOutput:boolean;
  public isActive:boolean;
}

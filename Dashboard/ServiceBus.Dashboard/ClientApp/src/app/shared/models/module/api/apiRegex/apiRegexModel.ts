import { BaseModel } from "../../../base.Model";

export class ApiRegexModel extends BaseModel {

  public guid: string;
  public regexRollId: string;
  public apiId: number;
  public replacePattern: string;
  public moduleApiLogPort: number;
  public regexInput: string;
  public regexRollName: string;
  public regexRollPattern: string;
  public regexRollDescription: string;
  public isActive: boolean;
}

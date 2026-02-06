import { BaseModel } from "../../base.Model";

export class RegexModel extends BaseModel {

  public guid: string;
  public regexRollId: string;
  public mediatorId: string;
  public replacePattern: string;
  public logPort: number;
  public regexInput: string;
  public regexRollName: string;
  public regexRollPattern: string;
  public regexRollDescription: string;
  public isActive: boolean;
}

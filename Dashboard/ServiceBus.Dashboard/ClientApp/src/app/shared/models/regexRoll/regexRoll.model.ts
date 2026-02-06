import { BaseModel } from "../base.Model";

export class RegexRollModel extends BaseModel {
  public guid: string;
  public name: string;
  public pattern: string;
  public description: string;
}

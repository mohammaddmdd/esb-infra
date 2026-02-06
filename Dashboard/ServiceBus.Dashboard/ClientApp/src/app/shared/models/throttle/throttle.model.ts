import { Data } from "@angular/router";
import { BaseModel } from "../base.Model";

export class ThrottleModel extends BaseModel {
  public guid: string;
  public dateTime: Data;
  public persianDateTime: string;
}

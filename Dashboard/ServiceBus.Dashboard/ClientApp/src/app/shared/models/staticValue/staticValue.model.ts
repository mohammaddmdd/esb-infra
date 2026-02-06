import { BaseModel } from "../base.Model";

export class StaticValueModel extends BaseModel {
  public guid: string;
  public name: string;
  public value: string;
  public description: string;
  public clientId: number;
  public moduleId: number;
  public moduleApiId: number;
  public subscriptionId: number;

}

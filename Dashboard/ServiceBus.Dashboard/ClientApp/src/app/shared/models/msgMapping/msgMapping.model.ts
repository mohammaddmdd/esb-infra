import { BaseModel } from "../base.Model";

export class MsgMappingModel extends BaseModel {
  public ipgRsCode: number;
  public sourceName: string;
  public sourceRsCode: string;
  public title: string;
  public faMessage: string;
  public enMessage: string;
}

import { BaseModel } from "../../base.Model";

export class MsgMappingModel extends BaseModel {
  public sourceName: string;
  public ipgRsCode: string;
  public sourceRsCode: string;
  public title: string;
  public faMessage: string;
  public enMessage: string;
}

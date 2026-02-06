import { BaseModel } from "../base.Model";

export class ResultMessageModel extends BaseModel {

  public rsCode: number;
  public title: string;
  public faMessage: string;
  public enMessage: string;

}

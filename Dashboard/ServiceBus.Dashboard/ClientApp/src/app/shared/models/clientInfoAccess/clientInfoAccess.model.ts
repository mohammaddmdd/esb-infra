import { BaseModel } from "../base.Model";

export class ClientInfoAccessModel extends BaseModel{
  public clientInfoAccessId: number;
  public userName: string;
  public ip: string;
  public ipTill: string;
  public gateType: string;
  public access: string;
}

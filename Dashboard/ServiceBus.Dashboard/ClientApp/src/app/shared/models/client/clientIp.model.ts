import { BaseModel } from "../base.Model";

export class ClientIpModel extends BaseModel {
  public clientId: number;
  public ipAddress: string;
}

export class ClientIpAddModel extends BaseModel {
  public clientId: number;
  public ipAddresses: string[]=[];
  public ipRangeStart: string;
  public ipRangeEnd: string;
}

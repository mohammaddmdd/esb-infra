import { BaseModel } from "../base.Model";

export class ContradictionModel extends BaseModel {
  public clientId: number;
  public insertDate: Date;
  public requestId: string;
  public state: number;
  public updateDate: Date;
  public transactionId: string;
}

export class ContradictionInputModel extends BaseModel {
  public fromDate: Date;
  public toDate: Date;
}

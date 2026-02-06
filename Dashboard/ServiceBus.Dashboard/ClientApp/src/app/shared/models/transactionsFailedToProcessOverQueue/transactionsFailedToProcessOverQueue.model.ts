import { Data } from "@angular/router";
import { BaseModel } from "../base.Model";

export class TransactionsFailedToProcessOverQueueModel extends BaseModel {
  public id: number;
  public batchTransaction: string;
  public transactionId: string;
  public requestId: string;
  public executerZone: string;
  public transactionKinds: string;
  public correlationId: string;
  public insertDate: Data;
  public persianInsertDate: string;
  public fromDate: string;
  public toDate: string;
}

export class KeysModel extends BaseModel {
  public keys: number[];
}

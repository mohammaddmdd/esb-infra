import { Data } from "@angular/router";
import { BaseModel } from "../base.Model";

export class CircuitbreakeStateChangeHistoryModel extends BaseModel {
  public lastChangeState: Data;
  public persianLastChangeState: string;
  public id: number;
  public circuitState: string;
  public circuitBreaker: string;
  public circuiteId: string;
  public reporterNodeId: string;
  public failureCode: string;
  public failureContent: string;
  public circuitBreakerStateChangerText: string;
  public circuitBreakerStateChanger: number;
  public fromDate: string;
  public toDate: string;
}

import { Data } from "@angular/router";
import { BaseModel } from "../base.Model";

export class CurrentCircuitBreakerStateModel extends BaseModel {
  public creationDateTime: Data;
  public persianCreationDateTime: string;
  public lastUpdateDateTime: Data;
  public persianLastUpdateDateTime: string;
  public id: number;
  public circuitId: string;
  public brokenMediator: string;
  public reporterNodeId: string;
  public circuitState: string;
  public failureCode: string;
  public failureContent: string;
  public circuitBreakerStateChangerText: string;
  public circuitBreakerStateChanger: number;
}

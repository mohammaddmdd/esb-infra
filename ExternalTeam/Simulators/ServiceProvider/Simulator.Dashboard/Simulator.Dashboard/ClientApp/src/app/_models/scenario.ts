import {HttpStatusCode} from "./enums/httpStatusCode";
import {ContentType} from "./enums/contentType";
import {ModuleState} from "./enums/moduleState";

export class ScenarioResult {
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  failureType?: number
  public resultData: Scenario[] = []
}

export class Scenario {
  id: number = 0;
  public apiId?: number;
  public name?: string;
  public userRoleId: string = "";
  public moduleApiName?: string;
  public state: ModuleState = ModuleState.Active;
  public description?: string;
  public responseBody?: string;
  public responseHeader?: string;
  public contentType?: ContentType;
  public httpStatusCode?: HttpStatusCode = HttpStatusCode.OK;
}

import {ModuleState} from "./enums/moduleState";
import {ExecuteMode} from "./enums/executeMode";
import {ContentType} from "./enums/contentType";
import {HttpStatusCode} from "./enums/httpStatusCode";
import {HttpMethod} from "./enums/httpMethod";
import {FormControl} from "@angular/forms";

export class ApiResult {
  failureType?: number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData: Api[] = []
}

export class ApiItemResult {
  failureType?: number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData: ApiItem[] = []
}
export class Api {
  public id: number = 0;
  public name?: string;
  public description?: string;
  public state?: ModuleState = ModuleState.Active;
  public moduleId?: number;
  public path?: string;
  public contentType?: string = ContentType["application/json"];
  public httpMethod?: string = HttpMethod.POST;
  public soapAction?: string;
  public executeMode?: number | string = ExecuteMode.Normal;
  public successHttpStatusCode?: number | string = HttpStatusCode.OK;
  public failedHttpStatusCode?: number | string = HttpStatusCode.BadRequest;
  public successBody?: string;
  public failedBody?: string;
  public successHeaders?: string;
  public failedHeaders?: string;
  public timeOut?: number;
  public uniqueIdentifier?: string;
  public templateId?: any;
  public template?: any;
  public generalKey?: string;
  public privateKey?: string;
  public privateKeyPem?: string;
  public publicKey?: string;
  public publicKeyPem?: string;

}
export class ApiItem {
  public id: number = 0;
  public name?: string;
  public moduleId?: number;
  public fullName?: string;
}
export class ApiName {
  public name?: string;
}

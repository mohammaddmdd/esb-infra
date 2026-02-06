import {SahandSignEncResult} from "./sahand-sign-enc-result";

export class SahandResult {
  failureType?:number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData?: SahandResponse
}
export class SahandResponse {
  result?: SahandSignEncResult
  postman?: any
}

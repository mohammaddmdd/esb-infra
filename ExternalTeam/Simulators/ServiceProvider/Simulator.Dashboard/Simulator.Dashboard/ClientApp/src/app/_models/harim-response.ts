import {HarimSignEncResult} from "./harim-sign-enc-result";

export class HarimResult {
  failureType?:number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData?: HarimResponse
}
export class HarimResponse {
  result?: HarimSignEncResult
  postman?: any
}

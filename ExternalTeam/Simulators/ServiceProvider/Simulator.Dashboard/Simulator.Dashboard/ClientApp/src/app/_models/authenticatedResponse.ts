
export class AuthenticatedResponse {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  failureType?:number
  public   resultData:AuthResultData
}

export class AuthResultData {

  public token?: string;
  public role: string;
}

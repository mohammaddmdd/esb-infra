import {AuthenticatedResponse} from "./authenticatedResponse";

export class Login {
  public username?: string;
  public password?: string;
}
export class LoginResult {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: AuthenticatedResponse
}

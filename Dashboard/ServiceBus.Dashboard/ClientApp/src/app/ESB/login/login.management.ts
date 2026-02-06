import { Injectable } from "@angular/core";
import { LoginService } from "./login.service";
import { LoginModel } from "../../shared/models/login/login.model";
import { Observable } from "rxjs/Observable";
import { AccountService } from "../Components/account/account.service";
import { AccountModel } from "../../shared/models/account/account.model";
import { SimpleAccountModel } from "../../shared/models/account/simpleAccount.model";
import { UserNameModel } from "../../shared/models/account/userName.model";

@Injectable()
export class LoginManagement {
  constructor(private loginService: LoginService, private accountService: AccountService) { }

  public login(loginModel: LoginModel): Observable<any> {
    return this.loginService.authenticate(loginModel)
      .map((response) => { return response; });
  }

  public loginWithResetCode(loginModel: LoginModel): Observable<any> {
    return this.loginService.loginWithResetCode(loginModel)
      .map((response) => { return response; });
  }


  public sendResetCodeSms(uerNameModel: UserNameModel): Observable<any> {
    return this.loginService.sendResetCodeSms(uerNameModel)
      .map((response) => { return response; });
  }

  public sendResetCodeMail(uerNameModel: UserNameModel): Observable<any> {
    return this.loginService.sendResetCodeMail(uerNameModel)
      .map((response) => { return response; });
  }

  public getAccounts(): Observable<AccountModel[]> {
    return this.accountService.getAccounts();
  }

  public getSimpleAccount(uerNameModel: UserNameModel): Observable<SimpleAccountModel> {
    return this.accountService.getSimpleAccount(uerNameModel);
  }


}

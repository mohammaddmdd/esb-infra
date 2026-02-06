import { BaseService } from "../../shared/services/base.service";
import { Http, Response } from "@angular/http";
import { Observable } from "rxjs/Observable";
import { LoginModel } from "../../shared/models/login/login.model";
import { Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { UserNameModel } from "../../shared/models/account/userName.model";

@Injectable()
export class LoginService extends BaseService {
  constructor(private httpClient: HttpClient) {
    super();
  }

  authenticate(loginModel: LoginModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Accounts/login', loginModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }


  sendResetCodeSms(userNameModel: UserNameModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Accounts/SendResetCodeSms', userNameModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }

  sendResetCodeMail(userNameModel: UserNameModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Accounts/SendResetCodeMail', userNameModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }

  loginWithResetCode(loginModel: LoginModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Accounts/LoginWithResetCode', loginModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }


}

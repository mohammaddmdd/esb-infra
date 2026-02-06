import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs/Observable";
import { AddAccountModel } from "../../../shared/models/account/addAccount.model";
import { UpdateAccountModel } from "../../../shared/models/account/updateAccount.model";
import { Role } from "../../../shared/models/account/role.model";
import { AccountModel } from "../../../shared/models/account/account.model";
import { UpdateCurrentAccountModel } from "../../../shared/models/account/updateCurrentAccount.model";
import { resetPasswordModel } from "../../../shared/models/account/resetPassword.model";
import { SimpleAccountModel } from "../../../shared/models/account/simpleAccount.model";
import { UserNameModel } from "../../../shared/models/account/userName.model";
import { PasswordModel } from "../../../shared/models/account/password.model";


@Injectable()
export class AccountService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  getAccounts(): Observable<AccountModel[]> {
    return this.httpClient.get<AccountModel[]>(super.getApplicationServiceUrl() + '/api/accounts');
  }

  getCurrentAccount(): Observable<AccountModel> {
    return this.httpClient.get<AccountModel>(super.getApplicationServiceUrl() + '/api/accounts/currentAccount');
  }

  getRoles(): Observable<Role[]> {
    return this.httpClient.get<Role[]>(super.getApplicationServiceUrl() + '/api/roles');
  }

  updateAccount(updateAccountModel: UpdateAccountModel): Observable<any>  {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/accounts/' + updateAccountModel.id, updateAccountModel);
  }

  updateCurrentAccount(updateCurrentAccountModel: UpdateCurrentAccountModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/accounts/currentAccount', updateCurrentAccountModel);
  }

  deleteAccount(accountId: number): Observable<any>   {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/accounts/' + accountId);
  }

  createAccount(addAccountModel: AddAccountModel): Observable<number> {
    return this.httpClient.post<number>(super.getApplicationServiceUrl() + '/api/accounts/createAccount', addAccountModel);
  }

  resetPass(resetPasswordModel: resetPasswordModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/accounts/resetPassword', resetPasswordModel);
  }

  getSimpleAccount(userNameModel: UserNameModel): Observable<SimpleAccountModel> {
    return this.httpClient.post<SimpleAccountModel>(super.getApplicationServiceUrl() + '/api/accounts/SimpleAccount', userNameModel);
  }


 setPassword(passwordModel: PasswordModel): Observable<any> {
   return this.httpClient.post(super.getApplicationServiceUrl() + '/api/accounts/setPassword', passwordModel);
  }
}

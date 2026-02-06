import { Injectable, ApplicationModule } from "@angular/core";
import { Http, Response } from "@angular/http";
import { Subject } from 'rxjs/Subject';
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { retry } from "rxjs/operators";
import { forEach } from "@angular/router/src/utils/collection";
import { ClientModel } from "../../../shared/models/client/client.model";
import { isNullOrUndefined } from "../../../shared/common/utility";
import { UpdateClientModel } from "../../../shared/models/client/updateClient.model";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { ClientIpModel, ClientIpAddModel } from "../../../shared/models/client/clientIp.model";
import { TextModel } from "../../../shared/models/client/text.model";
import { ClientAccountModel } from "../../../shared/models/client/clientAccount.model";
import { ClientBusinessRuleAccessModel } from "../../../shared/models/clientBusinessRuleAccess/clientBusinessRuleAccess.model";
import { SearchClientStateModel } from "../../../shared/models/client/searchClientState.model";


@Injectable()
export class ClientService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  deleteClient(clientId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/clients/' + clientId);
  }

  getClient(clientId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/clients/' + clientId);
  }

  saveClients(customerId: number, isSendSms: boolean, clients: UpdateClientModel[]): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/customers/' + customerId + '/' + isSendSms + '/clients/', clients)
      .map((response: any) => { });
  }

  getClientListInternal(apiKey: string, clientName: string, customerId?: number): Observable<any> {
    let path: string = super.getApplicationServiceUrl() + '/api/clients';

    let isSerachParameterInvolved = false;
    if (!isNullOrUndefined(customerId)) {
      path = path + '?CustomerId=' + customerId;
      isSerachParameterInvolved = true;
    }
    if (!isNullOrUndefined(clientName)) {
      if (isSerachParameterInvolved)
        path = path + '&ClientName=' + clientName;
      else {
        path = path + '?ClientName=' + clientName;
        isSerachParameterInvolved = true;
      }
    }
    if (!isNullOrUndefined(apiKey)) {
      if (isSerachParameterInvolved)
        path = path + '&ApiKey=' + apiKey;
      else {
        path = path + '?ApiKey=' + apiKey;
        isSerachParameterInvolved = true;
      }
    }

    return this.httpClient.get(path)
      .map((response: any) => {
        let data: ClientModel[] = response;
        return data;
      });
  }

  getPagedClientListInternal(model: SearchClientStateModel): Observable<any> {
    let path: string = super.getApplicationServiceUrl() + '/api/clients/GetClients';

    let isSerachParameterInvolved = false;
    if (!isNullOrUndefined(model.customerId)) {
      path = path + '?CustomerId=' + model.customerId;
      isSerachParameterInvolved = true;
    }
    if (!isNullOrUndefined(model.clientName)) {
      if (isSerachParameterInvolved)
        path = path + '&ClientName=' + model.clientName;
      else {
        path = path + '?ClientName=' + model.clientName;
        isSerachParameterInvolved = true;
      }
    }
    if (!isNullOrUndefined(model.apiKey)) {
      if (isSerachParameterInvolved)
        path = path + '&ApiKey=' + model.apiKey;
      else {
        path = path + '?ApiKey=' + model.apiKey;
        isSerachParameterInvolved = true;
      }
    }

    if (!isNullOrUndefined(model.fetchTotal)) {
      if (isSerachParameterInvolved) 
        path = path + '&FetchTotal=' + model.fetchTotal;
      else {
        path = path + '?FetchTotal=' + model.fetchTotal;
        isSerachParameterInvolved = true;
      }
    }

    if (!isNullOrUndefined(model.stateQuery)) {
      if (isSerachParameterInvolved)
        path = path + '&' + model.stateQuery;
      else {
        path = path + '?' + model.stateQuery;
        isSerachParameterInvolved = true;
      }
    }

    console.log("getPagedClientListInternal path=", path);
    return this.httpClient.get(path)
      .map((response: any) => {
        let data: ClientModel[] = response;
        return data;
      });
  }


  updateClient(clientId: number, clientModel: ClientModel): Observable<ClientModel> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/clients/' + clientId, clientModel)
      .map((response: any) => {
        const data = response;
        return data;
      });
  }

  getSSOToken(): Observable<ClientModel> {


    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/oauth/GetToken')
      .map((response: any) => {
        const data = response;
        return data.resultData;
      });
  }

  getClientIp(clientId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/clients/GetClientIp/' + clientId);
  }

  getClientAccount(clientId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/clients/GetClientAccount/' + clientId);
  }

  AddClientIp(clientIpModel: ClientIpAddModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/clients/AddClientIp', clientIpModel);
  }

  AddClientAccount(clientAccountModel: ClientAccountModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/clients/AddClientAccount', clientAccountModel);
  }

  UpdateClientIp(clientIpModel: ClientIpModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/clients/UpdateClientIp', clientIpModel);
  }

  UpdateClientAccount(clientAccountModel: ClientAccountModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/clients/UpdateClientAccount/' + clientAccountModel.id, clientAccountModel);
  }

  DeleteClientIp(clientIpModel: ClientIpModel[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/clients/DeleteClientIp', clientIpModel);
  }

  DeleteClientAccount(clientAccountId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/clients/DeleteClientAccount/' + clientAccountId);
  }

  public SetSHA1(textModel: TextModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/customers/SHA1', textModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }

  UpdateClientBusinessRuleAccess(clientBusinessRuleAccessModel: ClientBusinessRuleAccessModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/clientBusinessRuleAccesses', clientBusinessRuleAccessModel);
  }

  DeleteClientBusinessRuleAccess(clientBusinessRuleAccessId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/clientBusinessRuleAccesses/' + clientBusinessRuleAccessId);
  }

  public getClientBusinessRuleAccessList(clientId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/clientBusinessRuleAccesses/' + clientId)
      .map((response: any) => {
        const data: ClientBusinessRuleAccessModel[] = response;
        return data;
      });
  }

  public insertClientBusinessRuleAccess(clientBusinessRuleAccessModel: ClientBusinessRuleAccessModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/clientBusinessRuleAccesses', clientBusinessRuleAccessModel)
      .map((response: any) => {
        const data: ClientBusinessRuleAccessModel = response;
        return data;
      }
      );
  }


}

import { Injectable } from "@angular/core";
import { ClientService } from "./client.service";
import { Observable } from "rxjs/Observable";
import { ClientViewModel } from "../../../shared/models/client/clientView.model";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { UpdateClientModel } from "../../../shared/models/client/updateClient.model";
import { JalaliPipe } from "../../../shared/pipes/jalaliDate.pipe";
import { isListEmpty, sortByIdDescending, getUniqueId, generateRowNumber, sortByRowNumberDescending } from "../../../shared/common/utility";
import { ClientIpViewModel } from "../../../shared/models/client/clientIpView.model";
import { ClientIpModel, ClientIpAddModel } from "../../../shared/models/client/clientIp.model";
import { TextModel } from "../../../shared/models/client/text.model";
import { ClientAccountModel } from "../../../shared/models/client/clientAccount.model";
import { ClientBusinessRuleAccessModel } from "../../../shared/models/clientBusinessRuleAccess/clientBusinessRuleAccess.model";
import { ClientBusinessRuleAccessViewModel } from "../../../shared/models/clientBusinessRuleAccess/clientBusinessRuleAccessView.model";
import { SearchClientStateModel } from "../../../shared/models/client/searchClientState.model";
import { PageClientViewModel } from "../../../shared/models/client/pageClientView.model";

@Injectable()
export class ClientManagment {

  constructor(private clientService: ClientService, private jalaliPipe: JalaliPipe) {
  }

  public getClientList(): Observable<ClientViewModel[]> {
    return this.searchClientListInternal(null, null, null);
  }

  public searchClientList(apiKey: string, clientName: string, customerId?: number): Observable<ClientViewModel[]> {
    return this.searchClientListInternal(apiKey, clientName, customerId);
  }

  public searchPagedClientList(apiKey: string, clientName: string, stateQuery: string, customerId?: number, fetchTotal?: boolean): Observable<PageClientViewModel> {
    var searchClientState = new SearchClientStateModel();
    searchClientState.customerId = customerId;
    searchClientState.apiKey = apiKey;
    searchClientState.clientName = clientName;
    searchClientState.fetchTotal = fetchTotal;
    searchClientState.stateQuery = stateQuery;

    return this.searchPagedClientListInternal(searchClientState);
  }


  public getClientListByCustomerId(customerId: number): Observable<ClientViewModel[]> {
    return this.searchClientListInternal(null, null, customerId);
  }

  public getPagedClientListByCustomerId(customerId: number, stateQuery: string): Observable<PageClientViewModel> {
    var searchClientState = new SearchClientStateModel();
    searchClientState.customerId = customerId;
    searchClientState.stateQuery = stateQuery;

    return this.searchPagedClientListInternal(searchClientState);
  }


  public getClient(clientId: number): Observable<ClientViewModel> {
    return this.clientService.getClient(clientId);
  }

  public saveClientList(customerId: number, isSendSms: boolean, clients: ClientViewModel[]): Observable<any> {

    let clientList: UpdateClientModel[] = [];
    if (!isListEmpty(clients)) {
      for (let i = 0; i < clients.length; i++) {
        let client: UpdateClientModel = clients[i];
        clientList.push(client);
      }
    }
    return this.clientService.saveClients(customerId, isSendSms, clientList).map((response) => {
      return true;
    });
  }

  public saveClient(clientId: number, client: ClientViewModel): Observable<any> {

    let clientList: UpdateClientModel = client;

    return this.clientService.updateClient(clientId, client).map((response) => {
      return true;
    });
  }

  public deleteClient(clientId: number): Observable<any> {
    return this.clientService.deleteClient(clientId);
  }

  private searchClientListInternal(apiKey: string, clientName: string, customerId?: number): Observable<ClientViewModel[]> {
    return this.clientService.getClientListInternal(apiKey, clientName, customerId).map((response) => {
      let list: ClientViewModel[] = response;
      if (!isListEmpty(list)) {
        sortByIdDescending(list);

        list.forEach(item => {
          item.isEditMode = false;
          item.EntityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
          item.persianRegisteredDate = this.jalaliPipe.transform(item.persianRegisteredDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
          //item.ssoId = "ed506180-e4fb-42cc-9180-409114b60ec9";
        });
        generateRowNumber(list);
      }
      return list;
    });
  }

  private searchPagedClientListInternal(searchClientStateModel: SearchClientStateModel): Observable<PageClientViewModel> {
    return this.clientService.getPagedClientListInternal(searchClientStateModel).map((response) => {
      let pageViewModel: PageClientViewModel = response
      let list: ClientViewModel[] = pageViewModel.items;
      if (!isListEmpty(list)) {
        sortByIdDescending(list);

        list.forEach(item => {
          item.isEditMode = false;
          item.EntityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
          item.persianRegisteredDate = this.jalaliPipe.transform(item.persianRegisteredDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
          //item.ssoId = "ed506180-e4fb-42cc-9180-409114b60ec9";
        });
        generateRowNumber(list);
      }
      pageViewModel.items = list;
      return pageViewModel;
    });
  }


  public getSSOToken(): Observable<any> {

    return this.clientService.getSSOToken().map((response) => {
      return response;
    });
  }

  public getClientIpList(clientId: number): Observable<ClientIpViewModel[]> {
    return this.clientService.getClientIp(clientId).map((data) => { return data; });
  }

  public getClientAccountList(clientId: number): Observable<ClientAccountModel[]> {
    return this.clientService.getClientAccount(clientId).map((data) => { return data; });
  }

  public addClientIp(clientIpModel: ClientIpAddModel): Observable<boolean> {
    return this.clientService.AddClientIp(clientIpModel).map((data) => { return data; });
  }

  public addClientAccount(clientAccountModel: ClientAccountModel): Observable<boolean> {
    return this.clientService.AddClientAccount(clientAccountModel).map((data) => { return data; });
  }

  public UpdateClientIp(clientIpModel: ClientIpModel): Observable<boolean> {
    return this.clientService.UpdateClientIp(clientIpModel).map((data) => { return data; });
  }

  public UpdateClientAccount(clientAccountModel: ClientAccountModel): Observable<boolean> {
    return this.clientService.UpdateClientAccount(clientAccountModel).map((data) => { return data; });
  }

  public deleteClientIp(clientIpModel: ClientIpModel[]): Observable<boolean> {
    return this.clientService.DeleteClientIp(clientIpModel).map((data) => { return data; });
  }

  public deleteClientAccount(clientAccountId: number): Observable<boolean> {
    return this.clientService.DeleteClientAccount(clientAccountId).map((data) => { return data; });
  }

  public setSHA1(textModel: TextModel): Observable<string> {
    return this.clientService.SetSHA1(textModel).map((data) => {
      let item: string = data;
      return item;
    });
  }

  public updateClientBusinessRuleAccess(clientBusinessRuleAccessModel: ClientBusinessRuleAccessModel) {
    return this.clientService.UpdateClientBusinessRuleAccess(clientBusinessRuleAccessModel).map((data) => { return data; });
  }

  public deleteClientBusinessRuleAccess(clientBusinessRuleAccessId: string): Observable<any> {
    return this.clientService.DeleteClientBusinessRuleAccess(clientBusinessRuleAccessId);
  }

  public getClientBusinessRuleAccessList(clientId: number): Observable<ClientBusinessRuleAccessViewModel[]> {
    return this.clientService.getClientBusinessRuleAccessList(clientId).map((data) => {
      let list: ClientBusinessRuleAccessViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
        });
        generateRowNumber(list);
        sortByRowNumberDescending(list);
      }
      return list;
    });
  }

  public insertClientBusinessRuleAccess(clientBusinessRuleAccessViewModel: ClientBusinessRuleAccessViewModel): Observable<ClientBusinessRuleAccessViewModel> {

    let addClientBusinessRuleAccessModel: ClientBusinessRuleAccessViewModel = clientBusinessRuleAccessViewModel;
    return this.clientService.insertClientBusinessRuleAccess(addClientBusinessRuleAccessModel)
      .map((response) => {
        let eventBusTopicModel: ClientBusinessRuleAccessViewModel = response;
        if (eventBusTopicModel)
          eventBusTopicModel.isEditMode = false;
        return eventBusTopicModel;
      });
  }


}

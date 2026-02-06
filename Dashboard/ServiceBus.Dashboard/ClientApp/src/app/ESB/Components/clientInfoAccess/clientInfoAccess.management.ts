import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ClientInfoAccessViewModel } from "../../../shared/models/clientInfoAccess/clientInfoAccessView.model";
import { isListEmpty, getUniqueId, generateRowNumber, sortByRowNumberDescending } from "../../../shared/common/utility";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { ClientInfoAccessService } from "./clientInfoAccess.service";

@Injectable()
export class ClientInfoAccessManagement {

  constructor(private clientInfoAccessService: ClientInfoAccessService) { }

  public getClientInfoAccessList(): Observable<ClientInfoAccessViewModel[]> {
    return this.clientInfoAccessService.getClientInfoAccessList().map((data) => {
      let list: ClientInfoAccessViewModel[] = data;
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

  public getClientInfoAccess(clientInfoAccessId: number): Observable<ClientInfoAccessViewModel> {
    return this.clientInfoAccessService.getClientInfoAccess(clientInfoAccessId).map((data) => {
      let clientInfoAccessViewModel: ClientInfoAccessViewModel = data;
      if (clientInfoAccessViewModel)
        clientInfoAccessViewModel.isEditMode = false;
      return clientInfoAccessViewModel;
    });
  }

  public updateClientInfoAccess(clientInfoAccessnViewModel: ClientInfoAccessViewModel): Observable<any> {
    return this.clientInfoAccessService.updateClientInfoAccess(clientInfoAccessnViewModel).map((data) => { return true; });
  }

  public deleteClientInfoAccess(clientInfoAccessId: number[]): Observable<any> {
    return this.clientInfoAccessService.deleteClientInfoAccess(clientInfoAccessId).map((response) => {
      return true;
    });
  }

  public insertClientInfoAccess(clientInfoAccessViewModel: ClientInfoAccessViewModel[]): Observable<ClientInfoAccessViewModel> {

    let addClientInfoAccessModel: ClientInfoAccessViewModel[] = clientInfoAccessViewModel;
    return this.clientInfoAccessService.insertClientInfoAccess(addClientInfoAccessModel)
      .map((response) => {
        let clientInfoAccessModel: ClientInfoAccessViewModel = response;
        if (clientInfoAccessModel)
          clientInfoAccessModel.isEditMode = false;
        return clientInfoAccessModel;
      });
  }

}

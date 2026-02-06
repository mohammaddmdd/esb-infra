import { Injectable } from "@angular/core";
import { ClientInfoServiceMappingService } from "./clientInfoServiceMapping.service";
import { Observable } from "rxjs";
import { ClientInfoServiceMappingViewModel } from "../../../shared/models/clientInfoServiceMapping/clientInfoServiceMappingView.model";
import { isListEmpty, getUniqueId, generateRowNumber, sortByRowNumberDescending } from "../../../shared/common/utility";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";

@Injectable()
export class ClientInfoServiceMappingManagement {

  constructor(private clientInfoServiceMappingService: ClientInfoServiceMappingService) { }

  public getClientInfoServiceMappingList(): Observable<ClientInfoServiceMappingViewModel[]> {
    return this.clientInfoServiceMappingService.getClientInfoServiceMappingList().map((data) => {
      let list: ClientInfoServiceMappingViewModel[] = data;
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

  public updateClientInfoServiceMapping(clientInfoServiceMappingnViewModel: ClientInfoServiceMappingViewModel): Observable<any> {
    return this.clientInfoServiceMappingService.updateClientInfoServiceMapping(clientInfoServiceMappingnViewModel).map((data) => { return true; });
  }

  public deleteClientInfoServiceMapping(clientInfoServiceMappingId: number): Observable<any> {
    return this.clientInfoServiceMappingService.deleteClientInfoServiceMapping(clientInfoServiceMappingId).map((response) => {
      return true;
    });
  }

  public insertClientInfoServiceMapping(clientInfoServiceMappingViewModel: ClientInfoServiceMappingViewModel): Observable<ClientInfoServiceMappingViewModel> {

    let addClientInfoServiceMappingModel: ClientInfoServiceMappingViewModel = clientInfoServiceMappingViewModel;
    return this.clientInfoServiceMappingService.insertClientInfoServiceMapping(addClientInfoServiceMappingModel)
      .map((response) => {
        let clientInfoServiceMappingModel: ClientInfoServiceMappingViewModel = response;
        if (clientInfoServiceMappingModel)
          clientInfoServiceMappingModel.isEditMode = false;
        return clientInfoServiceMappingModel;
      });
  }

}

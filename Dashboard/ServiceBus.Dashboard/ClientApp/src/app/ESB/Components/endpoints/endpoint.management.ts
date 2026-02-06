import { EndpointService } from "./endpoint.service";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import {AddEndpoint  } from "../../../shared/models/endpoint/addEndpoint.model";
import { EndpointViewModel } from "../../../shared/models/endpoint/endpointView.model";
import { UpdateEndpoint } from "../../../shared/models/endpoint/updateEndpoint.model";

@Injectable()
export class EndpointManagment {

  constructor(private endpointService: EndpointService) {
  }

  public getEndpointList(): Observable<EndpointViewModel[]> {
    return this.endpointService.getEndpointList().map((data) => {
      let list: EndpointViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castEndpointModelToEndpointViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getEndpoint(id: string): Observable<EndpointViewModel> {
    return this.endpointService.getEndpoint(id).map((data) => {
      let item: EndpointViewModel = this.castEndpointModelToEndpointViewModel(data);
      return item;
    });
  }

  public insertEndpoint(EndpointView: EndpointViewModel): Observable<EndpointViewModel> {
    let addEndpointModel: AddEndpoint = EndpointView;
    return this.endpointService.insertEndpoint(addEndpointModel).map((data) => {
      let item: EndpointViewModel = this.castEndpointModelToEndpointViewModel(data);
      return item;
    });
  }

  public updateEndpoint(EndpointView: EndpointViewModel): Observable<EndpointViewModel> {
    let updateEndpoint: UpdateEndpoint = EndpointView;
    return this.endpointService.updateEndpoint(updateEndpoint).map((data) => {
      let item: EndpointViewModel = this.castEndpointModelToEndpointViewModel(data);
      return item;
    });
  }

  public deleteEndpoint(id: string): Observable<any> {
    return this.endpointService.deleteEndpoint(id).map((data) => { return true; });
  }

  private castEndpointModelToEndpointViewModel(EndpointModel) {
    let item: EndpointViewModel = EndpointModel;
    return item;
  }

}

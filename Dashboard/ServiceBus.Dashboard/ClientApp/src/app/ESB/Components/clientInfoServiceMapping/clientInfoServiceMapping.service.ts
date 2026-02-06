import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { Observable } from "rxjs";
import { ClientInfoServiceMappingModel } from "../../../shared/models/clientInfoServiceMapping/clientInfoServiceMapping.model";
import { UpdateClientInfoServiceMappingModel } from "../../../shared/models/clientInfoServiceMapping/updateClientInfoServiceMapping.model";

@Injectable()
export class ClientInfoServiceMappingService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getClientInfoServiceMapping(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMapping/' + id)
      .map((response: any) => {
        const data: ClientInfoServiceMappingModel = response;
        return data;
      });
  }

  getClientInfoServiceMappings(): Observable<ClientInfoServiceMappingModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMappings')
      .map((response: any) => {
        const data: ClientInfoServiceMappingModel[] = response;
        return data;
      });
  }

  public getClientInfoServiceMappingList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMappings')
      .map((response: any) => {
        const data: ClientInfoServiceMappingModel[] = response;
        return data;
      });
  }

  public updateClientInfoServiceMapping(updateClientInfoServiceMappingModel: UpdateClientInfoServiceMappingModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMappings', updateClientInfoServiceMappingModel)
      .map((response: any) => { return true; });
  }

  deleteClientInfoServiceMapping(clientInfoServiceMappingId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMappings/' + clientInfoServiceMappingId);
  }

  public insertClientInfoServiceMapping(clientInfoServiceMappingModel: ClientInfoServiceMappingModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ClientInfoServiceMappings', clientInfoServiceMappingModel)
      .map((response: any) => {
        const data: ClientInfoServiceMappingModel = response;
        return data;
      }
      );
  }

}

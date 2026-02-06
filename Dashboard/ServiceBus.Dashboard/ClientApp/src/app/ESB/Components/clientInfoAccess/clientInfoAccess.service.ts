import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { Observable } from "rxjs";
import { ClientInfoAccessModel } from "../../../shared/models/clientInfoAccess/clientInfoAccess.model";
import { UpdateClientInfoAccessModel } from "../../../shared/models/clientInfoAccess/updateClientInfoAccess.model";

@Injectable()
export class ClientInfoAccessService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getClientInfoAccess(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses/' + id)
      .map((response: any) => {
        const data: ClientInfoAccessModel = response;
        return data;
      });
  }

  getClientInfoAccesses(): Observable<ClientInfoAccessModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses')
      .map((response: any) => {
        const data: ClientInfoAccessModel[] = response;
        return data;
      });
  }


  public getClientInfoAccessList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses')
      .map((response: any) => {
        const data: ClientInfoAccessModel[] = response;
        return data;
      });
  }


  public updateClientInfoAccess(updateClientInfoAccessModel: UpdateClientInfoAccessModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses', updateClientInfoAccessModel)
      .map((response: any) => { return true; });
  }

  deleteClientInfoAccess(clientInfoAccessId: number[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses/ClientInfoAccessesDelete/', clientInfoAccessId);
  }

  public insertClientInfoAccess(clientInfoAccessModel: ClientInfoAccessModel[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ClientInfoAccesses', clientInfoAccessModel)
      .map((response: any) => {
        const data: ClientInfoAccessModel = response;
        return data;
      }
      );
  }

}

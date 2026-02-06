import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { EndpointModel } from "../../../shared/models/endpoint/endpoint.model";
import { AddEndpoint } from "../../../shared/models/endpoint/addEndpoint.model";
import { UpdateEndpoint } from "../../../shared/models/endpoint/updateEndpoint.model";
import { HttpClient } from "@angular/common/http";


@Injectable()
export class EndpointService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getEndpointList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/endpoints')
      .map((response: any) => {
        const data: EndpointModel[] = response;
        return data;
      });
  }

  public getEndpoint(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/endpoints/' + id)
      .map((response: any) => {
        const data: EndpointModel = response;
        return data;
      });
  }

  public insertEndpoint(endpointModel: AddEndpoint): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/endpoints', endpointModel)
      .map((response: any) => {
        const data: EndpointModel = response;
        return data;
      }
      );
  }

  public updateEndpoint(endpointModel: UpdateEndpoint): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/endpoints', endpointModel)
      .map((response: any) => {
        const data: EndpointModel = response;
        return data;
      }
      );
  }

  public deleteEndpoint(endpointId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/endpoints/' + endpointId)
  }
}

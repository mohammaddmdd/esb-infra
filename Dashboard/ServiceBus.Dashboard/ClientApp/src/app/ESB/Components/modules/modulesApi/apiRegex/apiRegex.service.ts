import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { ApiRegexModel } from "../../../../../shared/models/module/api/apiRegex/apiRegexModel";
import { UpdateApiRegexModel } from "../../../../../shared/models/module/api/apiRegex/updateApiRegex.model";
import { AddApiRegexModel } from "../../../../../shared/models/module/api/apiRegex/addApiRegex.model";
import { BaseService } from "../../../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { ApiWithState } from "../../../../../shared/models/module/api/apiwithstate";

@Injectable()
export class ApiRegexService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getApiRegexList(apiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/ApiRegexes')
      .map((response: any) => {
        const data: ApiRegexModel[] = response;
        return data;
      });
  }

  public insertApiRegex(apiId: number, ApiRegexModel: AddApiRegexModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiRegexes', ApiRegexModel)
      .map((response: any) => {
        const data: ApiRegexModel = response;
        return data;
      }
      );
  }

  getApiRegexsById(id: string, apiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiRegexes' + id)
      .map(
        (response: any) => {
          let data: ApiWithState = new ApiWithState();
          data = response;
          return data;
        });
  }
  public updateApiRegex(apiId: number, ApiRegexModel: UpdateApiRegexModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/ApiRegexes', ApiRegexModel)
      .map((response: any) => {
        const data: ApiRegexModel = response;
        return data;
      }
      );
  }

  public deleteApiRegex(apiId: number, ApiRegexId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/ApiRegexes/' + ApiRegexId)
  }
}


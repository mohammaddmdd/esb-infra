import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { ApiCacheItemModel } from "../../../../../shared/models/module/api/apiCacheItem/apiCacheItemModel";
import { BaseService } from "../../../../../shared/services/base.service";

@Injectable()
export class ApiCacheItemService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getApiCacheItemList(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiCacheItems')
      .map((response: any) => {
        const data: ApiCacheItemModel[] = response;
        return data;
      });
  }

  public getApiInpuListForCacheItem(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiCacheItem');
    //.map((response: any) => {
    //  const data: BusinessRuleInputOutputAssembly[] = response;
    //  return data;
    //});
  }

  public insertApiCacheItem(apiId: string, ApiCacheItemModel: ApiCacheItemModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiCacheItems', ApiCacheItemModel)
      .map((response: any) => {
        const data: ApiCacheItemModel = response;
        return data;
      }
      );
  }

  public updateApiCacheItem(apiId: string, apiCacheItemModel: ApiCacheItemModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiCacheItems', apiCacheItemModel)
      .map((response: any) => {
        const data: ApiCacheItemModel = response;
        return data;
      }
      );
  }

  public deleteApiCacheItem(apiId: string, apiCacheItemId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiCacheItems/' + apiCacheItemId)
  }

}

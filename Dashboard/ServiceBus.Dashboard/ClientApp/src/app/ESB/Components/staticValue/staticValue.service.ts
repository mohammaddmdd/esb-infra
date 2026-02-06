import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { StaticValueModel } from "../../../shared/models/staticValue/staticValue.model";
import { UpdateStaticValue } from "../../../shared/models/staticValue/updateStaticValue.model";
import { AddOrUpdateStaticValueModel } from "../../../shared/models/staticValue/addOrUpdateStaticValue.model";


@Injectable()
export class StaticValueService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getStaticValueList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/staticValues')
      .map((response: any) => {
        const data: StaticValueModel[] = response;
        return data;
      });
  }

  public getStaticValues(tableName: string, id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/staticValues/' + tableName+ '/'+ id)
      .map((response: any) => {
        const data: StaticValueModel[] = response;
        return data;
      });
  }

  public insertStaticValue(appSettingModel: AddOrUpdateStaticValueModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/staticValues', appSettingModel)
      .map((response: any) => {
        const data: StaticValueModel = response;
        return data;
      }
      );
  }

  public updateStaticValue(tableName: string, appSettingModel: UpdateStaticValue): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/staticValues/' + tableName + '/', appSettingModel)
      .map((response: any) => {
        const data: StaticValueModel = response;
        return data;
      }
      );
  }

  public deleteStaticValue(appSettingId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/staticValues/' + appSettingId)
  }

}

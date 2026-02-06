import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { AppSettingModel } from "../../../shared/models/appSetting/appSetting.model";
import { AddAppSetting } from "../../../shared/models/appSetting/addAppSetting.model";
import { UpdateAppSetting } from "../../../shared/models/appSetting/updateAppSetting.model";
import { TextModel } from "../../../shared/models/appSetting/text.model";


@Injectable()
export class AppSettingService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getAppSettingList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/appSettings')
      .map((response: any) => {
        const data: AppSettingModel[] = response;
        return data;
      });
  }

  public getAppSetting(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/appSettings/' + id)
      .map((response: any) => {
        const data: AppSettingModel = response;
        return data;
      });
  }

  public insertAppSetting(appSettingModel: AddAppSetting): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/appSettings', appSettingModel)
      .map((response: any) => {
        const data: AppSettingModel = response;
        return data;
      }
      );
  }

  public updateAppSetting(appSettingModel: UpdateAppSetting): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/appSettings', appSettingModel)
      .map((response: any) => {
        const data: AppSettingModel = response;
        return data;
      }
      );
  }

  public deleteAppSetting(appSettingId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/appSettings/' + appSettingId)
  }

  public encryptRsa(textModel: TextModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/appSettings/encryptRsa', textModel)
      .map((response: any) => {
        const data: string = response;
        return data;
      }
      );
  }

}

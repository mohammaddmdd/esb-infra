import { Http, Request, Response, RequestOptions, Headers, URLSearchParams } from "@angular/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { EnumValues } from 'enum-values';
import { isNullOrUndefined } from "util";
import { SoapModuleApiReplaceItemsWithState } from "../../../../shared/models/module/api/SoapModuleApiReplaceItemsWithState";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { ApiCompare } from "../../../../shared/models/module/api/apiCompareResponse";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { generateRowNumber, sortByRowNumberDescending, getUniqueId } from "../../../../shared/common/utility";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { BaseService } from "../../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { UrlModel } from "../../../../shared/models/module/api/url.model";
import { ApiAppSettingModel } from "../../../../shared/models/module/api/apiAppSetting/apiAppSettingModel";

@Injectable()
export class ApiService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  getSoapModuleApiReplaceItems(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ModuleApis/' + id + "/soapModuleApiReplaceItems")
      .map(
        (response: any) => {
          const data: SoapModuleApiReplaceItemsWithState[] = response;
          data.forEach(obj => {
            obj.EntityStatus = EntityStatusEnum.Unchange; obj.uniqueRowId = getUniqueId();
          });
          generateRowNumber(data);
          sortByRowNumberDescending(data);
          return data;
        });
  }

  updateSoapModuleApiReplaceItems(id: number, soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState[]): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/ModuleApis/' + id + '/SoapModuleApiReplaceItems', soapModuleApiReplaceItemsWithState)
      .map((response) => {
        return true;
      });
  }

  getApiByModuleId(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules/' + id + "/apis")
      .map(
        (response: any) => {
          const data: ApiWithState[] = response;
          data.forEach(obj => {
            obj.EntityStatus = EntityStatusEnum.Unchange; obj.uniqueRowId = getUniqueId();
          });
          sortByRowNumberDescending(data);
          generateRowNumber(data);
          return data;
        });
    }


    getApiByMediatorName(mediatorName: string): Observable<any> {
        return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules/' + mediatorName + "/mediatorApis")
            .map(
                (response: any) => {
                    const data: ApiWithState[] = response;
                    data.forEach(obj => {
                        obj.EntityStatus = EntityStatusEnum.Unchange; obj.uniqueRowId = getUniqueId();
                    });
                    sortByRowNumberDescending(data);
                    generateRowNumber(data);
                    return data;
                });
  }

  getModuleApiList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules/moduleApis')
      .map(
        (response: any) => {
          const data: ApiWithState[] = response;
          data.forEach(obj => {
            obj.EntityStatus = EntityStatusEnum.Unchange; obj.uniqueRowId = getUniqueId();
          });
          sortByRowNumberDescending(data);
          generateRowNumber(data);
          return data;
        });
  }



  getApiByApiId(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + id)
      .map(
        (response: any) => {
          const data: ApiWithState[] = response;
          return data;
        });
  }


  getModulesById(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules/' + id)
      .map(
        (response: any) => {
          let data: ModuleViewModel = new ModuleViewModel();
          data = response;
          return data;
        });
  }


  updateApiList(moduleId: number, ApiListModel: ApiWithState[]): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/apis', ApiListModel)
    .map(
      (response: any) => {
        const data: ApiWithState[] = response;
        data.forEach(obj => {
          obj.EntityStatus = EntityStatusEnum.Unchange; obj.uniqueRowId = getUniqueId();
        });
        sortByRowNumberDescending(data);
        generateRowNumber(data);
        return data;
      });
  }

  confirmActionCompare(moduleId: number, confirmActionCompare: ApiCompare[]): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/confirmActionCompare', confirmActionCompare)
      .map((response) => {
        return true;
      });
  }
  importSwaggerUrl(moduleId: number, url: UrlModel): Observable<any> {
    let options = super.getRequestOptionsClient();
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/importSwaggerUrl', url, options)
      .map(
        (response: any) => {
          const data: ApiCompare[] = response;
          data.forEach(obj => {
            if (!isNullOrUndefined(obj.oldApi))
              obj.oldApiString = obj.oldApi.name;
            if (!isNullOrUndefined(obj.newApi))
              obj.newApiString = obj.newApi.name + obj.newApi.path;
          });
          return data;
        }
      );
  }

  saveWsdlUrl(moduleId: number, url: UrlModel) {
    let options = super.getRequestOptionsClient();
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/saveWsdlUrl', url, options);
  }

  saveWsdlFile(moduleId: number, files) {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/saveWsdlFile', formData);
  }

  deleteWsdl(moduleId: number) {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/wsdl');
  }

  importWsdlUrl(moduleId: number, url: UrlModel): Observable<any> {
    let options = super.getRequestOptionsClient();
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/importWsdlUrl', url, options)
      .map(
        (response: any) => {
          const data: ApiCompare[] = response;
          data.forEach(obj => {
            if (!isNullOrUndefined(obj.oldApi))
              obj.oldApiString = obj.oldApi.name;
            if (!isNullOrUndefined(obj.newApi))
              obj.newApiString = obj.newApi.name + obj.newApi.path;
          });
          return data;
        }
      );
  }
  importWsdlFile(moduleId: number, files): Observable<any> {
    const formData = new FormData();
    for (let file of files)
     formData.append('file', file);
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/importWsdlFile', formData)
      .map(
        (response: any) => {

          const data: ApiCompare[] = response;
          data.forEach(obj => {
            if (!isNullOrUndefined(obj.oldApi))
              obj.oldApiString = obj.oldApi.name;
            if (!isNullOrUndefined(obj.newApi))
              obj.newApiString = obj.newApi.name + obj.newApi.path;

          });
          return data;
        }
      );
  }

  importSwagerFile(moduleId: number, files): Observable<any> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/importSwaggerFile', formData)
      .map(
        (response: any) => {
          const data = response;
          data.forEach(obj => {
            if (!isNullOrUndefined(obj.oldApi))
              obj.oldApiString = obj.oldApi.name;
            else
              obj.oldApiString = '';

            if (!isNullOrUndefined(obj.newApi))
              obj.newApiString = obj.newApi.name + obj.newApi.path;
            else
              obj.newApiString = '';

          });
          return data;
        }
      );
  }

  public getApiAppSettingList(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/appSettings/' + apiId + '/apiAppSettings')
      .map((response: any) => {
        const data: ApiAppSettingModel[] = response;
        return data;
      });
  }

  public insertApiAppSetting(apiId: string, apiAppSettingModel: ApiAppSettingModel): Observable<any> {
     
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/appSettings/' + apiId + '/apiAppSettings/', apiAppSettingModel)
      .map((response: any) => {
        const data: ApiAppSettingModel = response;
        return data;
      }
      );
  }

  public deleteApiAppSetting(apiId: string, appSettingId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/appSettings/' + apiId + '/apiAppSettings/' + appSettingId)
  }

}


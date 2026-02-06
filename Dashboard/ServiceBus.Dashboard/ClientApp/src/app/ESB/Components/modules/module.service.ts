import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { RequestOptions, Http, Response, ResponseContentType } from "@angular/http";
import { BaseService } from "../../../shared/services/base.service";
import { ModuleModel } from "../../../shared/models/module/module.model";
import { AddModuleModel } from "../../../shared/models/module/addModule.model";
import { ApiCreateModel } from "../../../shared/models/module/api/apiCreateModel";
import { AddModuleEndPoint } from "../../../shared/models/module/AddModuleEndPoint";
import { ModuleEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/moduleEndpoint.model";
import { UpdateModuleModel } from "../../../shared/models/module/updateModule.model";
import { EndpointModel } from "../../../shared/models/module/endpoint/endpoint.model";
import { HeaderModel } from "../../../shared/models/module/header/header.model";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { decodeUtf8 } from '../../../shared/common/utility';
import { MsgMappingModel } from "../../../shared/models/module/msgMapping/msgMapping.model";
import { HeaderIds } from "../../../shared/models/module/header/HeaderId.model";
//import { ResultMessageModel } from "../../../shared/models/resultMessage/resultMessage.model";

@Injectable()
export class ModuleService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getModuleList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules')
      .map((response: any) => {
        const data: ModuleModel[] = response;
        return data;
      });
  }

  public getModule(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/modules/' + id)
      .map((response: any) => {
        const data: ModuleModel = response;
        return data;
      });
  }

  //public getResultMessageList(): Observable<any> {
  //  return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/GetResultMessage', null)
  //    .map((response: any) => {
  //      const data: ResultMessageModel[] = response;
  //      return data;
  //    });
  //}

  public insertModule(moduleModel: AddModuleModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules', moduleModel)
      .map((response: any) => {
        const data: ModuleModel = response;
        return data;
      }
      );
  }

  //public insertResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
  //  return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/InsertResultMessage', resultMessageModel)
  //    .map((response: any) => {
  //      return response;
  //    });
  //}

  public insertModuleEndPoint(moduleId: number, addModuleEndPoint: AddModuleEndPoint): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/endpoints', addModuleEndPoint)
      .map((response: any) => {
        const data: ModuleEndpointModel = response;
        return data;
      }
      );
  }

  public insertModuleMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    let str = "sourceName=" + msgMappingModel.sourceName + "&sourceRsCode=" + msgMappingModel.sourceRsCode + "&ipgRsCode=" + msgMappingModel.ipgRsCode;
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/InsertMsgMapping?' + str, null)
      .map((response: any) => {
        //const data: ModuleEndpointModel = response;
        //return data;
        return response;
      });
  }

  public updateModule(moduleModel: UpdateModuleModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/modules', moduleModel)
      .map((response: any) => {
        const data: ModuleModel = response;
        return data;
      }
      );
  }

  public deleteModule(moduleId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/modules/' + moduleId)
  }

  public deleteModuleEndpoint(moduleEndpointId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/ModuleEndpoints/' + moduleEndpointId);
  }

  public deleteModuleMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    let str = "sourceName=" + msgMappingModel.sourceName + "&sourceRsCode=" + msgMappingModel.sourceRsCode;
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/MsgMapping/DeleteMsgMapping?' + str)
      .map((response: any) => {
        return response;
      });
  }

  public getModuleEndpointList(moduleId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/endpoints')
      .map((response: any) => {
        const data: EndpointModel[] = response;
        return data;
      });
  }

  public getModuleMsgMappingList(moduleName: string): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/GetMsgMapping?sourceName=' + moduleName, null)
      .map((response: any) => {
        const data: MsgMappingModel[] = response;
        return data;
      });
  }

  public updateModuleEndpoint(moduleEndpointId: number, endpointModel: EndpointModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/ModuleEndpoints/' + moduleEndpointId, endpointModel)
      .map((response: any) => { return true; });
  }


  public updateModuleMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    let str = "sourceName=" + msgMappingModel.sourceName + "&sourceRsCode=" + msgMappingModel.sourceRsCode + "&ipgRsCode=" + msgMappingModel.ipgRsCode;
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/UpdateMsgMapping?' + str, null)
      .map((response: any) => {
        return response;
      });
  }

  //public updateResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
  //  let str = "rsCode=" + resultMessageModel.rsCode + "&title=" + resultMessageModel.title + "&enMessage=" + resultMessageModel.enMessage + "&faMessage=" + resultMessageModel.faMessage;
  //  return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/UpdateResultMessage?' + str, null)
  //    .map((response: any) => {
  //      return response;
  //    });
  //}

  //public deleteResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
  //  let str = "rsCode=" + resultMessageModel.rsCode;
  //  return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/DeleteResultMessage?' + str, null)
  //    .map((response: any) => {
  //      return response;
  //    });
  //}

  public getHeaderList(ids: HeaderIds, headerIOType: number): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/headers/' + headerIOType, ids)
      .map((response: any) => {
        const data: HeaderModel = response;
        return data;
      });
  }

  public updateHeaderList(headerListModel: HeaderModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Modules/Headers', headerListModel)
      .map((response) => { return true; });
  }

  importEndPointFile(moduleEndpointId: number, files): Observable<any> {

    const formData = new FormData();
    for (let file of files)
      formData.append('certificate', file);
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/ModuleEndpoints/' + moduleEndpointId + '/uploadCertificate', formData, { responseType: 'text' })
      .map((response: any) => {
        return true;
      });
  }

  public downloadCertificate(moduleEndpointId: number) {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/ModuleEndpoints/' + moduleEndpointId + '/DownloadCertificate', { responseType: 'blob' })//{ responseType: 'blob' }) { responseType: ResponseContentType.Blob })
      .map((response: any) => {
        return response;
      });
  }

  downloadWsdl(moduleId: number) {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/downloadWsdl', { responseType: 'arraybuffer' })
      .map(res => new Blob([res], { type: 'text/plain' }))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  downloadApisFile(moduleId: number) {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/downloadApisFile')
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
        ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  textApisFile(moduleId: number): Observable<string> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Modules/' + moduleId + '/textApisFile')
      .map((response: any) => {
        const data: string = response;
        return data;
      });
  }

  getApiListFromFile(files, moduleId: number): Observable<ApiCreateModel[]> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);

    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/getApiListFromFile', formData)
      .map((response: any) => {
        const data: ApiCreateModel[] = response;
        return data;
      });
  }

  getApiListFromText(text, moduleId: number): Observable<ApiCreateModel[]> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/getApiListFromText', text)
      .map((response: any) => {
        const data: ApiCreateModel[] = response;
        return data;
      });
  }

  public importApis(moduleId: number, files, apiModels: ApiCreateModel[], isClone: boolean): Observable<any> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);

    //let test: { ApiCreateModel }[] = [];

    //for (let apiModel of apiModels)
    //  test.push(apiModel);

    var sdfsdfs = JSON.stringify(apiModels);
    formData.append('apiModules', JSON.stringify(apiModels));
    formData.append('isClone', JSON.stringify(isClone));
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/importApis', formData);
  }

  public importApisFromText(moduleId: number, textContent, apiModels: ApiCreateModel[], isClone: boolean): Observable<any> {
    let providedObj = {};
    providedObj['fileContent'] = textContent;
    providedObj['apiModules'] = JSON.stringify(apiModels);
    providedObj['isClone'] = isClone;
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/importApisFromText', providedObj)
      .map((response: any) => {
        return response;
      });
  }

  public downloadSwaggerFile() {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Swagger/downloadSwaggerFile')
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
        ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  restoreClones(moduleId: number, moduleApiIds: any[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/modules/' + moduleId + '/restoreClones', moduleApiIds)
      .map((response: any) => {
        return response;
      });
  }
}

import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { ApiStepModel } from "../../../../../shared/models/module/api/apiStep/apiStepModel";
import { UpdateApiStepModel } from "../../../../../shared/models/module/api/ApiStep/updateApiStep.model";
import { AddApiStepModel } from "../../../../../shared/models/module/api/ApiStep/addApiStep.model";
import { BaseService } from "../../../../../shared/services/base.service";
import { sortByStepAscending } from "../../../../../shared/common/utility";
import { HttpClient } from "@angular/common/http";
import { ModuleApiProp } from "../../../../../shared/models/module/api/ModuleApiProp";
import { ModuleApiPropMapping, ModuleApiPropMappingForTest } from "../../../../../shared/models/module/api/ModuleApiPropMapping";
import { MediatorStepEnum } from "../../../../../shared/models/enum/apiStepTypes.enum";
import { ModuleApiDataMapping } from "../../../../../shared/models/module/api/ModuleApiِDataMapping";
import { ModuleApiDecisionMapping } from "../../../../../shared/models/module/api/ModuleApiDecisionMapping";

@Injectable()
export class ApiStepService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getApiStepList(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/moduleApiSteps')
      .map((response: any) => {
        const data: ApiStepModel[] = response;
        sortByStepAscending(data);
        return data;
      });
  }

  public insertApiStep(apiId: string, ApiStepModel: AddApiStepModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/moduleApiSteps', ApiStepModel)
      .map((response: any) => {
        const data: ApiStepModel = response;
        return data;
      }
      );
  }

  public updateApiStep(apiId: string, apiStepUpdateModel: UpdateApiStepModel): Observable<any> {
    let updateApiStep: UpdateApiStepModel = apiStepUpdateModel;
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/moduleApiSteps', updateApiStep)
      .map((response: any) => {
        const data: ApiStepModel = response;
        return data;
      }
      );
  }

  public deleteApiStep(apiId: string, apiStepId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/moduleApiSteps/' + apiStepId)
  }

  public GetModuleApiProps(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/GetModuleApiProps')
      .map((response: any) => {
        const data: ModuleApiProp[] = response;
        return data;
      });
  }

  public addModuleApiProp(apiId: string, moduleApiProp: ModuleApiProp): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/AddModuleApiProp', moduleApiProp)
  }

  public updateModuleApiProp(apiId: string, moduleApiProp: ModuleApiProp): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/UpdateModuleApiProp', moduleApiProp)
  }

  public deleteModuleApiProp(apiId: string, moduleApiPropId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/deleteModuleApiProp/' + moduleApiPropId)
  }

  public GetModuleApiPropMappings(apiId: string, apiStepId: string): Observable<ModuleApiPropMapping[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/GetModuleApiPropMappings/' + apiStepId)
      .map((response: any) => {
        const data: ModuleApiPropMapping[] = response;
        return data;
      });
  }

  public addModuleApiPropMapping(apiId: string, moduleApiPropMapping: ModuleApiPropMapping): Observable<ModuleApiPropMapping> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/AddModuleApiPropMapping', moduleApiPropMapping)
      .map((response: any) => {
        const data: ModuleApiPropMapping = response;
        return data;
      });
  }

  public updateModuleApiPropMapping(apiId: string, moduleApiPropMapping: ModuleApiPropMapping): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/UpdateModuleApiPropMapping', moduleApiPropMapping)
  }

  public deleteModuleApiPropMapping(apiId: string, moduleApiPropMappingId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/deleteModuleApiPropMapping/' + moduleApiPropMappingId)
  }

  public testModuleApiPropMapping(apiId: string, moduleApiPropMapping: ModuleApiPropMappingForTest): Observable<string> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/testModuleApiPropMapping', moduleApiPropMapping)
      .map((response: any) => {
        const data: string = response;
        return data;
      });
  }



  public getModuleApiDataMapping(apiId: string, apiStepId: string): Observable<ModuleApiDataMapping> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/GetModuleApiDataMapping/' + apiStepId)
      .map((response: any) => {
        const data: ModuleApiDataMapping = response;
        return data;
      });
  }

  public saveModuleApiDataMapping(apiId: string, moduleApiDataMapping: ModuleApiDataMapping): Observable<ModuleApiDataMapping> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/SaveModuleApiDataMapping', moduleApiDataMapping)
      .map((response: any) => {
        const data: ModuleApiDataMapping = response;
        return data;
      });
  }

  

  public getModuleApiDecisionMappings(apiId: string, apiStepId: string): Observable<ModuleApiDecisionMapping[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/getModuleApiDecisionMappings/' + apiStepId)
      .map((response: any) => {
        const data: ModuleApiDecisionMapping[] = response;
        return data;
      });
  }

  public addModuleApiDecisionMapping(apiId: string, moduleApiDecisionMapping: ModuleApiDecisionMapping): Observable<ModuleApiDecisionMapping> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/addModuleApiDecisionMapping', moduleApiDecisionMapping)
      .map((response: any) => {
        const data: ModuleApiDecisionMapping = response;
        return data;
      });
  }

  public updateModuleApiDecisionMapping(apiId: string, moduleApiDecisionMapping: ModuleApiDecisionMapping): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/updateModuleApiDecisionMapping', moduleApiDecisionMapping)
  }

  public deleteModuleApiDecisionMapping(apiId: string, moduleApiDecisionMappingId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/deleteModuleApiDecisionMapping/' + moduleApiDecisionMappingId)
  }

  public getApiStep(apiStepId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/moduleApiStep/' + apiStepId)
      .map((response: any) => {
        const data: ApiStepModel = response;
        return data;
      });
  }


}


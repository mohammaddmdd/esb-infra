import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { ApiInputOutputTypeModel } from "../../../../../shared/models/module/api/apiInputOutputType/apiInputOutputTypeModel";
import { BankModel } from "../../../../../shared/models/module/api/apiInputOutputType/bankModel";
import { BaseService } from "../../../../../shared/services/base.service";
import { BusinessRuleInputOutputAssembly } from "../../../../../shared/models/businessRule/br/businessRuleInputOutputAssembly";

@Injectable()
export class ApiInputOutputTypeService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getApiInputOutputTypeList(apiId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiInputOutputTypes')
      .map((response: any) => {
        const data: ApiInputOutputTypeModel[] = response;
        return data;
      });
  }

  public getApiOutputTypeList(apiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiOutputTypes')
      .map((response: any) => {
        const data: BusinessRuleInputOutputAssembly[] = response;
        return data;
      });
  }

  public insertApiInputOutputType(apiId: string, apiInputOutputTypeModel: ApiInputOutputTypeModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiInputOutputTypes', apiInputOutputTypeModel)
      .map((response: any) => {
        const data: ApiInputOutputTypeModel = response;
        return data;
      }
      );
  }

  public updateApiInputType(apiId: string, apiInputTypeModel: ApiInputOutputTypeModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiInputOutputTypes', apiInputTypeModel)
      .map((response: any) => {
        const data: ApiInputOutputTypeModel = response;
        return data;
      }
      );
  }

  public deleteApiInputType(apiId: string, apiInputOutputTypeId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/moduleApis/' + apiId + '/apiInputOutputTypes/' + apiInputOutputTypeId)
  }

  public getBankList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Banks')
      .map((response: any) => {
        const data: BankModel[] = response;
        return data;
      });
  }


}


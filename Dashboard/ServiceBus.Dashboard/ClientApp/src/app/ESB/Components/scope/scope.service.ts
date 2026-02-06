import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { Observable } from "rxjs";
import { ScopeModel } from "../../../shared/models/scope/scope.model";
import { UpdateScopeModel } from "../../../shared/models/scope/updateScope.model";
import { ScopeModuleApisModel } from "../../../shared/models/scopeModuleApis/scopeModuleApis.model";

@Injectable()
export class ScopeService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getScope(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Scopes/' + id)
      .map((response: any) => {
        const data: ScopeModel = response;
        return data;
      });
  }

  getScopes(): Observable<ScopeModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Scopes')
      .map((response: any) => {
        const data: ScopeModel[] = response;
        return data;
      });
  }


  public getScopeList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Scopes')
      .map((response: any) => {
        const data: ScopeModel[] = response;
        return data;
      });
  }

  public getScopeModuleApisList(scopeId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Scopes/ScopeModuleApi/'+ scopeId +'/Scope')
      .map((response: any) => {
        const data: ScopeModuleApisModel[] = response;
        return data;
      });
  }


  public updateScope(updateScopeModel: UpdateScopeModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Scopes', updateScopeModel)
      .map((response: any) => { return true; });
  }

  deleteScope(scopeId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/Scopes/' + scopeId);
  }


  deleteScopeModuleApi(scopeModuleApiId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/Scopes/ScopeModuleApi/' + scopeModuleApiId);
  }

  public insertScope(scopeModel: ScopeModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Scopes', scopeModel)
      .map((response: any) => {
        const data: ScopeModel = response;
        return data;
      }
      );
  }

  public insertScopeModuleApi(scopeModuleApisModel: ScopeModuleApisModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Scopes/ScopeModuleApi', scopeModuleApisModel)
      .map((response: any) => {
        const data: ScopeModuleApisModel = response;
        return data;
      }
      );
  }

  getOauthToken(): Observable<string> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Ouath/GetToken')
      .map((response: any) => {
        const data = response;
        return data;
      });
  }


}

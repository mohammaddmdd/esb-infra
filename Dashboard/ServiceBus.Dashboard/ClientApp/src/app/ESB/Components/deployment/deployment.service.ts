import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { decodeUtf8 } from "../../../shared/common/utility";
import { BaseService } from "../../../shared/services/base.service";
import { DeployArrayResult } from "./models/deployArrayResult";
import { DeployBoolResult } from "./models/deployBooResultl";

@Injectable()
export class DeploymentService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getBranches(password): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GetBranches', password)
      .map((response: any) => {
        const data: DeployArrayResult = response;
        return data;
      });
  }

  public goToSource(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GoToSource', branchModel)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public copyProjects(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/CopyProjects', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public goToDest(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GoToDest', branchModel)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public pasteProjects(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/PasteProjects', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public addToSolution(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/AddToSolution', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public version(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/Version', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public appSetting(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/AppSetting', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public build(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/Build', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public pushAll(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/PushAll', branchModel)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public allStep(selectedProjects): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/AllStep', selectedProjects)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public getUpdated(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GetUpdated', branchModel)
      .map((response: any) => {
        const data: DeployArrayResult = response;
        return data;
      });
  }

  public getAll(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GetAll', branchModel)
      .map((response: any) => {
        const data: DeployArrayResult = response;
        return data;
      });
  }

  public getExcluded(branchModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/GetExcluded', branchModel)
      .map((response: any) => {
        const data: DeployArrayResult = response;
        return data;
      });
  }


  public applyAll(applyAllModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/applyAll', applyAllModel)
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public cleanGit(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Deployment/cleanGit')
      .map((response: any) => {
        const data: DeployBoolResult = response;
        return data;
      });
  }

  public saveDllsToDbFromExportPath(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/saveDllsToDbFromExportPath', null)
      .map((response: any) => {
        return response;
      });
  }

  public exportZipedDllsFromExportPath(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/exportZipedDllsFromExportPath', null, { responseType: 'blob' })
      .map((response: any) =>
        new Blob([response], { type: 'application/zip' })
      )
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  public importZipedDllsToDb(files): Observable<any> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/importZipedDllsToDb', formData)
      .map((response: any) => {
        return response;
      });
  }

  public resetMediatorVersions(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Deployment/resetMediatorVersions', null)
      .map((response: any) => {
        return response;
      });
  }
}


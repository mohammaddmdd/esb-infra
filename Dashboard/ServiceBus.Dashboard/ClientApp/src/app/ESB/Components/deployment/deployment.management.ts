import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { DeploymentService } from "./deployment.service";
import { DeployArrayResult } from "./models/deployArrayResult";
import { DeployBoolResult } from "./models/deployBooResultl";
import { DeploymentModel } from "./models/deploymentModel";

@Injectable()
export class DeploymentManagement {

  constructor(private deploymentService: DeploymentService) {
  }


  public getBranches(password): Observable<DeployArrayResult> {
    return this.deploymentService.getBranches(password).map((data) => {
      let deployArrayResult: DeployArrayResult = data;
      return deployArrayResult;
    });
  }

  public goToSource(branchModel): Observable<DeployBoolResult> {
    return this.deploymentService.goToSource(branchModel).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public copyProjects(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.copyProjects(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public goToDest(branchModel): Observable<DeployBoolResult> {
    return this.deploymentService.goToDest(branchModel).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public pasteProjects(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.pasteProjects(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public addToSolution(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.addToSolution(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public version(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.version(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public appSetting(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.appSetting(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public build(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.build(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public pushAll(branchModel): Observable<DeployBoolResult> {
    return this.deploymentService.pushAll(branchModel).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public allStep(selectedProjects): Observable<DeployBoolResult> {
    return this.deploymentService.allStep(selectedProjects).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }


  public getUpdated(branchModel): Observable<DeployArrayResult> {
    return this.deploymentService.getUpdated(branchModel).map((data) => {
      let deployArrayResult: DeployArrayResult = data;
      return deployArrayResult;
    });
  }


  public getAll(branchModel): Observable<DeployArrayResult> {
    return this.deploymentService.getAll(branchModel).map((data) => {
      let deployArrayResult: DeployArrayResult = data;
      return deployArrayResult;
    });
  }

  public getExcluded(branchModel): Observable<DeployArrayResult> {
    return this.deploymentService.getExcluded(branchModel).map((data) => {
      let deployArrayResult: DeployArrayResult = data;
      return deployArrayResult;
    });
  }


  public applyAll(applyAllModel): Observable<DeployBoolResult> {
    return this.deploymentService.applyAll(applyAllModel).map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public cleanGit(): Observable<DeployBoolResult> {
    return this.deploymentService.cleanGit().map((data) => {
      let deployBoolResult: DeployBoolResult = data;
      return deployBoolResult;
    });
  }

  public saveDllsToDbFromExportPath(): Observable<any> {
    return this.deploymentService.saveDllsToDbFromExportPath().map((data) => {
      return data;
    });
  }

  public exportZipedDllsFromExportPath(): Observable<any> {
    return this.deploymentService.exportZipedDllsFromExportPath().map((data) => {
      return data;
    });
  }

  public importZipedDllsToDb(files): Observable<any> {
    return this.deploymentService.importZipedDllsToDb(files).map((data) => {
      return data;
    });
  }

  public resetMediatorVersions(): Observable<any> {
    return this.deploymentService.resetMediatorVersions().map((data) => {
      return data;
    });
  }

}

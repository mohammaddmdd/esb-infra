import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { isListEmpty, getUniqueId, generateRowNumber, sortByRowNumberDescending } from "../../../shared/common/utility";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { ScopeService } from "./scope.service";
import { ScopeViewModel } from "../../../shared/models/scope/scopeView.model";
import { ScopeModuleApisViewModel } from "../../../shared/models/scopeModuleApis/scopeModuleApisView.model";
import { ScopeModuleApisModel } from "../../../shared/models/scopeModuleApis/scopeModuleApis.model";

@Injectable()
export class ScopeManagement {

  constructor(private scopeService: ScopeService) { }

  public getScopeList(): Observable<ScopeViewModel[]> {
    return this.scopeService.getScopeList().map((data) => {
      let list: ScopeViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
        });
        generateRowNumber(list);
        sortByRowNumberDescending(list);
      }
      return list;
    });
  }

  public getScopeModuleApisList(scopeId: number): Observable<ScopeModuleApisViewModel[]> {
    return this.scopeService.getScopeModuleApisList(scopeId).map((data) => {
      let list: ScopeModuleApisViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
        });
        generateRowNumber(list);
        sortByRowNumberDescending(list);
      }
      return list;
    });
  }


  public getScope(scopeId: number): Observable<ScopeViewModel> {
    return this.scopeService.getScope(scopeId).map((data) => {
      let scopeViewModel: ScopeViewModel = data;
      if (scopeViewModel)
        scopeViewModel.isEditMode = false;
      return scopeViewModel;
    });
  }

  public updateScope(scopenViewModel: ScopeViewModel): Observable<any> {
    return this.scopeService.updateScope(scopenViewModel).map((data) => { return true; });
  }

  public deleteScope(scopeId: number): Observable<any> {
    return this.scopeService.deleteScope(scopeId).map((response) => {
      return true;
    });
  }

  public deleteScopeModuleApi(scopeModuleApiId: number): Observable<any> {
    return this.scopeService.deleteScopeModuleApi(scopeModuleApiId).map((response) => {
      return true;
    });
  }



  public insertScope(scopeViewModel: ScopeViewModel): Observable<ScopeViewModel> {

    let addScopeModel: ScopeViewModel = scopeViewModel;
    return this.scopeService.insertScope(addScopeModel)
      .map((response) => {
        let scopeModel: ScopeViewModel = response;
        if (scopeModel)
          scopeModel.isEditMode = false;
        return scopeModel;
      });
  }

  public insertScopeModuleApi(scopeModuleApisViewModel: ScopeModuleApisViewModel): Observable<ScopeModuleApisModel> {

    let addScopeModuleApiModel: ScopeModuleApisViewModel = scopeModuleApisViewModel;
    return this.scopeService.insertScopeModuleApi(addScopeModuleApiModel)
      .map((response) => {
        let scopeModuleApisModel: ScopeModuleApisViewModel = response;
        if (scopeModuleApisModel)
          scopeModuleApisModel.isEditMode = false;
        return scopeModuleApisModel;
      });
  }

}

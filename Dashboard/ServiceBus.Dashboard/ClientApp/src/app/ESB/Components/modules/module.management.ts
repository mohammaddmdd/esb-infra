import { ModuleService } from "./module.service";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { EnumValues } from "enum-values";
import { ApiService } from "./modulesApi/api.service";
import { AddModuleEndPoint } from "../../../shared/models/module/AddModuleEndPoint";
import { HeaderModel } from "../../../shared/models/module/header/header.model";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending, sortByStepAscending } from "../../../shared/common/utility";
import { ApiStepViewModel } from "../../../shared/models/module/api/apiStep/apiStepView.model";
import { UpdateApiStepModel } from "../../../shared/models/module/api/apiStep/updateApiStep.model";
import { AddApiStepModel } from "../../../shared/models/module/api/apiStep/addApiStep.model";
import { AddModuleModel } from "../../../shared/models/module/addModule.model";
import { ApiWithState } from "../../../shared/models/module/api/apiwithstate";
import { ModuleViewModel } from "../../../shared/models/module/moduleView.model";
import { EndpointViewModel } from "../../../shared/models/module/endpoint/endpointView.model";
import { UpdateModuleModel } from "../../../shared/models/module/updateModule.model";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { MsgMappingViewModel } from "../../../shared/models/module/msgMapping/msgMappingView.model";
import { MsgMappingModel } from "../../../shared/models/module/msgMapping/msgMapping.model";
import { ApiStepService } from "./modulesApi/apiSteps/apiStep.service";
import { ApiRegexService } from "./modulesApi/apiRegex/apiRegex.service";
import { AddRegexModel } from "../../../shared/models/mediator/regex/addRegex.model";
import { RegexViewModel } from "../../../shared/models/mediator/regex/regexView.model";
import { UpdateRegexModel } from "../../../shared/models/mediator/regex/updateRegex.model";
import { ApiRegexViewModel } from "../../../shared/models/module/api/apiRegex/apiRegexView.model";
import { AddApiRegexModel } from "../../../shared/models/module/api/apiRegex/addApiRegex.model";
import { UpdateApiRegexModel } from "../../../shared/models/module/api/apiRegex/updateApiRegex.model";
import { ApiInputOutputTypeViewModel } from "../../../shared/models/module/api/apiInputOutputType/apiInputOutputTypeView.model";
import { ApiInputOutputTypeModel } from "../../../shared/models/module/api/apiInputOutputType/apiInputOutputTypeModel";
import { ApiInputOutputTypeService } from "./modulesApi/apiInputOutputTypes/apiInputOutputType.service";
import { BusinessRuleInputOutputAssembly } from "../../../shared/models/businessRule/br/businessRuleInputOutputAssembly";
import { ApiCacheItemViewModel } from "../../../shared/models/module/api/apiCacheItem/apiCacheItemView";
import { ApiCacheItemService } from "./modulesApi/apiCacheItems/apiCacheItem.service";
import { ApiCacheItemModel } from "../../../shared/models/module/api/apiCacheItem/apiCacheItemModel";
import { ApiAppSettingViewModel } from "../../../shared/models/module/api/apiAppSetting/apiAppSettingView.model";
import { HeaderIds } from "../../../shared/models/module/header/HeaderId.model";

//import { ResultMessageModel } from "../../../shared/models/resultMessage/resultMessage.model";


@Injectable()
export class ModuleManagment {

  constructor(private moduleService: ModuleService, private apiRegexsService: ApiRegexService, private apiService: ApiService, private apiStepService: ApiStepService,
    private apiInputOutputTypeService: ApiInputOutputTypeService, private apiCacheItemService: ApiCacheItemService) {
  }

  public getModuleList(): Observable<ModuleViewModel[]> {
    return this.moduleService.getModuleList().map((data) => {
      let list: ModuleViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castModuleModelToModuleViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getModule(id: number): Observable<ModuleViewModel> {
    return this.moduleService.getModule(id).map((data) => {
      let item: ModuleViewModel = this.castModuleModelToModuleViewModel(data);
      return item;
    });
  }

  //public getResultMessageList(): Observable<ResultMessageModel[]> {
  //  return this.moduleService.getResultMessageList().map((data) => {
  //    let list: ResultMessageModel[] = data;
  //    if (list) {
  //    }
  //    return list;
  //  });
  //}

  public downloadCertificate(moduleEndpointId: number) {
    return this.moduleService.downloadCertificate(moduleEndpointId);
  }

  downloadWsdl(moduleId: number) {
    return this.moduleService.downloadWsdl(moduleId);
  }

  public insertModule(moduleView: ModuleViewModel): Observable<ModuleViewModel> {
    let addModuleModel: AddModuleModel = moduleView;
    return this.moduleService.insertModule(addModuleModel).map((data) => {
      let item: ModuleViewModel = this.castModuleModelToModuleViewModel(data);
      return item;
    });
  }

  //public insertResultMessage(resultMessage: ResultMessageModel): Observable<any> {
  //  return this.moduleService.insertResultMessage(resultMessage).map((data) => {
  //    return data;
  //  });
  //}

  public insertModuleEndPoint(moduleId: number, endpointViewModel: EndpointViewModel): Observable<EndpointViewModel> {
    let addModuleModel: AddModuleEndPoint = endpointViewModel;
    return this.moduleService.insertModuleEndPoint(moduleId, addModuleModel).map((data) => {
      let item: EndpointViewModel = data;
      return item;
    });
  }

  public insertModuleMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    return this.moduleService.insertModuleMsgMapping(msgMappingModel).map((data) => {
      return data;
    });
  }

  public updateModule(moduleView: ModuleViewModel): Observable<ModuleViewModel> {
    let updateModule: UpdateModuleModel = moduleView;
    return this.moduleService.updateModule(updateModule).map((data) => {
      let item: ModuleViewModel = this.castModuleModelToModuleViewModel(data);
      return item;
    });
  }

  //public updateResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
  //  return this.moduleService.updateResultMessage(resultMessageModel).map((data) => { return data; });
  //}

  //public deleteResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
  //  return this.moduleService.deleteResultMessage(resultMessageModel).map((data) => { return data; });
  //}

  public deleteModule(id: number): Observable<any> {
    return this.moduleService.deleteModule(id).map((data) => { return true; });
  }

  public deleteModuleEndPoint(moduleEndpointId: number): Observable<any> {
    return this.moduleService.deleteModuleEndpoint(moduleEndpointId).map((data) => { return true; });
  }

  public deleteModuleMsgMapping(msgMappingModel: MsgMappingViewModel): Observable<any> {
    return this.moduleService.deleteModuleMsgMapping(msgMappingModel).map((data) => { return data; });
  }

  public getModuleEndpointList(moduleId: number): Observable<EndpointViewModel[]> {
    return this.moduleService.getModuleEndpointList(moduleId).map((data) => {
      let list: EndpointViewModel[] = data;
      if (list) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
        });
        sortByRowNumberDescending(list);
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getModuleMsgMappingList(moduleName: string): Observable<MsgMappingViewModel[]> {
    return this.moduleService.getModuleMsgMappingList(moduleName).map((data) => {
      let list: MsgMappingViewModel[] = data;
      if (list) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
        });
        sortByRowNumberDescending(list);
        generateRowNumber(list);
      }
      return list;
    });
  }


  public updateModuleEndpoint(moduleEndpointId: number, endpoint: EndpointViewModel): Observable<any> {
    return this.moduleService.updateModuleEndpoint(moduleEndpointId, endpoint).map((data) => { return true; });
  }

  public updateModuleMsgMapping(msgMappingModel: MsgMappingViewModel): Observable<any> {
    return this.moduleService.updateModuleMsgMapping(msgMappingModel).map((data) => { return data; });
  }

  public UploadEndpointFile(moduleEndpointId: number, files): Observable<any> {
    return this.moduleService.importEndPointFile(moduleEndpointId, files).map((data) => { return true; });
  }

  public getModuleHeaderList(ids: HeaderIds, headerIOType: number): Observable<HeaderModel> {
    return this.moduleService.getHeaderList(ids, headerIOType).map((data) => {
      const list: HeaderModel = data;
      if (list) {

        if (headerIOType == 1) {
          list.static.forEach(obj => {
            obj.entityStatus = EntityStatusEnum.Unchange;
            obj.isEditMode = false;
            obj.uniqueRowId = getUniqueId();
          });
          generateRowNumber(list.static);
          sortByRowNumberDescending(list.static);

          list.system.forEach(obj => {
            obj.entityStatus = EntityStatusEnum.Unchange;
            obj.isEditMode = false;
            obj.uniqueRowId = getUniqueId();
          });
          generateRowNumber(list.system);
          sortByRowNumberDescending(list.system);
        }
        list.transform.forEach(obj => {
          obj.entityStatus = EntityStatusEnum.Unchange;
          obj.isEditMode = false;
          obj.uniqueRowId = getUniqueId();
        });
        generateRowNumber(list.transform);
        sortByRowNumberDescending(list.transform);
      }

      return list;
    });
  }

  public updateModuleHeaderList(headerListModel: HeaderModel): Observable<any> {
    return this.moduleService.updateHeaderList(headerListModel).map((data) => { return true; });
  }

  private castModuleModelToModuleViewModel(moduleModel) {
    let item: ModuleViewModel = moduleModel;
    return item;
  }

  public getApiStepList(apiId: string): Observable<ApiStepViewModel[]> {
    return this.apiStepService.getApiStepList(apiId).map((data) => {
      let list: ApiStepViewModel[] = data;
      if (list) {
        sortByStepAscending(list);
        list.forEach(item => { this.castApiStepModelToApiStepViewModel(item); });
      }
      return list;
    });
  }

  public getApiByApiId(id: number): Observable<ApiWithState> {
    return this.apiService.getApiByApiId(id).map((data) => {
      let item: ApiWithState = data;
      return item;
    });
  }

  public insertApiStep(mediatorView: ApiStepViewModel, apiId: string): Observable<ApiStepViewModel> {
    let addApiStepModel: AddApiStepModel = mediatorView;
    return this.apiStepService.insertApiStep(apiId, addApiStepModel).map((data) => {
      let item: ApiStepViewModel = this.castApiStepModelToApiStepViewModel(data);
      return item;
    });
  }

  public updateApiStep(apiId: string, ApiStepView: UpdateApiStepModel): Observable<UpdateApiStepModel> {  
    let updateApiStep: UpdateApiStepModel = ApiStepView;
    return this.apiStepService.updateApiStep(apiId, updateApiStep).map((data) => {
      let item: ApiStepViewModel = this.castApiStepModelToApiStepViewModel(data);
      return item;
    });
  }

  public deleteApiStep(apiId: string, id: string): Observable<any> {
    return this.apiStepService.deleteApiStep(apiId, id).map((data) => { return true; });
  }

  private castApiStepModelToApiStepViewModel(mediatorModel) {
    let item: ApiStepViewModel = mediatorModel;
    return item;
  }

  public getApiRegexList(apiId: number): Observable<ApiRegexViewModel[]> {
    return this.apiRegexsService.getApiRegexList(apiId).map((data) => {
      let list: ApiRegexViewModel[] = data;
      if (list) {
        sortByRowNumberDescending(list);
        list.forEach(item => { this.castApiRegexModelToApiRegexViewModel(item); });
      }
      return list;
    });
  }

  public getApiRegex(id: string, apiId: number): Observable<ApiRegexViewModel> {
    return this.apiRegexsService.getApiRegexsById(id, apiId).map((data) => {
      let item: ApiRegexViewModel = this.castApiRegexModelToApiRegexViewModel(data);
      return item;
    });
  }

  public insertApiRegex(mediatorView: ApiRegexViewModel, apiId: number): Observable<ApiRegexViewModel> {
    let addApiRegexModel: AddApiRegexModel = mediatorView;
    return this.apiRegexsService.insertApiRegex(apiId, addApiRegexModel).map((data) => {
      let item: ApiRegexViewModel = this.castApiRegexModelToApiRegexViewModel(data);
      return item;
    });
  }

  public updateApiRegex(apiId: number, ApiRegexView: ApiRegexViewModel): Observable<ApiRegexViewModel> {
    let updateApiRegex: UpdateApiRegexModel = ApiRegexView;
    return this.apiRegexsService.updateApiRegex(apiId, updateApiRegex).map((data) => {
      let item: ApiRegexViewModel = this.castApiRegexModelToApiRegexViewModel(data);
      return item;
    });
  }

  public deleteApiRegex(apiId: number, id: string): Observable<any> {
    return this.apiRegexsService.deleteApiRegex(apiId, id).map((data) => { return true; });
  }

  private castApiRegexModelToApiRegexViewModel(mediatorModel) {
    let item: ApiRegexViewModel = mediatorModel;
    return item;
  }

  public getApiInputOutputTypeList(apiId: string): Observable<ApiInputOutputTypeViewModel[]> {
    return this.apiInputOutputTypeService.getApiInputOutputTypeList(apiId).map((data) => {
      let list: ApiInputOutputTypeViewModel[] = data;
      //if (list) {
      //  sortByRowNumberDescending(list);
      //  list.forEach(item => { this.castApiRegexModelToApiRegexViewModel(item); });
      //}
      return list;
    });
  }

  public insertApiInputOutputType(inputOutputTypeView: ApiInputOutputTypeViewModel, apiId: string): Observable<ApiInputOutputTypeViewModel> {
    let apiInputTypeModel: ApiInputOutputTypeModel = inputOutputTypeView;
    return this.apiInputOutputTypeService.insertApiInputOutputType(apiId, apiInputTypeModel).map((data) => {
      let item: ApiInputOutputTypeViewModel = this.castApiInputTypeModelToApiInputTypeViewModel(data);
      return item;
    });
  }

  public updateApiInputOutputType(apiId: string, apiInputOutputTypeView: ApiInputOutputTypeViewModel): Observable<ApiInputOutputTypeViewModel> {
    return this.apiInputOutputTypeService.updateApiInputType(apiId.toString(), apiInputOutputTypeView).map((data) => {
      let item: ApiInputOutputTypeViewModel = data;//this.castApiRegexModelToApiRegexViewModel(data);
      return item;
    });
  }

  public deleteApiInputOutputType(apiId: string, id: string): Observable<any> {
    return this.apiInputOutputTypeService.deleteApiInputType(apiId, id).map((data) => { return true; });
  }

  public getApiOutputTypeList(apiId: number): Observable<BusinessRuleInputOutputAssembly[]> {
    return this.apiInputOutputTypeService.getApiOutputTypeList(apiId).map((data) => {
      let list: BusinessRuleInputOutputAssembly[] = data;
      return list;
    });
  }

  private castApiInputTypeModelToApiInputTypeViewModel(inputTypeModel) {
    let item: ApiInputOutputTypeViewModel = inputTypeModel;
    return item;
  }


  public insertApiCacheItem(CacheItemView: ApiCacheItemViewModel, apiId: string): Observable<ApiCacheItemViewModel> {
    let apiInputTypeModel: ApiCacheItemModel = CacheItemView;
    return this.apiCacheItemService.insertApiCacheItem(apiId, apiInputTypeModel).map((data) => {
      let item: ApiCacheItemViewModel = data;
      return item;
    });
  }

  public updateApiCacheItem(apiId: string, apiCacheItemView: ApiCacheItemViewModel): Observable<ApiCacheItemViewModel> {
    return this.apiCacheItemService.updateApiCacheItem(apiId.toString(), apiCacheItemView).map((data) => {
      let item: ApiCacheItemViewModel = data;
      return item;
    });
  }

  public deleteApiCacheItem(apiId: string, id: string): Observable<any> {
    return this.apiCacheItemService.deleteApiCacheItem(apiId, id).map((data) => { return true; });
  }

  public getApiCacheItemList(apiId: string): Observable<ApiCacheItemViewModel[]> {
    return this.apiCacheItemService.getApiCacheItemList(apiId).map((data) => {
      let list: ApiCacheItemViewModel[] = data;
      return list;
    });
  }



  public getApiInputTypeForCacheItem(apiId: string): Observable<any> {
    return this.apiCacheItemService.getApiInpuListForCacheItem(apiId).map((data) => {
      return data;
    });
  }

  public getApiAppSettingList(moduleApiId: string): Observable<ApiAppSettingViewModel[]> {
    return this.apiService.getApiAppSettingList(moduleApiId).map((data) => {
      let list: ApiAppSettingViewModel[] = data;
      return list;
    });
  }

  public insertApiAppSetting(apiAppSettingView: ApiAppSettingViewModel, apiId: string): Observable<ApiAppSettingViewModel> {
    return this.apiService.insertApiAppSetting(apiId, apiAppSettingView).map((data) => {
      let item: ApiAppSettingViewModel = data; 
      return item;
    });
  }

  public deleteApiAppSetting(apiId: string, appSettingId: string): Observable<any> {
    return this.apiService.deleteApiAppSetting(apiId, appSettingId).map((data) => { return true; });
  }

  public downloadSwaggerFiles(): Observable<any> {
    return this.moduleService.downloadSwaggerFile().map((data) => {
      return data;
    });
  }

}

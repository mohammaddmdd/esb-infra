import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { SubscriptionService } from "./subscription.service";
import { SubscriptionViewModel } from "../../../shared/models/subscription/subscriptionView.model";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { SubscriptionApiModelViewModel } from "../../../shared/models/subscription/api/subscriptionApiModelView.model";
import { SubscriptionIpLimitatinViewModel } from "../../../shared/models/subscription/ipLimitation/subscriptionIpLimitatinView.model";
import { generateRowNumber, isListEmpty, sortByRowNumberDescending, getUniqueId, getNewGuid, isNullOrUndefined } from "../../../shared/common/utility";
import { UpdateSubscriptionIpLimitatinModel } from "../../../shared/models/subscription/ipLimitation/updateSubscriptionIpLimitatin.model";
import { ModifySubscriptionIpLimitationModel } from "../../../shared/models/subscription/ipLimitation/modifySubscriptionIpLimitation.model";
import { AddSubscriptionIpLimitationModel } from "../../../shared/models/subscription/ipLimitation/addSubscriptionIpLimitation.model";
import { SubscriptionAndModuleApiViewModel } from "../../../shared/models/subscription/api/subscriptionAndModuleApiView.model";
import { SubscriptionApiModel } from "../../../shared/models/subscription/api/subscriptionApi.model";
import { AddOrUpdateSubscriptionApiModel } from "../../../shared/models/subscription/api/addOrUpdateSubscriptionApi.model";
import { AddSubscriptionApiModel } from "../../../shared/models/subscription/api/addSubscriptionApi.model";
import { UpdateSubscriptionApiModel } from "../../../shared/models/subscription/api/updateSubscriptionApi.model";
import { SubscriptionModuleEndpointViewModel } from "../../../shared/models/subscription/subscriptionEndpoint/subscriptionModuleEndpointView.model";
import { SubscriptionEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/subscriptionEndpoint.model";
import { UpdateSubscriptionModuleEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/updateSubscriptionModuleEndpointModel";
import { UpdateSubscriptionEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/updateSubscriptionEndpoint.model";
import { AddSubscriptionEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/AddSubscriptionEndpointModel";
import { SubscriptionApiRuleViewModel } from "../../../shared/models/subscription/apiRule/subscriptionApiRuleView.model";
import { AddSubscriptionModel } from "../../../shared/models/subscription/addSubscription.model";
import { SubscriptionApiMasterInfoModel } from "../../../shared/models/subscription/apiRule/subscriptionApiMasterInfo.model";
import { UpdateSubscriptionApiRuleModel } from "../../../shared/models/subscription/apiRule/updateSubscriptionApiRule.model";
import { SubscriptionGroupRuleModel } from "../../../shared/models/subscription/subscriptionGroupRule.model";

@Injectable()
export class SubscriptionManagement {

  constructor(private subscripionService: SubscriptionService) { }

  public getSubscription(id: number): Observable<SubscriptionViewModel> {
    return this.subscripionService.getSubscription(id).map((data) => {
      let item: SubscriptionViewModel = data;
      item.isEditMode = false;
      item.entityStatus = EntityStatusEnum.Unchange;
      return item;
    });
  }

  public getSubscriptionApi(subscriptionApi: number): Observable<SubscriptionApiModelViewModel> {
    return this.subscripionService.getSubscriptionApi(subscriptionApi).map((data) => {
      let item: SubscriptionApiModelViewModel = data;
      return item;
    });
  }

  public getSubscriptionIpLimitationList(subscriptionId: number): Observable<SubscriptionIpLimitatinViewModel[]> {
    return this.subscripionService.getSubscriptionIpLimitationList(subscriptionId).map((data) => {
      let subscriptionApiList: SubscriptionIpLimitatinViewModel[] = data;
      if (!isListEmpty(subscriptionApiList)) {
        subscriptionApiList.forEach(item => {
          item.isEditMode = false;
          item.uniqueRowId = getUniqueId();
          item.entityStatus = EntityStatusEnum.Unchange;
        });
        generateRowNumber(subscriptionApiList);
        sortByRowNumberDescending(subscriptionApiList);
      }
      return subscriptionApiList;
    });
  }

  public updateSubscriptionIpLimitationList(subscriptionId: number, subscriptionIpLimitationList: SubscriptionIpLimitatinViewModel[]): Observable<any> {
    let updateSubscriptionList: UpdateSubscriptionIpLimitatinModel = new UpdateSubscriptionIpLimitatinModel();

    if (!isListEmpty(subscriptionIpLimitationList)) {
      subscriptionIpLimitationList.forEach(item => {
        if (item.entityStatus == EntityStatusEnum.Delete)
          updateSubscriptionList.deletedIpLimitationIds.push(item.subscriptionIpLimitationId);
        else if (item.entityStatus == EntityStatusEnum.Update) {
          let updateModel: ModifySubscriptionIpLimitationModel = new ModifySubscriptionIpLimitationModel();
          updateModel.fromIpAddress = item.fromIpAddress;
          updateModel.toIpAddress = item.toIpAddress;
          updateModel.subscriptionIpLimitationId = item.subscriptionIpLimitationId;
          updateSubscriptionList.modifiedIpLimitations.push(updateModel);
        }
        else if (item.entityStatus == EntityStatusEnum.Add) {
          let addModel: AddSubscriptionIpLimitationModel = new AddSubscriptionIpLimitationModel();
          addModel.fromIpAddress = item.fromIpAddress;
          addModel.toIpAddress = item.toIpAddress;
          updateSubscriptionList.addedIpLimitations.push(addModel);
        }
      });
    }
    return this.subscripionService.updateSubscriptionIpLimitationList(subscriptionId, updateSubscriptionList).map((data) => { return true; });
  }

  public getSubscriptionApiList(subscriptionId: number): Observable<SubscriptionAndModuleApiViewModel[]> {
    return this.subscripionService.getSubscriptionApiList(subscriptionId).map((data) => {
      let list: SubscriptionAndModuleApiViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.isChanged = false;
          item.wasNullOnInit = false;
          item.uniqueRowId = getUniqueId();
          if (item.subscriptionApi == null) {
            item.subscriptionApi = new SubscriptionApiModel();
            item.subscriptionApi.isActive = false;
            item.subscriptionApi.isRequestEncryptionMandatory = false;
            item.subscriptionApi.isResponseEncryptionMandatory = false;
            item.subscriptionApi.isResponseSignMandatory = false;
            item.subscriptionApi.port = null;
            item.wasNullOnInit = true;
          }
        });
        sortByRowNumberDescending(list);
        generateRowNumber(list);
      }
      return list;
    });
  }

  public updateSubscriptionApiList(subscriptionId: number, list: SubscriptionAndModuleApiViewModel[]): Observable<any> {
    let updateList: AddOrUpdateSubscriptionApiModel = new AddOrUpdateSubscriptionApiModel();
    if (!isListEmpty(list))
      list.forEach(item => {
        if (item.wasNullOnInit && item.isChanged) {
          let addModel: AddSubscriptionApiModel = new AddSubscriptionApiModel();
          addModel.isRequestEncryptionMandatory = item.subscriptionApi.isRequestEncryptionMandatory;
          addModel.isResponseEncryptionMandatory = item.subscriptionApi.isResponseEncryptionMandatory;
          addModel.isResponseSignMandatory = item.subscriptionApi.isResponseSignMandatory;
          addModel.port = item.subscriptionApi.port;
          addModel.moduleApiId = item.moduleApi.id;
          updateList.addSubscriptionApis.push(addModel);
        }
        if (!item.wasNullOnInit && item.isChanged) {
          let updateModel: UpdateSubscriptionApiModel = new UpdateSubscriptionApiModel();
          updateModel.isActive = item.subscriptionApi.isActive;
          updateModel.isRequestEncryptionMandatory = item.subscriptionApi.isRequestEncryptionMandatory;
          updateModel.isResponseEncryptionMandatory = item.subscriptionApi.isResponseEncryptionMandatory;
          updateModel.isResponseSignMandatory = item.subscriptionApi.isResponseSignMandatory;
          updateModel.port = item.subscriptionApi.port;
          updateModel.subscriptionApiId = item.subscriptionApi.subscriptionApiId;
          updateList.updateSubscriptionApis.push(updateModel);
        }
      });
    return this.subscripionService.updateSubscriptionApiList(subscriptionId, updateList).map((response) => { return true; });
  }

  public getSubscriptionEndpoint(id: number): Observable<SubscriptionModuleEndpointViewModel[]> {
    return this.subscripionService.getSubscriptionEndpointList(id).map((data) => {
      let list: SubscriptionModuleEndpointViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.isChanged = false;
          item.wasNullOnInit = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getNewGuid();
          if (item.subscriptionEndpoint == null) {
            item.subscriptionEndpoint = new SubscriptionEndpointModel();
            item.subscriptionEndpoint.isActive = false;
            item.subscriptionEndpoint.order = null;
            item.subscriptionEndpoint.weight = null;
            item.wasNullOnInit = true;
          }
        });
        generateRowNumber(list);
        sortByRowNumberDescending(list);
      }
      return list;
    });
  }

  public updateSubscriptionModuleEndpoint(subscriptionId: number, list: SubscriptionModuleEndpointViewModel[]): Observable<any> {
    let updateList: UpdateSubscriptionModuleEndpointModel = new UpdateSubscriptionModuleEndpointModel();
    updateList.addSubscriptionEndpoints = [];
    updateList.updateSubscriptionEndpoints = [];
    if (!isListEmpty(list)) {
      list.forEach(item => {
        if (item.wasNullOnInit && item.isChanged) {
          let addModel: AddSubscriptionEndpointModel = new AddSubscriptionEndpointModel();
          addModel.moduleEndpointId = item.moduleEndpoint.id;
          addModel.order = 1;
          addModel.weight = 1;
          updateList.addSubscriptionEndpoints.push(addModel);
        }
        if (!item.wasNullOnInit && item.isChanged) {
          let updateModel: UpdateSubscriptionEndpointModel = new UpdateSubscriptionEndpointModel();
          updateModel.subscriptionEndpointId = item.subscriptionEndpoint.subscriptionEndpointId;
          updateModel.isActive = item.subscriptionEndpoint.isActive;
          updateModel.order = item.subscriptionEndpoint.order;
          updateModel.weight = item.subscriptionEndpoint.weight;
          updateList.updateSubscriptionEndpoints.push(updateModel);
        }
      });
    }
    return this.subscripionService.updateSubscriptionModuleEndpoint(subscriptionId, updateList).map((data) => { return true; });
  }

  public getSubscriptionApiRuleList(subscriptionApiId: number): Observable<SubscriptionApiRuleViewModel[]> {
    return this.subscripionService.getSbscriptionApiList(subscriptionApiId).map((data) => {
      let list: SubscriptionApiRuleViewModel[] = data;
      if (!isListEmpty(list)) {
        list.forEach(item => {
          item.isEditMode = false;
          item.entityStatus = EntityStatusEnum.Unchange;
          item.uniqueRowId = getUniqueId();
          item.isUnlimited = isNullOrUndefined(item.callsCount);
        });
        generateRowNumber(list);
        sortByRowNumberDescending(list);
      }
      return list;
    });
  }

  public getSubscriptionList(): Observable<SubscriptionViewModel[]> {
    return this.subscripionService.getSbscriptionList().map((data) => {
      let list: SubscriptionViewModel[] = data;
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

  public updateSubscriptionApiRules(subscriptionApiId: number, list: SubscriptionApiRuleViewModel[]): Observable<any> {
    let updateList: UpdateSubscriptionApiRuleModel[] = list;
    return this.subscripionService.updateSubscriptionApiRules(subscriptionApiId, updateList).map((data) => { return true; });
  }

  public subscriptionApiRulesByDefault(clientId: number, list: string[]): Observable<any> {
    return this.subscripionService.subscriptionApiRulesByDefault(clientId, list).map((data) => { return true; });
  }

  public updateSubscription(subscriptionViewModel: SubscriptionViewModel): Observable<any> {
    return this.subscripionService.updateSubscriptionList(subscriptionViewModel).map((data) => { return true; });
  }

  public deleteSubscripttion(subscriptionId: number): Observable<any> {
    return this.subscripionService.deleteSubscription(subscriptionId).map((response) => {
      return true;
    });
  }

  public insertSubscription(subscriptionViewModel: SubscriptionViewModel): Observable<SubscriptionViewModel> {

    let addSubscriptionModel: AddSubscriptionModel = subscriptionViewModel;
    return this.subscripionService.insertSubscription(addSubscriptionModel)
      .map((response) => {
        let subscriptionViewModel: SubscriptionViewModel = response;
        if (subscriptionViewModel)
          subscriptionViewModel.isEditMode = false;
        return subscriptionViewModel;
      });
  }

  public getSubscriptionApiMasterInfo(subscriptionApiId: number): Observable<SubscriptionApiMasterInfoModel> {
    return this.subscripionService.getSubscriptionApiMasterInfo(subscriptionApiId).map((response) => {
      return response;
    });
  }

  public updateSubscriptionGroupRules(subscriptionId: number, list: SubscriptionApiRuleViewModel[], isOverride: boolean): Observable<any> {
    let updateList: UpdateSubscriptionApiRuleModel[] = list;
    let subscriptionGroupRuleModel: SubscriptionGroupRuleModel = new SubscriptionGroupRuleModel();
    subscriptionGroupRuleModel.isOverride = isOverride;
    subscriptionGroupRuleModel.updateSubscriptionApiRule = updateList;
    return this.subscripionService.updateSubscriptionGroupRules(subscriptionId, subscriptionGroupRuleModel).map((data) => { return true; });
  }

  public getSubscriptionApiModuleApiId(subApiId: number): Observable<number> {
    return this.subscripionService.getSubscriptionApiModuleApiId(subApiId).map((response) => {
      return response;
    });

  }

}

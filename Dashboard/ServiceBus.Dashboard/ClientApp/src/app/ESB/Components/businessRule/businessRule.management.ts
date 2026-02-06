import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortBrtMediatorByStepAscending, sortByIdDescending } from "../../../shared/common/utility";
import { BrtMediatorModel } from "../../../shared/models/businessRule/brtMediator/brtMediatorModel";
import { BrtMediatorViewModel } from "../../../shared/models/businessRule/brtMediator/brtMediatorView.model";
import { BrtPropModel } from "../../../shared/models/businessRule/brtProp/brtPropModel";
import { BrtPropViewModel } from "../../../shared/models/businessRule/brtProp/brtPropView.model";
import { BrtPropTypeModel } from "../../../shared/models/businessRule/brtPropType/brtPropTypeModel";
import { AddOrUpdateBusinessRuleTemplateModel } from "../../../shared/models/businessRuleTemplate/addOrUpdateBusinessRuleTemplate.model";
import { BusinessRuleTemplateViewModel } from "../../../shared/models/businessRuleTemplate/businessRuleTemplateView.model";
import { UpdateBusinessRuleTemplateModel } from "../../../shared/models/businessRuleTemplate/updateBusinessRuleTemplate.model";
import { BusinessRuleService } from "./businessRule.service";
import { BusinessRuleBaseModel } from "../../../shared/models/businessRule/br/businessRuleBaseModel";
import { BusinessRuleBaseViewModel } from "../../../shared/models/businessRule/br/businessRuleBaseView.model";
import { BusinessRuleModel } from "../../../shared/models/businessRule/br/businessRuleModel";
import { BrtPropOperatorViewModel } from "../../../shared/models/businessRule/brtPropOperator/brtPropOperatorView.model";
import { BrtPropTypeViewModel } from "../../../shared/models/businessRule/brtPropType/brtPropTypeView.model";
import { businessRuleItemModel } from "../../../shared/models/businessRule/br/businessRuleItemModel";
import { BrtPropTypeMapViewModel } from "../../../shared/models/businessRule/brtPropTypeMap/brtPropTypeMapView.model";
import { BrtPropTypeMapModel } from "../../../shared/models/businessRule/brtPropTypeMap/brtPropTypeMapModel";
import { BusinessRuleMapModel } from "../../../shared/models/businessRule/brMap/businessRuleMapModel";
import { BusinessRuleOutputModel } from "../../../shared/models/businessRule/br/businessRuleOutputModel";
import { BusinessRuleApiAndSubscriptionModel } from "../../../shared/models/businessRuleApiAndSubscription/businessRuleApiAndSubscription.model";
import { BusinessRuleMapExportModel } from "../../../shared/models/businessRule/brMap/businessRuleMapExportModel";

@Injectable()
export class BusinessRuleManagement {

  constructor(private businessRuleService: BusinessRuleService) {
  }

  //#region BusinessRuleTemplate

  public getBusinessRuleTemplateList(): Observable<BusinessRuleTemplateViewModel[]> {
    return this.businessRuleService.getBusinessRuleTemplateList().map((data) => {
      let list: BusinessRuleTemplateViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(item); });
      }
      return list;
    });
  }

  public getBusinessRuleTemplateListIsActive(isActive: boolean): Observable<BusinessRuleTemplateViewModel[]> {
    return this.businessRuleService.getBusinessRuleTemplateListIsActive(isActive).map((data) => {
      let list: BusinessRuleTemplateViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(item); });
      }
      return list;
    });
  }

  public getBusinessRuleTemplate(id: string): Observable<BusinessRuleTemplateViewModel> {
    return this.businessRuleService.getBusinessRuleTemplate(id).map((data) => {
      let item: BusinessRuleTemplateViewModel = this.castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(data);
      return item;
    });
  }

  public insertBusinessRuleTemplate(businessRuleTemplateView: BusinessRuleTemplateViewModel): Observable<BusinessRuleTemplateViewModel> {
    let addBusinessRuleTemplateModel: AddOrUpdateBusinessRuleTemplateModel = businessRuleTemplateView;
    return this.businessRuleService.insertBusinessRuleTemplate(addBusinessRuleTemplateModel).map((data) => {
      let item: BusinessRuleTemplateViewModel = this.castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(data);
      return item;
    });
  }

  public updateBusinessRuleTemplate(businessRuleTemplateView: BusinessRuleTemplateViewModel): Observable<BusinessRuleTemplateViewModel> {
    let updateBusinessRuleTemplate: UpdateBusinessRuleTemplateModel = businessRuleTemplateView;
    return this.businessRuleService.updateBusinessRuleTemplate(updateBusinessRuleTemplate).map((data) => {
      let item: BusinessRuleTemplateViewModel = this.castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(data);
      return item;
    });
  }

  public deleteBusinessRuleTemplate(id: string): Observable<any> {
    return this.businessRuleService.deleteBusinessRuleTemplate(id).map((data) => { return true; });
  }

  private castBusinessRuleTemplateModelToBusinessRuleTemplateViewModel(businessRuleTemplateModel) {
    let item: BusinessRuleTemplateViewModel = businessRuleTemplateModel;
    return item;
  }

  //#endregion

  //#region BusinessRuleMediator

  public getBrtMediatorList(brtId: string): Observable<BrtMediatorViewModel[]> {
    return this.businessRuleService.getBrtMediatorList(brtId).map((data) => {
      let list: BrtMediatorViewModel[] = data;
      if (list) {
        sortBrtMediatorByStepAscending(list);
      }
      return list;
    });
  }

  public insertBrtMediator(brtId: string, brtMediatorViewModel: BrtMediatorViewModel): Observable<BrtMediatorViewModel> {
    let brtMediatorModel: BrtMediatorModel = brtMediatorViewModel;
    return this.businessRuleService.insertBrtMediator(brtId, brtMediatorModel).map((data) => {
      let item: BrtMediatorViewModel = data;
      return item;
    });
  }

  public updateBrtMediator(brtId: string, brtMediatorViewModel: BrtMediatorViewModel): Observable<BrtMediatorViewModel> {
    let brtMediatorModel: BrtMediatorModel = brtMediatorViewModel;
    return this.businessRuleService.updateBrtMediator(brtId, brtMediatorModel).map((data) => {
      let item: BrtMediatorViewModel = data;
      return item;
    });
  }

  public deleteBrtMediator(brtMediatorId: string): Observable<any> {
    return this.businessRuleService.deleteBrtMediator(brtMediatorId).map((data) => { return true; });
  }

  public castBrtMediatorModelToBrtMediatorViewModel(mediatorModel) {
    let item: BrtMediatorViewModel = mediatorModel;
    return item;
  }

  //#endregion

  //#region BusinessRuleProp

  public getBrtPropList(brtId: string): Observable<BrtPropViewModel[]> {
    return this.businessRuleService.getBrtPropList(brtId).map((data) => {
      let list: BrtPropViewModel[] = data;
      return list;
    });
  }

  public insertBrtProp(brtId: string, brtPropViewModel: BrtPropViewModel): Observable<BrtPropViewModel> {
    let brtPropModel: BrtPropModel = brtPropViewModel;
    return this.businessRuleService.insertBrtProp(brtId, brtPropModel).map((data) => {
      let item: BrtPropViewModel = data;
      return item;
    });
  }

  public updateBrtProp(brtId: string, brtPropViewModel: BrtPropViewModel): Observable<BrtPropViewModel> {
    let brtPropModel: BrtPropModel = brtPropViewModel;
    return this.businessRuleService.updateBrtProp(brtId, brtPropModel).map((data) => {
      let item: BrtPropViewModel = data;
      return item;
    });
  }

  public deleteBrtProp(brtProprId: string): Observable<any> {
    return this.businessRuleService.deleteBrtProp(brtProprId).map((data) => { return true; });
  }

  //#endregion

  //#region BusinessRuleOperator

  public getBrtPropOperatorList(): Observable<BrtPropOperatorViewModel[]> {
    return this.businessRuleService.getBrtPropOperatorList().map((data) => {
      let list: BrtPropOperatorViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
      }
      return list;
    });
  }

  public getBrtPropOperator(id: string): Observable<BrtPropOperatorViewModel> {
    return this.businessRuleService.getBrtPropOperator(id).map((data) => {
      return data;
    });
  }

  public insertBrtPropOperator(businessRuleTemplateView: BrtPropOperatorViewModel): Observable<BrtPropOperatorViewModel> {
    let addBrtPropOperatorModel: BrtPropOperatorViewModel = businessRuleTemplateView;
    return this.businessRuleService.insertBrtPropOperator(addBrtPropOperatorModel).map((data) => {
      let item: BrtPropOperatorViewModel = data;
      return item;
    });
  }

  public updateBrtPropOperator(businessRuleTemplateView: BrtPropOperatorViewModel): Observable<BrtPropOperatorViewModel> {
    let updateBrtPropOperator: BrtPropOperatorViewModel = businessRuleTemplateView;
    return this.businessRuleService.updateBrtPropOperator(updateBrtPropOperator).map((data) => {
      let item: BrtPropOperatorViewModel = data;
      return item;
    });
  }

  //#endregion

  //#region BusineeRulePropType

  public getBrtPropTypeMapList(brtId: string): Observable<BrtPropTypeMapViewModel[]> {
    return this.businessRuleService.getBrtPropTypeMapList(brtId).map((data) => {
      let list: BrtPropTypeMapViewModel[] = data;
      return list;
    });
  }

  public insertBrtPropTypeMap(brtId: string, brtPropTypeMapViewModel: BrtPropTypeMapViewModel): Observable<BrtPropTypeMapViewModel> {
    let brtPropTypeMapModel: BrtPropTypeMapModel = brtPropTypeMapViewModel;
    return this.businessRuleService.insertBrtPropTypeMap(brtId, brtPropTypeMapModel).map((data) => {
      let item: BrtPropViewModel = data;
      return item;
    });
  }

  public updateBrtPropTypeMap(brtId: string, brtPropTypeMapViewModel: BrtPropTypeMapViewModel): Observable<BrtPropTypeMapViewModel> {
    let brtPropTypeMapModel: BrtPropTypeMapModel = brtPropTypeMapViewModel;
    return this.businessRuleService.updateBrtPropTypeMap(brtId, brtPropTypeMapModel).map((data) => {
      let item: BrtPropTypeMapViewModel = data;
      return item;
    });
  }

  public deleteBrtPropTypeMap(brtPropTypeMapId: string): Observable<any> {
    return this.businessRuleService.deleteBrtPropTypeMap(brtPropTypeMapId).map((data) => { return true; });
  }

  //#endregion

  //#region BusinessRulePropOperator

  public deleteBrtPropOperator(id: string): Observable<any> {
    return this.businessRuleService.deleteBrtPropOperator(id).map((data) => { return true; });
  }

  public getBrtPropTypeList(): Observable<BrtPropTypeViewModel[]> {
    return this.businessRuleService.getBrtPropTypeList().map((data) => {
      let list: BrtPropTypeViewModel[] = data;
      return list;
    });
  }

  public insertBrtPropType(brtPropTypeViewModel: BrtPropTypeViewModel): Observable<BrtPropTypeViewModel> {
    let brtPropTypeModel: BrtPropTypeModel = brtPropTypeViewModel;
    return this.businessRuleService.insertBrtPropType(brtPropTypeModel).map((data) => {
      let item: BrtPropTypeViewModel = data;
      return item;
    });
  }

  public updateBrtPropType(brtPropTypeViewModel: BrtPropTypeViewModel): Observable<BrtPropTypeViewModel> {
    let brtPropTypeModel: BrtPropTypeModel = brtPropTypeViewModel;
    return this.businessRuleService.updateBrtPropType(brtPropTypeModel).map((data) => {
      let item: BrtPropTypeViewModel = data;
      return item;
    });
  }

  public deleteBrtPropType(brtPropTypeId: string): Observable<any> {
    return this.businessRuleService.deleteBrtPropType(brtPropTypeId).map((data) => { return true; });
  }

  //#endregion

  //#region BusinessRule

  public getBusinessRules(moduleApiId: number, subscriptionApiId: number, businessRuleId: string): Observable<BusinessRuleBaseViewModel[]> {
    return this.businessRuleService.getBusinessRules(moduleApiId, subscriptionApiId, businessRuleId).map((data) => {
      let list: BusinessRuleBaseViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
      }
      return list;
    });
  }

  public insertBusinessRule(businessRuleBaseModel: BusinessRuleBaseModel): Observable<boolean> {
    return this.businessRuleService.insertBusinessRule(businessRuleBaseModel).map((data) => {
      return data;
    });
  }

  public updateBusinessRule(businessRuleBaseModel: BusinessRuleBaseModel): Observable<boolean> {
    return this.businessRuleService.updateBusinessRule(businessRuleBaseModel).map((data) => {
      return data;
    });
  }

  public deleteBusinessRule(businessRuleId: string): Observable<boolean> {
    return this.businessRuleService.deleteBusinessRule(businessRuleId).map((data) => {
      return data;
    });
  }

  //#endregion

  //#region BusinessRuleItem  

  public getBusinessRuleItems(businessRuleId: string): Observable<any> {
    return this.businessRuleService.getBusinessRuleItems(businessRuleId).map((data) => {
      return data;
    });
  }

  public insertOrUpdateBusinessRuleItem(businessRuleItem: businessRuleItemModel): Observable<boolean> {
    return this.businessRuleService.insertOrUpdateBusinessRuleItem(businessRuleItem).map((data) => {
      return data;
    });
  }

  public deleteBusinessRuleItem(businessRuleItemId: string, businessRuleId: string): Observable<boolean> {
    return this.businessRuleService.deleteBusinessRuleItem(businessRuleItemId, businessRuleId).map((data) => {
      return data;
    });
  }

  //#endregion

  //#region BusinessRuleMapWithRule

  public  getBusinessRuleMapsWithRule(moduleApiId: number, subscriptionApiId: number): Observable<BusinessRuleBaseViewModel[]> {
    return this.businessRuleService.getBusinessRuleMapsWithRule(moduleApiId, subscriptionApiId).map((data) => {
      let list: BusinessRuleBaseViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
      }
      return list;
    });
  }

  public insertBusinessRuleMapWithRule(businessRuleMapModel: BusinessRuleMapModel): Observable<boolean> {
    return this.businessRuleService.insertBusinessRuleMapWithRule(businessRuleMapModel).map((data) => {
      return data;
    });
  }

  public updateBusinessRuleMapWithRule(businessRuleMapModel: BusinessRuleMapModel): Observable<boolean> {
    return this.businessRuleService.updateBusinessRuleMapWithRule(businessRuleMapModel).map((data) => {
      return data;
    });
  }
  
  //#endregion

  //#region BusinessRuleMap

  public  deleteBusinessRuleMap(businessRuleMapId: string): Observable<boolean> {
    return this.businessRuleService.deleteBusinessRuleMap(businessRuleMapId).map((data) => {
      return data;
    });
  }

  exportRuleMapFile(model: BusinessRuleMapExportModel) {
    return this.businessRuleService.exportBusinessRuleMapFile(model).map((data) => {
      return data;
    });
  }

  exportRuleMapString(model: BusinessRuleMapExportModel) {
    return this.businessRuleService.exportBusinessRuleMapString(model).map((data) => {
      return data;
    });
  }

  importRuleMapFromFile(content: string, moduleApiId: string, subscriptionApiId: string) {
    return this.businessRuleService.importBusinessRuleMapFromFile(content, moduleApiId, subscriptionApiId).map((data) => {
      return data;
    });
  }

  importRuleMapFromString(content: string, moduleApiId: string, subscriptionApiId: string) {
    return this.businessRuleService.importBusinessRuleMapFromString(content, moduleApiId, subscriptionApiId).map((data) => {
      return data;
    });
  }

  //#endregion

  //#region BusinessRuleOutput

  

  public  getBusinessRuleOutputByBrId(brId: string): Observable<BusinessRuleOutputModel> {
    return this.businessRuleService.getBusinessRuleOutputByBrId(brId).map((data) => {
      return data;
    });
  }

  public  insertOrUpdateBusinessRuleOutput(brOutput: BusinessRuleOutputModel): Observable<boolean> {
    return this.businessRuleService.insertOrUpdateBusinessRuleOutput(brOutput).map((data) => {
      return data;
    });
  }

  //#endregion

  public getBusinessRuleMaps(businessRuleTemplateId: number): Observable<BusinessRuleApiAndSubscriptionModel[]> {
    return this.businessRuleService.getBusinessRuleMaps(businessRuleTemplateId).map((data) => {
      let list: BusinessRuleApiAndSubscriptionModel[] = data;
      return list;
    });
  }

}

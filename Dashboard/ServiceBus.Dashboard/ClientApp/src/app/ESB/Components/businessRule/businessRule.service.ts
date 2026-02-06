import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortBrtMediatorByStepAscending, decodeUtf8 } from "../../../shared/common/utility";
import { BusinessRuleModel } from "../../../shared/models/businessRule/br/businessRuleModel";
import { BrtMediatorModel } from "../../../shared/models/businessRule/brtMediator/brtMediatorModel";
import { BrtPropModel } from "../../../shared/models/businessRule/brtProp/brtPropModel";
import { BrtPropOperatorModel } from "../../../shared/models/businessRule/brtPropOperator/brtPropOperatorModel";
import { BrtPropTypeModel } from "../../../shared/models/businessRule/brtPropType/brtPropTypeModel";
import { AddOrUpdateBusinessRuleTemplateModel } from "../../../shared/models/businessRuleTemplate/addOrUpdateBusinessRuleTemplate.model";
import { BusinessRuleTemplateModel } from "../../../shared/models/businessRuleTemplate/businessRuleTemplate.model";
import { UpdateBusinessRuleTemplateModel } from "../../../shared/models/businessRuleTemplate/updateBusinessRuleTemplate.model";
import { BaseService } from "../../../shared/services/base.service";
import { BusinessRuleBaseModel } from "../../../shared/models/businessRule/br/businessRuleBaseModel";
import { businessRuleItemModel } from "../../../shared/models/businessRule/br/businessRuleItemModel";
import { BrtPropTypeMapModel } from "../../../shared/models/businessRule/brtPropTypeMap/brtPropTypeMapModel";
import { BusinessRuleMapModel } from "../../../shared/models/businessRule/brMap/businessRuleMapModel";
import { BusinessRuleOutputModel } from "../../../shared/models/businessRule/br/businessRuleOutputModel";
import { BusinessRuleMapExportModel } from "../../../shared/models/businessRule/brMap/businessRuleMapExportModel";

@Injectable()
export class BusinessRuleService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  //#region Template

  public getBusinessRuleTemplateList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates')
      .map((response: any) => {
        const data: BusinessRuleTemplateModel[] = response;
        return data;
      });
  }

  public getBusinessRuleTemplateListIsActive(isActive: boolean): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates/' + isActive)
      .map((response: any) => {
        const data: BusinessRuleTemplateModel[] = response;
        return data;
      });
  }

  public getBusinessRuleTemplate(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates' + id)
      .map((response: any) => {
        const data: BusinessRuleTemplateModel = response;
        return data;
      });
  }

  public insertBusinessRuleTemplate(businessRuleTemplateModel: AddOrUpdateBusinessRuleTemplateModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates', businessRuleTemplateModel)
      .map((response: any) => {
        const data: BusinessRuleTemplateModel = response;
        return data;
      }
      );
  }

  public updateBusinessRuleTemplate(businessRuleTemplateModel: UpdateBusinessRuleTemplateModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates', businessRuleTemplateModel)
      .map((response: any) => {
        const data: BusinessRuleTemplateModel = response;
        return data;
      }
      );
  }

  public deleteBusinessRuleTemplate(businessRuleTemplateId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates/' + businessRuleTemplateId)
  }

  exportBrtFile(brtId: string) {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates/' + brtId + '/ExportBrtFile')
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
        ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }



  importBrtFile(files, dublicate) {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);

    formData.append('dublicate', JSON.stringify(dublicate));
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/Templates/ImportBrtFile', formData)
      .map((response: any) => {
        const data: boolean = response;
        return data;
      });
  }

  //#endregion

  //#region Mediator

  public getBrtMediatorList(brtId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Mediators/' + brtId)
      .map((response: any) => {
        const data: BrtMediatorModel[] = response;
        sortBrtMediatorByStepAscending(data);
        return data;
      });
  }

  public insertBrtMediator(brtId: string, brtMediatorModel: BrtMediatorModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/Mediators/' + brtId, brtMediatorModel)
      .map((response: any) => {
        const data: BrtMediatorModel = response;
        return data;
      }
      );
  }

  public updateBrtMediator(brtId: string, brtMediatorModel: BrtMediatorModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/Mediators/' + brtId, brtMediatorModel)
      .map((response: any) => {
        const data: BrtMediatorModel = response;
        return data;
      }
      );
  }

  public deleteBrtMediator(brtMediatorId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/Mediators/' + brtMediatorId);
  }

  //#endregion

  //#region props
  public getBrtPropList(brtId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Props/' + brtId)
      .map((response: any) => {
        const data: BrtPropModel[] = response;
        return data;
      });
  }

  public insertBrtProp(brtId: string, brtPropModel: BrtPropModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/Props/' + brtId, brtPropModel)
      .map((response: any) => {
        const data: BrtPropModel = response;
        return data;
      }
      );
  }

  public updateBrtProp(brtId: string, brtPropModel: BrtPropModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/Props/' + brtId, brtPropModel)
      .map((response: any) => {
        const data: BrtPropModel = response;
        return data;
      }
      );
  }

  public deleteBrtProp(brtPropId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/Props/' + brtPropId);
  }

  //#endregion

  //#region propOperator

  public getBrtPropOperatorList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/PropOperators')
      .map((response: any) => {
        const data: BrtPropOperatorModel[] = response;
        return data;
      });
  }

  public getBrtPropOperator(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/PropOperators' + id)
      .map((response: any) => {
        const data: BrtPropOperatorModel = response;
        return data;
      });
  }

  public insertBrtPropOperator(brtPropOperatorModel: BrtPropOperatorModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/PropOperators', brtPropOperatorModel)
      .map((response: any) => {
        const data: BrtPropOperatorModel = response;
        return data;
      });
  }

  public updateBrtPropOperator(brtPropOperatorModel: BrtPropOperatorModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/PropOperators', brtPropOperatorModel)
      .map((response: any) => {
        const data: BrtPropOperatorModel = response;
        return data;
      });
  }

  public deleteBrtPropOperator(businessRuleTemplateId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/PropOperators/' + businessRuleTemplateId)
  }

  //#endregion

  //#region propType

  public getBrtPropTypeList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypes')
      .map((response: any) => {
        const data: BrtPropTypeModel[] = response;
        return data;
      });
  }

  public insertBrtPropType(brtPropTypeModel: BrtPropTypeModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypes', brtPropTypeModel)
      .map((response: any) => {
        const data: BrtPropTypeModel = response;
        return data;
      });
  }

  public updateBrtPropType(brtPropTypeModel: BrtPropTypeModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypes', brtPropTypeModel)
      .map((response: any) => {
        const data: BrtPropTypeModel = response;
        return data;
      }
      );
  }

  public deleteBrtPropType(brtPropTypeId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypes/' + brtPropTypeId);
  }

  //#endregion

  //#region propTypeMap

  public getBrtPropTypeMapList(brtId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypeMaps/' + brtId)
      .map((response: any) => {
        const data: BrtPropTypeMapModel[] = response;
        return data;
      });
  }

  public insertBrtPropTypeMap(brtId: string, brtPropTypeMapModel: BrtPropTypeMapModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypeMaps/' + brtId, brtPropTypeMapModel)
      .map((response: any) => {
        const data: BrtPropTypeMapModel = response;
        return data;
      }
      );
  }

  public updateBrtPropTypeMap(brtId: string, brtPropTypeMapModel: BrtPropTypeMapModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypeMaps/' + brtId, brtPropTypeMapModel)
      .map((response: any) => {
        const data: BrtPropTypeMapModel = response;
        return data;
      }
      );
  }

  public deleteBrtPropTypeMap(brtPropTypeMapId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/PropTypeMaps/' + brtPropTypeMapId);
  }

  //#endregion

  //#region rule

  public getBusinessRules(moduleApiId: number, subscriptionApiId: number, businessRuleId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/Rules/' + moduleApiId + '/' + subscriptionApiId + '/' + businessRuleId);
  }

  public insertBusinessRule(businessRuleBaseModel: BusinessRuleBaseModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/InsertRule', businessRuleBaseModel);
  }

  public updateBusinessRule(businessRuleBaseModel: BusinessRuleBaseModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/updateRule', businessRuleBaseModel);
  }

  public deleteBusinessRule(businessRuleId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/DeleteRule/' + businessRuleId);
  }

  //#endregion

  //#region ruleItem

  public getBusinessRuleItems(businessRuleId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/BusinessRuleItems/' + businessRuleId);
  }
  insertOrUpdateBusinessRuleItem(businessRuleItem: businessRuleItemModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/InsertOrUpdateItem/', businessRuleItem);
  }
  public deleteBusinessRuleItem(businessRuleItemId: string, businessRuleId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/DeleteRuleItem/' + businessRuleItemId + '/' + businessRuleId);
  }

  //#endregion


  //#region ruleMapWithRule

  public getBusinessRuleMapsWithRule(moduleApiId: number, subscriptionApiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMapsWithRule/' + moduleApiId + '/' + subscriptionApiId);
  }

  public insertBusinessRuleMapWithRule(businessRuleMapModel: BusinessRuleMapModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/InsertRuleMapWithRule', businessRuleMapModel);
  }

  public updateBusinessRuleMapWithRule(businessRuleMapModel: BusinessRuleMapModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/UpdateRuleMapWithRule', businessRuleMapModel);
  }


  //#endregion

  //#region RuleMap

  public deleteBusinessRuleMap(businessRuleMapId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/BusinessRules/DeleteRuleMap/' + businessRuleMapId);
  }

  public exportBusinessRuleMapFile(model: BusinessRuleMapExportModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMaps/ExportRuleMapFile', model)
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
        ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  public exportBusinessRuleMapString(model: BusinessRuleMapExportModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMaps/ExportRuleMapString', model)
      .map((response: any) =>
          response
          )
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }


  public importBusinessRuleMapFromFile(files: string, moduleApiId: string, subscriptionApiId): Observable<any> {

    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    formData.append('moduleApiId', moduleApiId);
    formData.append('subscriptionApiId', subscriptionApiId);

    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMaps/ImportRuleMapFromFile', formData);

  }

  public importBusinessRuleMapFromString(content: string, moduleApiId: string, subscriptionApiId): Observable<any> {

    var model =  
    {
      Content : content,
      ModuleApiId : moduleApiId,
      SubscriptionApiId : subscriptionApiId
    };
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMaps/ImportRuleMapFromString', model);

  }


  //#endregion

  //#region BusinessRuleOutput


  public getBusinessRuleOutputByBrId(brId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleOutput/' + brId);
  }

  public insertOrUpdateBusinessRuleOutput(brOutput: BusinessRuleOutputModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/BusinessRules/InsertOrUpdateRuleOutput', brOutput);
  }

  //#endregion

  public getBusinessRuleMaps(businessRuleTemplateId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/BusinessRules/RuleMaps/' + businessRuleTemplateId);
  }

}


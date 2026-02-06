import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { CreateSubscriptionApiPriceModel } from "../../../shared/models/invoice/createSubscriptionApiPrice.model";
import { SubscriptionApiPriceModel } from "../../../shared/models/invoice/subscriptionApiPrice.model";
import { AddSubscriptionModel } from "../../../shared/models/subscription/addSubscription.model";
import { AddOrUpdateSubscriptionApiModel } from "../../../shared/models/subscription/api/addOrUpdateSubscriptionApi.model";
import { SubscriptionAndModuleApiModel } from "../../../shared/models/subscription/api/subscriptionAndModuleApi.model";
import { SubscriptionApiModel } from "../../../shared/models/subscription/api/subscriptionApi.model";
import { SubscriptionApiModuleInfoModel } from "../../../shared/models/subscription/api/subscriptionApiModuleInfo.model";
import { SubscriptionApiMasterInfoModel } from "../../../shared/models/subscription/apiRule/subscriptionApiMasterInfo.model";
import { SubscriptionApiRuleModel } from "../../../shared/models/subscription/apiRule/subscriptionApiRule.model";
import { UpdateSubscriptionApiRuleModel } from "../../../shared/models/subscription/apiRule/updateSubscriptionApiRule.model";
import { SubscriptionIpLimitatinModel } from "../../../shared/models/subscription/ipLimitation/subscriptionIpLimitatin.model";
import { UpdateSubscriptionIpLimitatinModel } from "../../../shared/models/subscription/ipLimitation/updateSubscriptionIpLimitatin.model";
import { SubscriptionModel } from "../../../shared/models/subscription/subscription.model";
import { SubscriptionModuleEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/subscriptionModuleEndpoint.model";
import { UpdateSubscriptionModuleEndpointModel } from "../../../shared/models/subscription/subscriptionEndpoint/updateSubscriptionModuleEndpointModel";
import { SubscriptionGroupRuleModel } from "../../../shared/models/subscription/subscriptionGroupRule.model";
import { UpdateSubscriptionModel } from "../../../shared/models/subscription/updateSubscription.model";
import { BaseService } from "../../../shared/services/base.service";

@Injectable()
export class SubscriptionService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getSubscription(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions/' + id)
      .map((response: any) => {
        const data: SubscriptionModel = response;
        return data;
      });
  }

  public getSubscriptionApi(subscriptionApiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + subscriptionApiId)
      .map((response: any) => {
        const data: SubscriptionApiModel = response;
        return data;
      });
  }

  public getSubscriptionIpLimitationList(subscriptionId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/IpLimitation')
      .map((response: any) => {
        const data: SubscriptionIpLimitatinModel[] = response;
        return data;
      });
  }

  public updateSubscriptionIpLimitationList(subscriptionId: number, updateSubscriptionModel: UpdateSubscriptionIpLimitatinModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/IpLimitation', updateSubscriptionModel)
      .map((response: any) => {
        return true;
      });
  }

  public getSubscriptionApiList(subscriptionId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/apis')
      .map((response: any) => {
        const data: SubscriptionAndModuleApiModel[] = response;
        return data;
      });
  }

  public getSubscriptionEndpointList(subscriptionId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/endpoints')
      .map((response: any) => {
        const data: SubscriptionModuleEndpointModel[] = response;
        return data;
      });
  }

  public getSubscriptionApis(subscriptionId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApis?subscriptionId=' + subscriptionId)
      .map((response: any) => {
        const data: SubscriptionApiModuleInfoModel[] = response;
        return data;
      });
  }

  getSubscriptions(clientId: number): Observable<SubscriptionModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions?clientId=' + clientId)
      .map((response: any) => {
        const data: SubscriptionModel[] = response;
        return data;
      });
  }


  getSubscriptionApiPrices(subscriptionApiId: number | null): Observable<SubscriptionApiPriceModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApiPrices?subscriptionApiId=' + subscriptionApiId)
      .map((response: any) => {
        const data: SubscriptionApiPriceModel[] = response;
        return data;
      });

  }

  createSubscriptionApiPrice(model: CreateSubscriptionApiPriceModel): Observable<SubscriptionApiPriceModel | null> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/SubscriptionApiPrices', model)
      .map((response: any) => {
        const data: SubscriptionApiPriceModel = response;
        return data;
      });
  }

  deleteSubscriptionApiPrice(subscriptionApiPriceId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/SubscriptionApiPrices/' + subscriptionApiPriceId);
  }

  public updateSubscriptionApiList(subscriptionId: number, list: AddOrUpdateSubscriptionApiModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/apis', list)
      .map((response: any) => { return true; });
  }

  public getSbscriptionApiList(subscriptionApiId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + subscriptionApiId + '/SubscriptionApiRules')
      .map((response: any) => {
        const data: SubscriptionApiRuleModel[] = response;
        return data;
      });
  }

  public getSbscriptionList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Subscriptions')
      .map((response: any) => {
        const data: SubscriptionModel[] = response;
        return data;
      });
  }

  public updateSubscriptionApiRules(subscriptionApiId: number, list: UpdateSubscriptionApiRuleModel[]): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + subscriptionApiId + '/SubscriptionApiRules', list)
      .map((response: any) => { return true; });
  }

  public subscriptionApiRulesByDefault(clientId: number, list: string[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + clientId +'/SubscriptionApiRulesByDefault', list)
      .map((response: any) => { return true; });
  }

  public updateSubscriptionList(updateSubscriptionModel: UpdateSubscriptionModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Subscriptions', updateSubscriptionModel)
      .map((response: any) => { return true; });
  }

  deleteSubscription(subscriptionId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId);
  }

  public insertSubscription(addSubscriptionModel: AddSubscriptionModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Subscriptions', addSubscriptionModel)
      .map((response: any) => {
        const data: SubscriptionModel = response;
        return data;
      }
      );
  }

  public updateSubscriptionModuleEndpoint(subscriptionId: number, updateModel: UpdateSubscriptionModuleEndpointModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/endpoints', updateModel)
      .map((response: any) => { return true; });
  }

  public getSubscriptionApiMasterInfo(subscriptionApiId: number): Observable<SubscriptionApiMasterInfoModel> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + subscriptionApiId + '/masterInfo')
      .map((response: any) => {
        const data: SubscriptionApiMasterInfoModel = response;
        return data;
      });
  }

  public updateSubscriptionGroupRules(subscriptionId: number, subscriptionGroupRuleModel: SubscriptionGroupRuleModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/Subscriptions/' + subscriptionId + '/SubscriptionGroupRules', subscriptionGroupRuleModel)
      .map((response: any) => {
        return true;
      });
  }

  public getSubscriptionApiModuleApiId(subApiId:number): Observable<any>
  {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/SubscriptionApis/' + subApiId+'/moduleApiId');
  }
}

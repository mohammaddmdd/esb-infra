import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { Observable } from "rxjs";
import { EventBusTopicModel } from "../../../shared/models/eventBusTopic/eventBusTopic.model";
import { UpdateEventBusTopicModel } from "../../../shared/models/eventBusTopic/updateEventBusTopic.model";
import { EventBusTopicModuleApiModel } from "../../../shared/models/eventBusTopicModuleApi/eventBusTopicModuleApi.model";
import { UpdateEventBusTopicModuleApiModel } from "../../../shared/models/eventBusTopicModuleApi/updateEventBusTopicModuleApi.model";

@Injectable()
export class EventBusTopicService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getEventBusTopic(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/EventBusTopics/' + id)
      .map((response: any) => {
        const data: EventBusTopicModel = response;
        return data;
      });
  }

  getEventBusTopics(): Observable<EventBusTopicModel[] | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/EventBusTopics')
      .map((response: any) => {
        const data: EventBusTopicModel[] = response;
        return data;
      });
  }


  public getEventBusTopicList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/EventBusTopics') 
      .map((response: any) => {
        const data: EventBusTopicModel[] = response;
        return data;
      });
  }

  public getEventBusTopicModuleApisList(eventBusTopicId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/EventBusTopics/EventBusTopicModuleApi/'+ eventBusTopicId +'/EventBusTopic')
      .map((response: any) => {
        const data: EventBusTopicModuleApiModel[] = response;
        return data;
      });
  }


  public updateEventBusTopic(updateEventBusTopicModel: UpdateEventBusTopicModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/EventBusTopics', updateEventBusTopicModel)
      .map((response: any) => { return true; });
  }

  public updateEventBusTopicModuleApi(updateEventBusTopicModuleApiModel: UpdateEventBusTopicModuleApiModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/EventBusTopics/EventBusTopicModuleApi/', updateEventBusTopicModuleApiModel)
      .map((response: any) => { return true; });
  }


  deleteEventBusTopic(eventBusTopicId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/EventBusTopics/' + eventBusTopicId);
  }


  deleteEventBusTopicModuleApi(eventBusTopicModuleApiId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/EventBusTopics/EventBusTopicModuleApi/' + eventBusTopicModuleApiId);
  }

  public insertEventBusTopic(eventBusTopicModel: EventBusTopicModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/EventBusTopics', eventBusTopicModel)
      .map((response: any) => {
        const data: EventBusTopicModel = response;
        return data;
      }
      );
  }

  public insertEventBusTopicModuleApi(eventBusTopicModuleApiModel: EventBusTopicModuleApiModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/EventBusTopics/EventBusTopicModuleApi', eventBusTopicModuleApiModel)
      .map((response: any) => {
        const data: EventBusTopicModuleApiModel = response;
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

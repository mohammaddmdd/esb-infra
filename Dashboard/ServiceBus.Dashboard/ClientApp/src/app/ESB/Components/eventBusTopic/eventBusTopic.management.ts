import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { generateRowNumber, getUniqueId, isListEmpty, sortByRowNumberDescending } from "../../../shared/common/utility";
import { EntityStatusEnum } from "../../../shared/models/enum/entityStatus.enum";
import { EventBusTopicViewModel } from "../../../shared/models/eventBusTopic/eventBusTopicView.model";
import { EventBusTopicModuleApiModel } from "../../../shared/models/eventBusTopicModuleApi/eventBusTopicModuleApi.model";
import { EventBusTopicModuleApiViewModel } from "../../../shared/models/eventBusTopicModuleApi/eventBusTopicModuleApiView.model";
import { EventBusTopicService } from "./eventBusTopic.service";

@Injectable()
export class EventBusTopicManagement {

  constructor(private eventBusTopicService: EventBusTopicService) { }

  public getEventBusTopicList(): Observable<EventBusTopicViewModel[]> {
    return this.eventBusTopicService.getEventBusTopicList().map((data) => {
      let list: EventBusTopicViewModel[] = data;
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

  public getEventBusTopicModuleApisList(eventBusTopicId: string): Observable<EventBusTopicModuleApiViewModel[]> {
    return this.eventBusTopicService.getEventBusTopicModuleApisList(eventBusTopicId).map((data) => {
      let list: EventBusTopicModuleApiViewModel[] = data;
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


  public getEventBusTopic(eventBusTopicId: string): Observable<EventBusTopicViewModel> {
    return this.eventBusTopicService.getEventBusTopic(eventBusTopicId).map((data) => {
      let eventBusTopicViewModel: EventBusTopicViewModel = data;
      if (eventBusTopicViewModel)
        eventBusTopicViewModel.isEditMode = false;
      return eventBusTopicViewModel;
    });
  }

  public updateEventBusTopic(eventBusTopicViewModel: EventBusTopicViewModel): Observable<any> {
    return this.eventBusTopicService.updateEventBusTopic(eventBusTopicViewModel).map((data) => { return true; });
  }

  public updateEventBusTopicModuleApi(eventBusTopicModuleApiViewModel: EventBusTopicModuleApiViewModel): Observable<any> {
    return this.eventBusTopicService.updateEventBusTopicModuleApi(eventBusTopicModuleApiViewModel).map((data) => { return true; });
  }


  public deleteEventBusTopic(eventBusTopicId: number): Observable<any> {
    return this.eventBusTopicService.deleteEventBusTopic(eventBusTopicId).map((response) => {
      return true;
    });
  }

  public deleteEventBusTopicModuleApi(eventBusTopicModuleApiId: number): Observable<any> {
    return this.eventBusTopicService.deleteEventBusTopicModuleApi(eventBusTopicModuleApiId).map((response) => {
      return true;
    });
  }



  public insertEventBusTopic(eventBusTopicViewModel: EventBusTopicViewModel): Observable<EventBusTopicViewModel> {

    let addEventBusTopicModel: EventBusTopicViewModel = eventBusTopicViewModel;
    return this.eventBusTopicService.insertEventBusTopic(addEventBusTopicModel)
      .map((response) => {
        let eventBusTopicModel: EventBusTopicViewModel = response;
        if (eventBusTopicModel)
          eventBusTopicModel.isEditMode = false;
        return eventBusTopicModel;
      });
  }

  public insertEventBusTopicModuleApi(eventBusTopicModuleApiViewModel: EventBusTopicModuleApiViewModel): Observable<EventBusTopicModuleApiModel> {

    let addEventBusTopicModuleApiModel: EventBusTopicModuleApiViewModel = eventBusTopicModuleApiViewModel;
    return this.eventBusTopicService.insertEventBusTopicModuleApi(addEventBusTopicModuleApiModel)
      .map((response) => {
        let eventBusTopicModuleApiModel: EventBusTopicModuleApiViewModel = response;
        if (eventBusTopicModuleApiModel)
          eventBusTopicModuleApiModel.isEditMode = false;
        return eventBusTopicModuleApiModel;
      });
  }

}

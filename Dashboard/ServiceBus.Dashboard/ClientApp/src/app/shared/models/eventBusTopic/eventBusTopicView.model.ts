import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { EventBusTopicModel } from "./eventBusTopic.model";

export class EventBusTopicViewModel extends EventBusTopicModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

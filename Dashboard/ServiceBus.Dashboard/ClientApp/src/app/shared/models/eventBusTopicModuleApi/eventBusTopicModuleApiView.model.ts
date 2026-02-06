import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { EventBusTopicModuleApiModel } from "./eventBusTopicModuleApi.model";

export class EventBusTopicModuleApiViewModel extends EventBusTopicModuleApiModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
  public acknowledgementStrategyText: string;
  public processStrategyText: string;
}

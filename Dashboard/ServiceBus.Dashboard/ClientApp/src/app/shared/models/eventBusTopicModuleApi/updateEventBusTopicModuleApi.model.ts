import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { EventBusTopicModuleApiModel } from "./eventBusTopicModuleApi.model";

export class UpdateEventBusTopicModuleApiModel extends EventBusTopicModuleApiModel {
  public entityStatus: EntityStatusEnum;
}

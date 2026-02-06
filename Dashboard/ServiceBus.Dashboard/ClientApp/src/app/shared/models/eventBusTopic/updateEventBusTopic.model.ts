import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { EventBusTopicModel } from "./eventBusTopic.model";

export class UpdateEventBusTopicModel extends EventBusTopicModel {
  public entityStatus: EntityStatusEnum;
}

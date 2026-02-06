import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientInfoServiceMappingModel } from "./clientInfoServiceMapping.model";

export class UpdateClientInfoServiceMappingModel extends ClientInfoServiceMappingModel {
  public entityStatus: EntityStatusEnum;
}

import { ClientInfoServiceMappingModel } from "./clientInfoServiceMapping.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class ClientInfoServiceMappingViewModel extends ClientInfoServiceMappingModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

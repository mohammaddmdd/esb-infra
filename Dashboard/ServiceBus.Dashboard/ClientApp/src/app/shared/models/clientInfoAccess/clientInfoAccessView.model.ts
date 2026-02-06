import { EntityStatusEnum } from "../enum/entityStatus.enum";
import { ClientInfoAccessModel } from "./clientInfoAccess.model";

export class ClientInfoAccessViewModel extends ClientInfoAccessModel {
  public isEditMode: boolean;
  public entityStatus: EntityStatusEnum;
}

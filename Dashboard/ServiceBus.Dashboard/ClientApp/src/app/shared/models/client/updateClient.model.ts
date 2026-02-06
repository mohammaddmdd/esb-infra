import { ClientModel } from "./client.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class UpdateClientModel extends ClientModel {
  public EntityStatus: EntityStatusEnum;
}

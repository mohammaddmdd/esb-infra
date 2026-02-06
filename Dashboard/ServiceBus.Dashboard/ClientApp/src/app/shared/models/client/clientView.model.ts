import { ClientModel } from "./client.model";
import { EntityStatusEnum } from "../enum/entityStatus.enum";

export class ClientViewModel extends ClientModel {
  public isEditMode: boolean;
  public EntityStatus: EntityStatusEnum;
  public persianRegisteredDate: string;
  public validAccounts: string;
  public organizationCode: string;
  public ssoClientId: string;
  public customerName: string;
  public customerNameAndName: string
}

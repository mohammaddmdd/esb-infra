import { ApiModel } from "../../module/api/apiGetOutput";
import { ClientModel } from "../../client/client.model";

export class SubscriptionApiMasterInfoModel {
  public clientName: string;
  public clientId: number;
  public customerName: string;
  public customerId: number;
  public moduleId: number;
  public moduleName: string;
  public moduleApiId: number;
  public moduleApiPath: string;
  public moduleApiName: string;
}

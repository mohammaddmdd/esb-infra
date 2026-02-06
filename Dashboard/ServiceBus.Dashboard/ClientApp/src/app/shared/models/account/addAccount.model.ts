import { BaseModel } from "../base.Model";

export class AddAccountModel extends BaseModel {
  public userName: string;
  public password: string;
  public joinDate: string;
  public enable: boolean;
  public isAdmin: boolean;
  public isAccessToConfigOperation: boolean;
}

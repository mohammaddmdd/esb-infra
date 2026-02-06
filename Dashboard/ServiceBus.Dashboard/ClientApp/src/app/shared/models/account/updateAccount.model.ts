import { BaseModel } from "../base.Model";
import { Role } from "./role.model";

export class UpdateAccountModel extends BaseModel{
  public userName: string;
  public password: string;
  public email: string;
  public enable: boolean;
  public isAdmin: boolean;
  public isAccessToConfigOperation: boolean;
  public roles: number[];
}

import {StateType} from "./enums/stateType";
import {RoleType} from "./enums/roleType";

export class UserResult {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: User[] = []
}

export class UserResultItem {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: User
}
export class User {
  public id?: number = 0;
  public firstName?:string;
  public lastName?:string;
  public userName?: string;
  public password?: string;
  public mobileNumber?: string;
  public state?: StateType = StateType.Active;
  public role?: RoleType = RoleType.User;
  public areaId?: number |undefined;
  public description?: string;
  public areaName?: string;
}

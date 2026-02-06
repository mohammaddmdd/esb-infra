import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class AuthenticationSchemeStateEnum {
  static NoAuth: number = 0;
  static DigitalSigniture: number = 1;
  static JWTToken: number = 2;
  static CIF: number = 3;
  static Basic: number = 4;
  static HttpBasicAuthenticationVer01: number = 5;
  static HttpBasicAuthenticationVer02: number = 6;
  static ClientIp: number = 7;

  static getAuthenticationSchemeStateList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.NoAuth, "NoAuth"));
    list.push(new EnumModel(this.DigitalSigniture, "DigitalSigniture"));
    list.push(new EnumModel(this.JWTToken, "JWTToken"));
    list.push(new EnumModel(this.CIF, "CIF"));
    list.push(new EnumModel(this.Basic, "Basic"));
    list.push(new EnumModel(this.HttpBasicAuthenticationVer01, "HttpBasicAuthenticationVer01"));
    list.push(new EnumModel(this.HttpBasicAuthenticationVer02, "HttpBasicAuthenticationVer02"));
    list.push(new EnumModel(this.ClientIp, "ClientIp"));
    return list;
  }
  static getAuthenticationSchemeStateById(id: number) {
    let list: EnumModel[] = this.getAuthenticationSchemeStateList();
    let resultEnumModel: EnumModel = new EnumModel(-1, "");
    if (list) {
      for (let item of list) {
        if (item.id == id) {
          resultEnumModel.id = item.id;
          resultEnumModel.name = item.name;
          break;
        }
      }
      return resultEnumModel;
    }
  }

  static getAuthenticationSchemeStateNameById(id: number) {
    let item = this.getAuthenticationSchemeStateById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

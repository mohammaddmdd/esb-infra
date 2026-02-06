import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class HttpContentType {

  static Json: number = 0;
  static Xml: number = 1;
  static Plain: number = 2;
  static Urlencoded: number = 3;
  static Html: number = 4;

  static getHttpContentTypeList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Json, "application/json"));
    list.push(new EnumModel(this.Xml, "application/xml"));
    list.push(new EnumModel(this.Plain, "text/plain"));
    list.push(new EnumModel(this.Urlencoded, "application/x-www-form-urlencoded"));
    list.push(new EnumModel(this.Html, "text/html"));
    return list;
  }

  static getHttpContentTypeById(id: number) {
    let list: EnumModel[] = this.getHttpContentTypeList();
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

  static getHttpContentTypeNameById(id: number) {
    let item = this.getHttpContentTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }

  static getHttpContentTypeByName(name: string) {
    let list: EnumModel[] = this.getHttpContentTypeList();
    let resultEnumModel: EnumModel = new EnumModel(-1, "");
    if (list) {
      for (let item of list) {
        if (item.name == name) {
          resultEnumModel.id = item.id;
          resultEnumModel.name = item.name;
          break;
        }
      }
      return resultEnumModel;
    }
  }
}
import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ModuleApiDataMappingAreaEnum {
  static ResponseBody: number = 0;
  static BodyByte: number = 1;
  static UrlencodedParamString: number = 2;
  static UrlEncodedParam: number = 3;
  static QueueRequest: number = 4;
  static DbRequest: number = 5;

  static getEnumList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.ResponseBody, "ResponseBody"));
    list.push(new EnumModel(this.BodyByte, "BodyByte"));
    list.push(new EnumModel(this.UrlencodedParamString, "UrlEncodedParamString"));
    list.push(new EnumModel(this.UrlEncodedParam, "UrlEncodedParam"));
    list.push(new EnumModel(this.QueueRequest, "QueueRequest"));
    list.push(new EnumModel(this.DbRequest, "DbRequest"));
       
    return list;
  }
  static getEnumById(id: number) {
    let list: EnumModel[] = this.getEnumList();
    let resultEnumModel: EnumModel = new EnumModel(-1, "آیتم مورد نظر پیدا نشد");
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

  static getEnumNameById(id: number) {
    let item = this.getEnumById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


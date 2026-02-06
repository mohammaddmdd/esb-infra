import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ModuleApiParamValuePlaceEnum {
  static RequestBody: number = 0;
  static RequestQueryString: number = 1;
  static RequestHeader: number = 2;
  static ResponseBody: number = 3;
  static ResponseHeader: number = 4;
  static RedisService: number = 5;
  static Redis: number = 6;
  static AppSettings: number = 7;
  static InternalOperations: number = 8;

  static getEnumList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.RequestBody, "RequestBody"));
    list.push(new EnumModel(this.RequestQueryString, "RequestQueryString"));
    list.push(new EnumModel(this.RequestHeader, "RequestHeader"));
    list.push(new EnumModel(this.ResponseBody, "ResponseBody"));
    list.push(new EnumModel(this.ResponseHeader, "ResponseHeader"));
    list.push(new EnumModel(this.RedisService, "RedisService"));
    list.push(new EnumModel(this.Redis, "Redis"));
    list.push(new EnumModel(this.AppSettings, "AppSettings"));
    list.push(new EnumModel(this.AppSettings, "StaticValues"));
    list.push(new EnumModel(this.InternalOperations, "InternalOperations"));
    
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


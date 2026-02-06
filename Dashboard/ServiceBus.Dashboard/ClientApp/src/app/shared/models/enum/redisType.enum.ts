import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class RedisTypeEnum {
  static Infra: number = 0;
  static Service: number = 1;


  static getRedisList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Infra, "زیرساخت"));
    list.push(new EnumModel(this.Service, "سرویس"));

    return list;
  }
  static getRedisById(id: number) {
    let list: EnumModel[] = this.getRedisList();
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

  static getRedisNameById(id: number) {
    let item = this.getRedisById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


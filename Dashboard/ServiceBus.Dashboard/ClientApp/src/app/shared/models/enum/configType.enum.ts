import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ConfigTypeEnum {
  static Operation: number = 0;
  static Business: number = 1;


  static getConfigTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Operation, "عملیاتی"));
    list.push(new EnumModel(this.Business, "بیزینسی"));
    return list;
  }
  static getConfigTypeEnumById(id: number) {
    let list: EnumModel[] = this.getConfigTypeList();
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

  static getConfigTypeNameById(id: number) {
    let item = this.getConfigTypeEnumById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


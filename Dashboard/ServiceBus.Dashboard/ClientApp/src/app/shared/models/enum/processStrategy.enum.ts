import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ProcessStrategyEnum {
  static Sync: number = 0;
  static Async: number = 1;


  static getProcessStrategyList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Sync, "ترتیبی"));
    list.push(new EnumModel(this.Async, "همزمان"));
    return list;
  }
  static getProcessStrategyById(id: number) {
    let list: EnumModel[] = this.getProcessStrategyList();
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

  static getProcessStrategyNameById(id: number) {
    let item = this.getProcessStrategyById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


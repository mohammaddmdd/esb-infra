import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class RunningStrategyEnum {
  static Normal: number = 0;
  static IterateInputSync: number = 1;
  static IterateInputAsync: number = 2;


  static getRunningStrategyList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Normal, "ساده"));
    list.push(new EnumModel(this.IterateInputSync, "گروهی ترتیبی"));
    list.push(new EnumModel(this.IterateInputAsync, "گروهی همزمان"));
    return list;
  }
  static getRunningStrategyById(id: number) {
    let list: EnumModel[] = this.getRunningStrategyList();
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

  static getRunningStrategyNameById(id: number) {
    let item = this.getRunningStrategyById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


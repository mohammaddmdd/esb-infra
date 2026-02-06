import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class CircuitBreakerStateChangerEnum {
  static Automated: number = 1;
  static Manual: number = 2;


  static getCircuitBreakerStateChangerList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Automated, "سیستمی"));
    list.push(new EnumModel(this.Manual, "دستی"));
    return list;
  }
  static getCircuitBreakerStateChangerById(id: number) {
    let list: EnumModel[] = this.getCircuitBreakerStateChangerList();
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

  static getCircuitBreakerStateChangerNameById(id: number) {
    let item = this.getCircuitBreakerStateChangerById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


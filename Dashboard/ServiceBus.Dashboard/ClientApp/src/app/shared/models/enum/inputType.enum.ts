import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class InputTypeEnum {
  static Single: number = 0;
  static Double: number = 1;
  static List: number = 2;

  static getInputTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Single, "Single"));
    list.push(new EnumModel(this.Double, "Double"));
    list.push(new EnumModel(this.List, "List"));
    return list;
  }
  static getInputTypeById(id: number) {
    let list: EnumModel[] = this.getInputTypeList();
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

  static getInputTypeNameById(id: number) {

    let item = this.getInputTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


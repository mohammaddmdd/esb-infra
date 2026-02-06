import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class MediatorTypeEnum {
  static Service: number = 0;
  static BusinessRule: number = 1;
  static Authentication: number = 2;
  static EventBusTopic: number = 3;

  static getMediatorTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Service, "Service"));
    list.push(new EnumModel(this.BusinessRule, "BusinessRule"));
    list.push(new EnumModel(this.Authentication, "Authentication"));
    list.push(new EnumModel(this.EventBusTopic, "EventBusTopic"));
    return list;
  }
  static getMediatorTypeById(id: number) {
    let list: EnumModel[] = this.getMediatorTypeList();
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

  static getMediatorTypeNameById(id: number) {
    let item = this.getMediatorTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


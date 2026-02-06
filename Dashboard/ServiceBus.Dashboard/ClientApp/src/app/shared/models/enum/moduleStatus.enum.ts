import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ModuleStatusEnum {
  static Restful: number = 0;
  static Soap: number = 1;
  static OwinQueue: number = 2;

  static getModuleTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Restful, "Restful"));
    list.push(new EnumModel(this.Soap, "Soap"));
    list.push(new EnumModel(this.OwinQueue, "Owin Queue"));
    return list;
  }
  static getModuleTypeById(id: number) {
    let list: EnumModel[] = this.getModuleTypeList();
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

  static getModuleTypeNameById(id: number) {
    let item = this.getModuleTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


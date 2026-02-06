import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ModuleApiBodyContentTypeEnum {
  static appjson: number = 0;
  static appxml: number = 1;

  static getEnumList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.appjson, "application/json"));
    list.push(new EnumModel(this.appxml, "application/xml"));
    list.push(new EnumModel(this.appxml, "application/x-www-form-urlencoded"));
    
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


import { isNullOrUndefined } from "../../common/utility";
import { EnumModel } from "../enum.model";

export class ModuleApiParamDataType {
    static number: number = 0;
    static dateTime: number = 1;
    static string: number = 2;
  
    static getEnumList() {
  
      let list: EnumModel[] = [];
      list.push(new EnumModel(this.number, "Number"));
      list.push(new EnumModel(this.dateTime, "DateTime"));
      list.push(new EnumModel(this.string, "String"));
      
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
  
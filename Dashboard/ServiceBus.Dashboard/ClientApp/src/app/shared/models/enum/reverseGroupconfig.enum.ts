import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ReverseGroupConfigEnum {
  static UnSuccess: number =0;
  static ServiceUnavilible: number = 1;


  static getReverseGroupConfigList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.UnSuccess, "درخواست ناموفق"));
    list.push(new EnumModel(this.ServiceUnavilible, "خطای سرویس دهنده"));
    return list;
  }
  static getReverseGroupConfigById(id: number) {
    let list: EnumModel[] = this.getReverseGroupConfigList();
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

  static getReverseGroupConfigNameById(id: number) {
    let item = this.getReverseGroupConfigById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class EsbConnectionTypeEnum {
  static PassThrough: number = 1;
  static GenerateRestApi: number = 2;

  static getEsbConnectionTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.PassThrough, "انتقال درخواست بدون تغییر"));
    list.push(new EnumModel(this.GenerateRestApi, "تولید سرویس Rest"));
    return list;
  }
  static getEsbConnectionTypeById(id: number) {
    let list: EnumModel[] = this.getEsbConnectionTypeList();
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

  static getEsbConnectionTypeNameById(id: number) {
    let item = this.getEsbConnectionTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

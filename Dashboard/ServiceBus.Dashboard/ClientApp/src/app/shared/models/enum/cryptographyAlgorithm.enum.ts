import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class CryptographyAlgorithmEnum {
  static SwitchTripleDes: number = 0;
  static TripleDes: number = 1;

  static getCryptographyAlgorithmList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(-1, ""));
    list.push(new EnumModel(this.SwitchTripleDes, "SwitchTripleDes"));
    list.push(new EnumModel(this.TripleDes, "TripleDes"));
    return list;
  }
  static getCryptographyAlgorithmById(id: number) {
    let list: EnumModel[] = this.getCryptographyAlgorithmList();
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

  static getCryptographyAlgorithmNameById(id: number) {
    let item = this.getCryptographyAlgorithmById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}


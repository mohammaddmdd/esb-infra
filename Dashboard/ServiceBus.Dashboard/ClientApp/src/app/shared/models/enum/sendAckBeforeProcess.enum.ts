import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class SendAckBeforeProcessEnum {
  static Before: number = 0;
  static After: number = 1;


  static getSendAckBeforeProcessList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(-1, ""));
    list.push(new EnumModel(this.Before, "قبل از پردازش"));
    list.push(new EnumModel(this.After, "بعد از پردازش"));
    return list;
  }
  static getSendAckBeforeProcessById(id: number) {
    let list: EnumModel[] = this.getSendAckBeforeProcessList();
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

  static getSendAckBeforeProcessNameById(id: number) {
    let item = this.getSendAckBeforeProcessById(id);

    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

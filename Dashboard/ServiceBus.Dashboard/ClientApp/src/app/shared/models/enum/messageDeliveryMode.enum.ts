import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class MessageDeliveryModeEnum {
  static Persistent: number = 0;
  static NonPersistent: number = 1;


  static getMessageDeliveryModeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Persistent, "Persistent"));
    list.push(new EnumModel(this.NonPersistent, "NonPersistent"));
    return list;
  }
  static getMessageDeliveryModeById(id: number) {
    let list: EnumModel[] = this.getMessageDeliveryModeList();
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

  static getMessageDeliveryModeNameById(id: number) {
    let item = this.getMessageDeliveryModeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

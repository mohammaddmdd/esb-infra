import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class AcknowledgementModeEnum {
  static AutoAcknowledge: number = 0;
  static DupsOkAcknowledge: number = 1;
  static ClientAcknowledge: number = 2;
  static Transactional: number = 3;
  static IndividualAcknowledge: number = 4;

  static getAcknowledgementModeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.AutoAcknowledge, "AutoAcknowledge"));
    list.push(new EnumModel(this.DupsOkAcknowledge, "DupsOkAcknowledge"));
    list.push(new EnumModel(this.ClientAcknowledge, "ClientAcknowledge"));
    list.push(new EnumModel(this.Transactional, "Transactional"));
    list.push(new EnumModel(this.IndividualAcknowledge, "IndividualAcknowledge"));
    return list;
  }
  static getAcknowledgementModeById(id: number) {
    let list: EnumModel[] = this.getAcknowledgementModeList();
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

  static getAcknowledgementModeNameById(id: number) {
    let item = this.getAcknowledgementModeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

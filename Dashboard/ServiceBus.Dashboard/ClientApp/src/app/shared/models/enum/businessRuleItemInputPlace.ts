import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class BusinessRuleItemInputPlace {

  static Body: number = 0;
  static Header: number = 1;
  static QueryString: number = 2;
  static ClientEntity: number = 3;
  static OAuth: number = 4;
  static Static: number = 5; //In Form Next Added for OutPutFilter 

  static getInputPlaceList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Body, "Body"));
    list.push(new EnumModel(this.Header, "Header"));
    list.push(new EnumModel(this.QueryString, "QueryString"));
    list.push(new EnumModel(this.ClientEntity, "ClientEntity"));
    list.push(new EnumModel(this.OAuth, "OAuth"));
    return list;
  }

  static getInputPlaceById(id: number, isOutputFilter: boolean = false) {
    let list: EnumModel[] = this.getInputPlaceList();
    if (isOutputFilter && !list.find(item => item.id == this.Static))
      list.push(new EnumModel(this.Static, "Static"));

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

  static getInputPlaceNameById(id: number, isOutputFilter: boolean = false) {
    let item = this.getInputPlaceById(id, isOutputFilter);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }

}

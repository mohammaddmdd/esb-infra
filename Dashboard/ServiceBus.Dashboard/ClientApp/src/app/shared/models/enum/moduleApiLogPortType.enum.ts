import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class ModuleApiLogPortType {

  static IncomingHttpRequestBody: number = 2;
  static OutcomingHttpResponseBody: number = 3;
  static HttpRequestUrl : number = 4;

  static getModuleApiLogPortList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.IncomingHttpRequestBody, "IncomingHttpRequestBody"));
    list.push(new EnumModel(this.OutcomingHttpResponseBody, "OutcomingHttpResponseBody"));
    list.push(new EnumModel(this.HttpRequestUrl, "HttpRequestUrl"));
    return list;
  }
  static getModuleApiLogPortById(id: number) {
    let list: EnumModel[] = this.getModuleApiLogPortList();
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

  static getModuleApiLogPortNameById(id: number) {
    let item = this.getModuleApiLogPortById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class logPortType {
  static HttpRequestBody: number = 2;
  static HttpResponseBody: number = 3;
  static EndPointResponse: number = 4;
  static HttpRequestUrl: number = 5;
  static QueueRequestBody: number = 6;

  static getLogPortList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.HttpRequestBody, "HttpRequestBody"));
    list.push(new EnumModel(this.HttpResponseBody, "HttpResponseBody"));
    list.push(new EnumModel(this.EndPointResponse, "EndPointResponse"));
    list.push(new EnumModel(this.HttpRequestUrl, "HttpRequestUrl"));
    list.push(new EnumModel(this.QueueRequestBody, "QueueRequestBody"));
    return list;
  }
  static getLogPortById(id: number) {
    let list: EnumModel[] = this.getLogPortList();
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

  static getLogPortNameById(id: number) {
    let item = this.getLogPortById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }
}

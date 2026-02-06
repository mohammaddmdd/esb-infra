import { EnumModel } from "../enum.model";

export class SystemHeaderEnum {
  static apiKey: number = 1;
  static clientIp: number = 2;
  static requestId: number = 3;
  static flag: number = 4;
  
  static getSystemHeaderList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.apiKey, "ApiKey"));
    list.push(new EnumModel(this.clientIp, "ClientIp"));
    list.push(new EnumModel(this.requestId, "RequestId"));
    list.push(new EnumModel(this.flag, "Flag"));
    return list;
  }

  static getSystemHeaderNameById(id: number): string {
    let model = this.getSystemHeaderById(id);
    if (model == null)
      return '';

    return model.name;
  }

  static getSystemHeaderById(id: number): EnumModel {
    let list = this.getSystemHeaderList();
    if (list)
      for (let i = 0; i < list.length; i++)
        if (list[i].id == id)
          return list[i];

    return null;
  }
}

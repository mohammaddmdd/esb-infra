import { EnumModel } from "../enum.model";

export class ModuleEndpointSSLPolicyEnum {
  static exactCertificate: number = 1;
  static trustedCertificate: number = 2;
  static noCertificate: number = 3;

  static getList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.exactCertificate, "Exact Certificate"));
    list.push(new EnumModel(this.trustedCertificate, "Trusted Certificate"));
    list.push(new EnumModel(this.noCertificate, "No Certificate"));
    return list;
  }

  static getItemNameById(id: number): string {
    let model = this.getItemById(id);
    if (model == null)
      return '';

    return model.name;
  }

  static getItemById(id: number): EnumModel {
    let list = this.getList();
    if (list)
      for (let i = 0; i < list.length; i++) {
        if (list[i].id == id)
          return list[i];
      }
    return null;
  }
}

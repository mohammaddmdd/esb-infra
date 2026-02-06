import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";

export class BusinessRuleTypeEnum {
  static Internal: number = 0;
  static ServiceOriented: number = 1;
  static OutPut: number = 2;
  static OutPutFilter: number = 3;

  static getBusinessRuleTypeList() {

    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Internal, "داخلی"));
    list.push(new EnumModel(this.ServiceOriented, "سرویس محور"));
    list.push(new EnumModel(this.OutPut, "خروجی"));
    list.push(new EnumModel(this.OutPutFilter, "فیلتر خروجی"));
    return list;
  }
  static getBusinessRuleTypeById(id: number) {
    let list: EnumModel[] = this.getBusinessRuleTypeList();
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

  static getBusinessRuleTypeNameById(id: number) {
    let item = this.getBusinessRuleTypeById(id);
    if (isNullOrUndefined(item))
      return '';
    return item.name;
  }


  static getBusinessRuleTypeNameByEnum(enumString: string) {
    let id = -1;
    switch (enumString.toLowerCase()) {
      case "internal": {
        return this.getBusinessRuleTypeNameById(0);
      }
      case "serviceoriented": {
        return this.getBusinessRuleTypeNameById(1);      
      }
      case "output": {
        return this.getBusinessRuleTypeNameById(2);      
      }
      case "outputfilter": {
        return this.getBusinessRuleTypeNameById(3);
      }

    }
    return this.getBusinessRuleTypeNameById(-1);
  }

}


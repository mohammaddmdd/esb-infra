import { isNullOrUndefined } from "../../common/utility";
import { EnumModel } from "../enum.model";

export class ModuleApiDecisionConditionType {
    static Equal: number = 0;
    static NotEqual: number = 1;
    static IsNull: number = 2;
    static NotNull: number = 3;
    static GreaterThan: number = 4;
    static GreaterThanEqual: number = 5;
    static LessThan: number = 6;
    static LessThanEqual: number = 7;
    static StringContains: number = 8;
    static StartWith: number = 9;
    static EndWith: number = 10;
    static IsNullOrWhiteSpace: number = 11;
    static IsNotNullOrWhiteSpace: number = 12;
    static ArrayConsistOf: number = 13;
    static ArrayNotConsistOf: number = 14;
    static Regex: number = 15;
  
    static getEnumList() {
  
      let list: EnumModel[] = [];
      list.push(new EnumModel(this.Equal, "Equal"));
      list.push(new EnumModel(this.NotEqual, "NotEqual"));
      list.push(new EnumModel(this.IsNull, "IsNull"));
      list.push(new EnumModel(this.NotNull, "NotNull"));
      list.push(new EnumModel(this.GreaterThan, "GreaterThan"));
      list.push(new EnumModel(this.GreaterThanEqual, "GreaterThanEqual"));
      list.push(new EnumModel(this.LessThan, "LessThan"));
      list.push(new EnumModel(this.LessThanEqual, "LessThanEqual"));
      list.push(new EnumModel(this.StringContains, "StringContains"));
      list.push(new EnumModel(this.StartWith, "StartWith"));
      list.push(new EnumModel(this.EndWith, "EndWith"));
      list.push(new EnumModel(this.IsNullOrWhiteSpace, "IsNullOrWhiteSpace"));
      list.push(new EnumModel(this.IsNotNullOrWhiteSpace, "IsNotNullOrWhiteSpace"));
      list.push(new EnumModel(this.ArrayConsistOf, "ArrayConsistOf"));
      list.push(new EnumModel(this.Regex, "Regex"));
      
      return list;
    }
    static getEnumById(id: number) {
      let list: EnumModel[] = this.getEnumList();
      let resultEnumModel: EnumModel = new EnumModel(-1, "آیتم مورد نظر پیدا نشد");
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
  
    static getEnumNameById(id: number) {
      let item = this.getEnumById(id);
      if (isNullOrUndefined(item))
        return '';
      return item.name;
    }
  }
  
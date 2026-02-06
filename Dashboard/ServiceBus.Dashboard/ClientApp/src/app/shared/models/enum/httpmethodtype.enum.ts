import { EnumModel } from "../enum.model";
import { ModuleStatusEnum } from "./modulestatus.enum";

export class MethodTypeEnum {
  static Get: number = 0;
  static Post: number = 1;
  static Delete: number = 2;
  static Put: number = 3;
  static Options: number = 4;
  static Head: number = 5;
  static Patch: number = 6;
  static Trace: number = 7;

  static getMethodTypeList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Get, "Get"));
    list.push(new EnumModel(this.Post, "Post"));
    list.push(new EnumModel(this.Delete, "Delete"));
    list.push(new EnumModel(this.Put, "Put"));
    list.push(new EnumModel(this.Options, "Options"));
    list.push(new EnumModel(this.Head, "Head"));
    list.push(new EnumModel(this.Patch, "Patch"));
    list.push(new EnumModel(this.Trace, "Trace"));
    return list;
  }

  static getMethodTypeListByModuleType(moduleType: number) {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Post, "Post"));
    if (moduleType == ModuleStatusEnum.Soap)
      return list;

    list.push(new EnumModel(this.Get, "Get"));
    list.push(new EnumModel(this.Delete, "Delete"));
    list.push(new EnumModel(this.Put, "Put"));
    list.push(new EnumModel(this.Options, "Options"));
    list.push(new EnumModel(this.Head, "Head"));
    list.push(new EnumModel(this.Patch, "Patch"));
    list.push(new EnumModel(this.Trace, "Trace"));
    return list;
  }
}

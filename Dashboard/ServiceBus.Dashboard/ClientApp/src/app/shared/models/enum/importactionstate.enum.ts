import { EnumModel } from "../enum.model";

export class ImportActionStateEnum {
  static Added: number = 0;
  static Deactivated: number = 1;
  static Changed: number = 2;
  static Unchanged: number = 3;

  static getMethodTypeList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.Added, "Added"));
    list.push(new EnumModel(this.Deactivated, "Deactivated"));
    list.push(new EnumModel(this.Changed, "Changed"));
    list.push(new EnumModel(this.Unchanged, "Unchanged"));
    return list;
  }
}

import { EnumModel } from "../enum.model";

export class PeriodTypeEnum {
  static daily: number = 1;
  static weekly: number = 7;
  static monthly: number = 30;

  static getList() {
    let list: EnumModel[] = [];
    list.push(new EnumModel(this.daily, "روزانه"));
    list.push(new EnumModel(this.weekly, "هفتگی"));
    list.push(new EnumModel(this.monthly, "ماهانه"));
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

import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { StaticValueService } from "./staticValue.service";
import { StaticValueViewModel } from "../../../shared/models/staticValue/staticValueView.model";
import { UpdateStaticValue } from "../../../shared/models/staticValue/updateStaticValue.model";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { AddOrUpdateStaticValueModel } from "../../../shared/models/staticValue/addOrUpdateStaticValue.model";

@Injectable()
export class StaticValueManagment {

  constructor(private staticValueService: StaticValueService) {
  }

  public getStaticValueList(): Observable<StaticValueViewModel[]> {
    return this.staticValueService.getStaticValueList().map((data) => {
      let list: StaticValueViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castStaticValueModelToStaticValueViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getStaticValues(tableName: string, id: number): Observable<StaticValueViewModel[]> {
    return this.staticValueService.getStaticValues(tableName, id).map((data) => {
      let list: StaticValueViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castStaticValueModelToStaticValueViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public insertStaticValue(StaticValueView: StaticValueViewModel): Observable<StaticValueViewModel> {
    let addStaticValueModel: AddOrUpdateStaticValueModel = StaticValueView;
    return this.staticValueService.insertStaticValue(addStaticValueModel).map((data) => {
      let item: StaticValueViewModel = this.castStaticValueModelToStaticValueViewModel(data);
      return item;
    });
  }

  public updateStaticValue(tableName: string, StaticValueView: StaticValueViewModel): Observable<StaticValueViewModel> {
    let updateStaticValue: UpdateStaticValue = StaticValueView;
    return this.staticValueService.updateStaticValue(tableName, updateStaticValue).map((data) => {
      let item: StaticValueViewModel = this.castStaticValueModelToStaticValueViewModel(data);
      return item;
    });
  }

  public deleteStaticValue(id: string): Observable<any> {
    return this.staticValueService.deleteStaticValue(id).map((data) => { return true; });
  }

  private castStaticValueModelToStaticValueViewModel(StaticValueModel) {
    let item: StaticValueViewModel = StaticValueModel;
    return item;
  }

}

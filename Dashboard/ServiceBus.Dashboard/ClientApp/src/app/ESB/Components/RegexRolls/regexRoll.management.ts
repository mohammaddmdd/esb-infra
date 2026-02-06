import { RegexRollService } from "./regexRoll.service";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { AddRegexRollModel } from "../../../shared/models/regexRoll/addregexRoll.model";
import { RegexRollViewModel } from "../../../shared/models/regexRoll/regexRollView.model";
import { UpdateRegexRollModel } from "../../../shared/models/regexRoll/updateregexRoll.model";

@Injectable()
export class RegexRollManagment {

  constructor(private regexRollService: RegexRollService) {
  }

  public getRegexRollList(): Observable<RegexRollViewModel[]> {
    return this.regexRollService.getRegexRollList().map((data) => {
      let list: RegexRollViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castRegexRollModelToRegexRollViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getRegexRoll(id: string): Observable<RegexRollViewModel> {
    return this.regexRollService.getRegexRoll(id).map((data) => {
      let item: RegexRollViewModel = this.castRegexRollModelToRegexRollViewModel(data);
      return item;
    });
  }

  public insertRegexRoll(regexRollView: RegexRollViewModel): Observable<RegexRollViewModel> {
    let addregexRollModel: AddRegexRollModel = regexRollView;
    return this.regexRollService.insertRegexRoll(addregexRollModel).map((data) => {
      let item: RegexRollViewModel = this.castRegexRollModelToRegexRollViewModel(data);
      return item;
    });
  }

  public updateRegexRoll(regexRollView: RegexRollViewModel): Observable<RegexRollViewModel> {
    let updateregexRoll: UpdateRegexRollModel = regexRollView;
    return this.regexRollService.updateRegexRoll(updateregexRoll).map((data) => {
      let item: RegexRollViewModel = this.castRegexRollModelToRegexRollViewModel(data);
      return item;
    });
  }

  public deleteRegexRoll(id: string): Observable<any> {
    return this.regexRollService.deleteRegexRoll(id).map((data) => { return true; });
  }

  private castRegexRollModelToRegexRollViewModel(regexRollModel) {
    let item: RegexRollViewModel = regexRollModel;
    return item;
  }

}

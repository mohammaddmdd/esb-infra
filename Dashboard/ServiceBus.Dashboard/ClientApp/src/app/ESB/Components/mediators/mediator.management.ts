import { MediatorService } from "./mediator.service";
import { RegexService } from "./regex.service";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { AddMediatorModel } from "../../../shared/models/mediator/addMediator.model";
import { MediatorViewModel } from "../../../shared/models/mediator/mediatorView.model";
import { UpdateMediatorModel } from "../../../shared/models/mediator/updateMediator.model";
import { AddRegexModel } from "../../../shared/models/mediator/regex/addRegex.model";
import { RegexViewModel } from "../../../shared/models/mediator/regex/regexView.model";
import { UpdateRegexModel } from "../../../shared/models/mediator/regex/updateRegex.model";

@Injectable()
export class MediatorManagment {

  constructor(private mediatorService: MediatorService, private regexService: RegexService) {
  }

  public getMediatorList(): Observable<MediatorViewModel[]> {
    return this.mediatorService.getMediatorList().map((data) => {
      let list: MediatorViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castMediatorModelToMediatorViewModel(item); });
      }
      return list;
    });
  }

  public getMediatorWithMediatorTypeList(mediatorType: number): Observable<MediatorViewModel[]> {
    return this.mediatorService.getMediatorWithMediatorTypeList(mediatorType).map((data) => {
      let list: MediatorViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castMediatorModelToMediatorViewModel(item); });
      }
      return list;
    });
  }

  public getMediator(id: string): Observable<MediatorViewModel> {
    return this.mediatorService.getMediator(id).map((data) => {
      let item: MediatorViewModel = this.castMediatorModelToMediatorViewModel(data);
      return item;
    });
  }

  public insertMediator(mediatorView: MediatorViewModel): Observable<MediatorViewModel> {
    let addMediatorModel: AddMediatorModel = mediatorView;
    return this.mediatorService.insertMediator(addMediatorModel).map((data) => {
      let item: MediatorViewModel = this.castMediatorModelToMediatorViewModel(data);
      return item;
    });
  }

  public updateMediator(mediatorView: MediatorViewModel): Observable<MediatorViewModel> {
    let updateMediator: UpdateMediatorModel = mediatorView;
    return this.mediatorService.updateMediator(updateMediator).map((data) => {
      let item: MediatorViewModel = this.castMediatorModelToMediatorViewModel(data);
      return item;
    });
  }

  public deleteMediator(id: string): Observable<any> {
    return this.mediatorService.deleteMediator(id).map((data) => { return true; });
  }

  private castMediatorModelToMediatorViewModel(mediatorModel) {
    let item: MediatorViewModel = mediatorModel;
    return item;
  }


  public getRegexList(mediatorId: string): Observable<RegexViewModel[]> {
    return this.regexService.getRegexList(mediatorId).map((data) => {
      let list: RegexViewModel[] = data;
      if (list) {
        sortByRowNumberDescending(list);
        list.forEach(item => { this.castRegexModelToRegexViewModel(item); });
      }
      return list;
    });
  }

  public getRegex(id: string, meditorId: string): Observable<RegexViewModel> {
    return this.regexService.getRegexsById(id, meditorId).map((data) => {
      let item: RegexViewModel = this.castRegexModelToRegexViewModel(data);
      return item;
    });
  }

  public insertRegex(mediatorView: RegexViewModel, meditorId: string): Observable<RegexViewModel> {
    let addRegexModel: AddRegexModel = mediatorView;
    return this.regexService.insertRegex(meditorId, addRegexModel).map((data) => {
      let item: RegexViewModel = this.castRegexModelToRegexViewModel(data);
      return item;
    });
  }

  public updateRegex(meditorId: string, regexView: RegexViewModel): Observable<RegexViewModel> {
    let updateRegex: UpdateRegexModel = regexView;
    return this.regexService.updateRegex(meditorId, updateRegex).map((data) => {
      let item: RegexViewModel = this.castRegexModelToRegexViewModel(data);
      return item;
    });
  }

  public deleteRegex(meditorId: string, id: string): Observable<any> {
    return this.regexService.deleteRegex(meditorId, id).map((data) => { return true; });
  }

  private castRegexModelToRegexViewModel(mediatorModel) {
    let item: RegexViewModel = mediatorModel;
    return item;
  }
}

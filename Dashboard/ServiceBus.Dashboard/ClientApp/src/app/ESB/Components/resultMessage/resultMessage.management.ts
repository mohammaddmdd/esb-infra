import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { ResultMessageService} from "./resultMessage.service";
import { ResultMessageModel } from "../../../shared/models/resultMessage/resultMessage.model";

@Injectable()
export class ResultMessageManagement {

  constructor(private resultMessageService: ResultMessageService) {
  }

  public getResultMessageList(): Observable<ResultMessageModel[]> {
    return this.resultMessageService.getResultMessageList().map((data) => {
      let list: ResultMessageModel[] = data;
      return list;
    });
  }

  public insertResultMessage(resultMessage: ResultMessageModel): Observable<any> {
    return this.resultMessageService.insertResultMessage(resultMessage).map((data) => {
      return data;
    });
  }

  public updateResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
    return this.resultMessageService.updateResultMessage(resultMessageModel).map((data) => { return data; });
  }

  public deleteResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
    return this.resultMessageService.deleteResultMessage(resultMessageModel).map((data) => { return data; });
  }

  public fillResultMessageOnRedis(): Observable<any> {
    return this.resultMessageService.fillResultMessageOnRedis().map((data) => { return data; });
  }
}

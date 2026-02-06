import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { RequestOptions, Http, Response, ResponseContentType } from "@angular/http";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { decodeUtf8 } from '../../../shared/common/utility';
import { ResultMessageModel } from "../../../shared/models/resultMessage/resultMessage.model";


@Injectable()
export class ResultMessageService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getResultMessageList(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/GetResultMessage', null)
      .map((response: any) => {
        const data: ResultMessageModel[] = response;
        return data;
      });
  }

  public insertResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/InsertResultMessage', resultMessageModel)
      .map((response: any) => {
        return response;
      });
  }


  public updateResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/UpdateResultMessage', resultMessageModel)
      .map((response: any) => {
        return response;
      });
  }

  public deleteResultMessage(resultMessageModel: ResultMessageModel): Observable<any> {
    let str = "rsCode=" + resultMessageModel.rsCode;
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/DeleteResultMessage?' + str, null)
      .map((response: any) => {
        return response;
      });
  }

  public fillResultMessageOnRedis(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ResultMessage/FillResultMessageOnRedis', null)
      .map((response: any) => {
        return response;
      });
  }
}

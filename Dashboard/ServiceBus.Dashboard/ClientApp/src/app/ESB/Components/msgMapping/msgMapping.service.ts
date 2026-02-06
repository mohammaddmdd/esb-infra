import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { RequestOptions, Http, Response, ResponseContentType } from "@angular/http";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { decodeUtf8 } from '../../../shared/common/utility';
import { MsgMappingModel } from "../../../shared/models/msgMapping/msgMapping.model";


@Injectable()
export class MsgMappingService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getMsgMappingList(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/GetMsgMapping', null)
      .map((response: any) => {
        const data: MsgMappingModel[] = response;
        return data;
      });
  }

  public insertMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/InsertMsgMapping', msgMappingModel)
      .map((response: any) => {
        return response;
      });
  }

  public deleteMsgMapping(msgMappingModel: MsgMappingModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/DeleteMsgMapping', msgMappingModel)
      .map((response: any) => {
        return response;
      });
  }

  public fillMsgMappingOnRedis(): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/MsgMapping/FillRedisByAllMsgMapping', null)
      .map((response: any) => {
        return response;
      });
  }
}

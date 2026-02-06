import { Http, Response, RequestOptions, Headers, URLSearchParams } from "@angular/http";
import { Injectable } from "@angular/core";
import { Subject } from 'rxjs/Subject';
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { esbStatusModel } from "../../../shared/models/esbStatus/esbStatus.model";
import { forEach } from "@angular/router/src/utils/collection";
import { HttpClient } from "@angular/common/http";


@Injectable()
export class EsbStatusService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  getEsbStatus(): Observable<esbStatusModel> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/EsbStatus/getHealth')
      .map(
      (response: any) => {
        const data: esbStatusModel = response;
        return data;
        }
      );
  }

}

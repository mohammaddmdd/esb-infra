import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { ThrottleModel } from "../../../shared/models/throttle/throttle.model";
import { decodeUtf8 } from "../../../shared/common/utility";



@Injectable()
export class ThrottleService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getThrottleList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/throttle')
      .map((response: any) => {
        const data: ThrottleModel[] = response;
        return data;
      });
  }

  public getThrottle(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/throttle/' + id)
      .map((response: any) => {
        const data: ThrottleModel = response;
        return data;
      });
  }

  public insertThrottle(throttleModel: ThrottleModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/throttle', throttleModel)
      .map((response: any) => {
        const data: ThrottleModel = response;
        return data;
      }
      );
  }

  downloadThrottleFile(id: string) {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Throttle/' + id + '/downloadthrottle')
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
        ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  public deleteThrottle(throttleId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/throttle/' + throttleId)
  }

  public reloadThrottle(throttleId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/throttle/' + throttleId)
  }

  public backupThrottle(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/throttle/backupthrottle')
  }
}

import { Injectable, Input } from "@angular/core";
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { CacheToolPatternModel, DelKeyModel, KeysAndDataResult } from "../../../shared/models/cacheTools/cacheTools.model";

@Injectable()
export class CacheToolsService extends BaseService {

    constructor(private httpClient: HttpClient) {
        super();
    }

    getKeysByPattern(model: CacheToolPatternModel): Observable<any> {
        return this.httpClient.post<KeysAndDataResult>(super.getApplicationServiceUrl() + '/api/CacheTools/GetKeysByPattern', model)
            .map(
                (response: any) => {
                    const data: KeysAndDataResult = response;
                    return data;
                }
            );
    }

  deleteKeys(model: DelKeyModel): Observable<any> {
      return this.httpClient.post<string[]>(super.getApplicationServiceUrl() + '/api/CacheTools/DelKeys', model)
            .map(
                (response: any) => {
                    const data: string[] = response;
                    return data;
                }
            );
  }


  deleteExpireRequestCaches(): Observable<any> {
   return this.httpClient.delete<string[]>(super.getApplicationServiceUrl() + '/api/CacheTools/DeleteExpireRequestCaches').map((data) => { return true; });
  }

}

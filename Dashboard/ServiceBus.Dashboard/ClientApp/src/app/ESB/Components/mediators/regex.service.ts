import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { RegexModel } from "../../../shared/models/mediator/regex/regexModel";
import { UpdateRegexModel } from "../../../shared/models/mediator/regex/updateRegex.model";
import { AddRegexModel } from "../../../shared/models/mediator/regex/addRegex.model";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { MediatorViewModel } from "../../../shared/models/mediator/mediatorView.model";

@Injectable()
export class RegexService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getRegexList(mediatorId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId + '/regexs')
      .map((response: any) => {
        const data: RegexModel[] = response;
        return data;
      });
  }

  public insertRegex(mediatorId: string, regexModel: AddRegexModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId + '/regexs', regexModel)
      .map((response: any) => {
        const data: RegexModel = response;
        return data;
      }
      );
  }

  getRegexsById(id: string, mediatorId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId + '/regexs' + id)
      .map(
        (response: any) => {
          let data: MediatorViewModel = new MediatorViewModel();
          data = response;
          return data;
        });
  }
  public updateRegex(mediatorId: string, regexModel: UpdateRegexModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId + '/regexs', regexModel)
      .map((response: any) => {
        const data: RegexModel = response;
        return data;
      }
      );
  }

  public deleteRegex(mediatorId: string, regexId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId + '/regexs/' + regexId)
  }
}


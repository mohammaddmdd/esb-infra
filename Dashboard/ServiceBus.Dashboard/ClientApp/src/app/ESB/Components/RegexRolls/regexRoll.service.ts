import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { RegexRollModel } from "../../../shared/models/regexRoll/regexRoll.model";
import { AddRegexRollModel } from "../../../shared/models/regexRoll/addregexRoll.model";
import { UpdateRegexRollModel} from "../../../shared/models/regexRoll/updateregexRoll.model";
import { HttpClient } from "@angular/common/http";


@Injectable()
export class RegexRollService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getRegexRollList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/regexRolls')
      .map((response: any) => {
        const data: RegexRollModel[] = response;
        return data;
      });
  }

  public getRegexRoll(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/regexRolls/' + id)
      .map((response: any) => {
        const data: RegexRollModel = response;
        return data;
      });
  }

  public insertRegexRoll(regexRollModel: AddRegexRollModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/regexRolls', regexRollModel)
      .map((response: any) => {
        const data: RegexRollModel = response;
        return data;
      }
      );
  }


  public updateRegexRoll(regexRollModel: UpdateRegexRollModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/regexRolls', regexRollModel)
      .map((response: any) => {
        const data: RegexRollModel = response;
        return data;
      }
      );
  }

  public deleteRegexRoll(regexRollId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/regexRolls/' + regexRollId)
  }
}

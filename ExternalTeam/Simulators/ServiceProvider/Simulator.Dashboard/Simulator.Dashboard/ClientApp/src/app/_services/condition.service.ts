import {Injectable} from "@angular/core";
import {BehaviorSubject} from "rxjs";
import {HttpClient, HttpHeaders} from "@angular/common/http";
import {HandleError} from "./http-error-handler.service";
import {Condition, ConditionResult} from "../_models/condition";
import {environment} from "../../environments/environment";

const httpOptions = {headers: new HttpHeaders({'Content-Type': 'application/json',})};

@Injectable()
export class ConditionService extends BehaviorSubject<any[]> {

  constructor(private http: HttpClient) {
    super([]);
  }

  public apiUrl = `${environment.api.baseUrl}/Condition`;
  private data: any[] = [];

  getAll(scenarioId: number) {
    let getAllUrl = this.apiUrl + '/GetConditions/' + scenarioId
    return this.http.get<ConditionResult>(getAllUrl, httpOptions);

  }

  public save(data: any, isNew?: boolean) {
    let insertConditionUrl = this.apiUrl ;//+ '/InsertCondition';
    return this.http.post(insertConditionUrl,data);
   // this.reset();

  }


  public fetch(scenarioId?: any) {
    let getAllUrl = this.apiUrl + '/GetConditions/'+scenarioId;
    return this.http.get(getAllUrl).toPromise()

  }


  private reset() {
    this.data = [];
  }

  public remove(data: any) {
    this.reset();


  }
}

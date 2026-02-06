import {BehaviorSubject} from "rxjs";
import {ScenarioResult} from "../_models/scenario";
import {HttpClient, HttpHeaders} from "@angular/common/http";
import {environment} from "../../environments/environment";

const httpOptions = {headers: new HttpHeaders({'Content-Type': 'application/json',})};

export class ScenarioService extends BehaviorSubject<any[]> {
  private url = `${environment.api.baseUrl}/Scenario`;

  constructor(private http: HttpClient) {
    super([]);
  }

  private data: any[] = [];

  getAll(apiId: number) {
    return this.http.get<ScenarioResult>(this.url + '/GetScenarios/' + apiId, httpOptions)
  }

  public save(data: any) {
    this.reset();
    let dataArray = JSON.stringify([data]);
    return this.http.post<ScenarioResult>(this.url, dataArray, httpOptions);
  }


  public remove(scenarioId: any) {
    this.reset();
    return this.http.delete(this.url + "/" + scenarioId)
  }

  private reset() {
    this.data = [];
  }
}

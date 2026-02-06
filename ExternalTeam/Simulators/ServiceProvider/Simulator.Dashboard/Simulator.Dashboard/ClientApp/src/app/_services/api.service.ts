import {BehaviorSubject, Observable} from "rxjs";
import {ApiResult} from "../_models/api";
import {Injectable} from "@angular/core";
import {environment} from "../../environments/environment";
import {HttpClient, HttpHeaders} from "@angular/common/http";
import {map, tap} from "rxjs/operators";


const httpOptions = {headers: new HttpHeaders({'Content-Type': 'application/json',})};

const CREATE_ACTION = "create";
const UPDATE_ACTION = "update";
const REMOVE_ACTION = "destroy";

@Injectable()
export class ApiService extends BehaviorSubject<any[]> {

  constructor(private http: HttpClient) {
    super([]);
  }


  private apiUrl = `${environment.api.baseUrl}/ModuleApi`;
  private data: any[] = [];

  public read(moduleId: number) {
    if (this.data.length) {
      return super.next(this.data);
    }
    this.http.get<ApiResult>(this.apiUrl + '/GetModuleApis/' + moduleId, httpOptions)
      .pipe(
        tap((data) => {
          this.data = data.resultData;
        })
      )
      .subscribe((data) => {
        super.next(data.resultData);
      });
    // this.fetch(moduleId)
    //   .pipe(
    //     tap((data) => {
    //       this.data = data;
    //     })
    //   )
    //   .subscribe((data) => {
    //     super.next(data);
    //   });
  }

  // private fetch(moduleId: number, action: string = "", data?: any): Observable<any[]> {
  //   return this.http
  //     .jsonp(
  //       `https://demos.telerik.com/kendo-ui/service/Products/${action}?${this.serializeModels(
  //         data
  //       )}`,
  //       "callback"
  //     )
  //     .pipe(map((res) => <any[]>res));
  // }

  private serializeModels(data?: any): string {
    return data ? `&models=${JSON.stringify([data])}` : "";
  }

  //----------------------------------------------------------------------------
  public getAll(moduleId: number) {

    return this.http.get<ApiResult>(this.apiUrl + '/GetModuleApis/' + moduleId, httpOptions);
  }


  public save(data: any) {
    this.reset();
    return this.http.post<ApiResult>(this.apiUrl, JSON.stringify([data]), httpOptions);
  }


  public remove(data: any) {
    this.reset();
    return this.http.delete(this.apiUrl + "/" + data);
  }

  private reset() {
    this.data = [];
  }
}

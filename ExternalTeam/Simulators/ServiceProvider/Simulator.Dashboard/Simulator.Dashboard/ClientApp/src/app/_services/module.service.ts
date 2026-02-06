import {Injectable} from '@angular/core';
import {tap, map, catchError} from 'rxjs/operators';
import {Module, ModuleResult} from "../_models/module";
import {environment} from '../../environments/environment';
import {HttpClient, HttpHeaders} from '@angular/common/http';
import {Observable, BehaviorSubject, throwError} from 'rxjs';

const httpOptions = {headers: new HttpHeaders({'Content-Type': 'application/json',})};

@Injectable()
export class ModuleService extends BehaviorSubject<any[]> {


  public apiUrl = `${environment.api.baseUrl}/Module`; // URL to web api


  constructor(private http: HttpClient) {
    super([])
  }


  private data: any[] = [];

  public save(data: any) {
    this.reset();
    let dataArray = JSON.stringify([data]);

    return this.http.post<ModuleResult>(this.apiUrl, dataArray, httpOptions).pipe(
      map((cd: ModuleResult) => {
        return cd;
      }), catchError(() => {
        return throwError('not found!');
      })
    );


  }

  public read() {
    if (this.data.length) {
      return super.next(this.data);
    }
    this.fetch()
      .pipe(
        tap(data => {
          this.data = data;
        })
      )
      .subscribe(data => {
        super.next(data);
      });
  }

  private fetch(action: string = "", data?: any): Observable<any[]> {
    return this.http
      .jsonp(
        ``,
        "callback"
      )
      .pipe(map((res) => <any[]>res));
  }


  public remove(data: any) {
    this.reset();
    return this.http.delete(this.apiUrl + "/" + data).pipe(
      map((result) => {
        return result;
      }), catchError(() => {
        return throwError('Result not found!');
      })
    );
  }

  public getAll() {
    return this.http.get<ModuleResult>(this.apiUrl, httpOptions).pipe(
      map((result: ModuleResult) => {
        return result;
      }), catchError(() => {
        return throwError('result not found!');
      })
    );
  }

  private reset() {
    this.data = [];
  }
}

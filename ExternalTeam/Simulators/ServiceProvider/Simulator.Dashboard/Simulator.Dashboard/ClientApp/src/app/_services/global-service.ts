import {BehaviorSubject, throwError} from "rxjs";
import {environment} from "../../environments/environment";
import {HttpClient, HttpHeaders} from "@angular/common/http";
import {catchError, map} from "rxjs/operators";

export class GlobalService<T> extends BehaviorSubject<any[]> {
  public apiUrl = environment.api.baseUrl; // URL to web api

  constructor(private http: HttpClient) {
    super([])
  }


  private data: any[] = [];

  public getById<T>(controllerName: string, id: number) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    let url = `${this.apiUrl}/${controllerName}/${id}`;
    return this.http.get<T>(url, httpOptions).pipe(
      map((result: T) => {
        return result;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public getByIdItem<T>(controllerName: string, id: number) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")},
      ),
      responseType: 'blob' as 'json'
    }
    let url = `${this.apiUrl}/${controllerName}/${id}`;
    return this.http.get<T>(url, httpOptions).pipe(
      map((result: T) => {
        return result;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }
public getModuleApisByModuleId<T>(controllerName: string, id: number){
  let httpOptions = {
    headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")},
    ),
    responseType: 'blob' as 'json'
  }
  let url = `${this.apiUrl}/${controllerName}/${id}`;
  return this.http.get<T>(url, httpOptions).pipe(
      map((result: T) => {
        return result;
      }), catchError(selector => {
        return throwError(selector);
      })
  );
}
  public save<T>(data: any, controllerName: string) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    this.reset();
    return this.http.post<T>(`${this.apiUrl}/${controllerName}`, data, httpOptions).pipe(
      map((cd: T) => {
        return cd;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public delete<T>(id: any, controllerName: string) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    this.reset();
    return this.http.delete<T>(`${this.apiUrl}/${controllerName}${id}`, httpOptions).pipe(
      map((cd: T) => {
        return cd;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public post<T>(controllerName: string, data: any, responseType: any = null) {

    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      ),

      responseType: responseType
    };
    this.reset();
    return this.http.post<T>(`${this.apiUrl}/${controllerName}`, data, httpOptions).pipe(
      map((cd: T) => {
        return cd;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public getAll<T>(controllerName: string) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    let url = `${this.apiUrl}/${controllerName}`;
    return this.http.get<T>(url, httpOptions).pipe(
      map((result: T) => {
        return result;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public remove(data: any, controllerName: string) {
    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    this.reset();
    return this.http.delete(`${this.apiUrl}/${controllerName}/${data}`, httpOptions).pipe(
      map((result) => {
        return result;
      }), catchError(selector => {
        return throwError(selector);
      })
    );
  }

  public fetch(scenarioId?: any, controllerName?: string) {

    let httpOptions = {
      headers: new HttpHeaders(
        {'Content-Type': 'application/json', 'authorization': "Bearer " + localStorage.getItem("jwt")}
      )
    }
    let getAllUrl = `${this.apiUrl}/${controllerName}/${scenarioId}`;
    return this.http.get(getAllUrl, httpOptions).toPromise()

  }

  private reset() {
    this.data = [];
  }

}

import { Injectable } from '@angular/core';
import {HttpClient, HttpRequest, HttpEvent, HttpHeaders} from '@angular/common/http';
import { Observable } from 'rxjs';
import {ApiResult} from "../_models/api";
import {environment} from "../../environments/environment";
import {HarimResultComponent} from "../harim-result/harim-result.component";
import {HarimResult} from "../_models/harim-response";
import {GlobalService} from "../_services/global-service";

@Injectable({
  providedIn: 'root'
})
export class UploadFileService {

  private baseUrl = 'http://10.100.8.22:12111';

  constructor(private globalService: GlobalService<ApiResult>,private http: HttpClient) { }

  upload(file: File): Observable<HttpEvent<any>> {
    let formData = new FormData();
    formData.append('file', file);

    const req = new HttpRequest('POST',`${this.baseUrl}/SimulatorApi/ModuleApi/ImportModuleApi`, formData,  {
      reportProgress: true,
      responseType: 'json',
      headers: new HttpHeaders({'Authorization': "Bearer " + localStorage.getItem("jwt")})
    });
    return this.http.request(req);

  }

  getFiles(): Observable<any> {
    return this.http.get(`${this.baseUrl}/SimulatorApi/ModuleApi/ImportModuleApi`);
  }
}

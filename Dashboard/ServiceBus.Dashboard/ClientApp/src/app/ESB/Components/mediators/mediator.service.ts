import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { MediatorModel } from "../../../shared/models/mediator/mediator.model";
import { AddMediatorModel } from "../../../shared/models/mediator/addMediator.model";
import { UpdateMediatorModel } from "../../../shared/models/mediator/updateMediator.model";
import { HttpClient } from "@angular/common/http";


@Injectable()
export class MediatorService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getMediatorList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators')
      .map((response: any) => {
        const data: MediatorModel[] = response;
        return data;
      });
  }

  public getMediatorWithMediatorTypeList(mediatorType: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators/withMediatorType/' + mediatorType.toString()) 
      .map((response: any) => {
        const data: MediatorModel[] = response;
        return data;
      });
      
  }

  public getMediator(id: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators/' + id)
      .map((response: any) => {
        const data: MediatorModel = response;
        return data;
      });
  }

  public insertMediator(mediatorModel: AddMediatorModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/mediators', mediatorModel)
      .map((response: any) => {
        const data: MediatorModel = response;
        return data;
      }
      );
  }


  public updateMediator(mediatorModel: UpdateMediatorModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/mediators', mediatorModel)
      .map((response: any) => {
        const data: MediatorModel = response;
        return data;
      }
      );
  }

  public deleteMediator(mediatorId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/mediators/' + mediatorId)
  }

  downloadFile() {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/mediators/downloadMediatorsFile')
      .map((response: any) =>
        new Blob([JSON.stringify(response)], { type: 'text/plain' }
      ))
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

  importFile(files): Observable<any> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/mediators/importMediatorFile', formData);
  }

  transferFile(files): Observable<any> {
    const formData = new FormData();
    for (let file of files)
      formData.append('file', file);
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/mediators/transferFile', formData);
  }

  //saveFile(files) {
  //  const formData = new FormData();
  //  for (let file of files)
  //    formData.append('file', file);
  //  return this.httpClient.put(super.getApplicationServiceUrl() + '/api/mediators/saveFile', formData);
  //}
}
export function decodeUtf8(arrayBuffer) {
  var result = "";
  var i = 0;
  var c = 0;
  var c1 = 0;
  var c2 = 0;
  var c3 = 0;

  var data = new Uint8Array(arrayBuffer);

  // If we have a BOM skip it
  if (data.length >= 3 && data[0] === 0xef && data[1] === 0xbb && data[2] === 0xbf) {
    i = 3;
  }

  while (i < data.length) {
    c = data[i];

    if (c < 128) {
      result += String.fromCharCode(c);
      i++;
    } else if (c > 191 && c < 224) {
      if (i + 1 >= data.length) {
        throw "UTF-8 Decode failed. Two byte character was truncated.";
      }
      c2 = data[i + 1];
      result += String.fromCharCode(((c & 31) << 6) | (c2 & 63));
      i += 2;
    } else {
      if (i + 2 >= data.length) {
        throw "UTF-8 Decode failed. Multi byte character was truncated.";
      }
      c2 = data[i + 1];
      c3 = data[i + 2];
      result += String.fromCharCode(((c & 15) << 12) | ((c2 & 63) << 6) | (c3 & 63));
      i += 3;
    }
  }
  return result;
}

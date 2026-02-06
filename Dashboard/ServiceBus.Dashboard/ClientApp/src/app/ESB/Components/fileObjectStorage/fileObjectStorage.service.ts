import { Injectable, Input } from "@angular/core";
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { FileObjectModel } from "../../../shared/models/fileObject/fileObject.model";
import { ToastrService } from "ngx-toastr";
import { decodeUtf8 } from "../../../shared/common/utility";


@Injectable()
export class FileObjectStorageService extends BaseService {

    constructor(private httpClient: HttpClient) {
        super();
    }

    getPaths(): Observable<string[]> {
        return this.httpClient.get<string[]>(super.getApplicationServiceUrl() + '/api/ObjectStorage/path')
            .map(
                (response: any) => {
                    const data: string[] = response;
                    return data;
                }
            );
    }

    getVersions(): Observable<string[]> {
        return this.httpClient.get<string[]>(super.getApplicationServiceUrl() + '/api/ObjectStorage/version')
            .map(
                (response: any) => {
                    const data: string[] = response;
                    return data;
                }
            );
    }

    getFiles(filename: string, path: string, version: string): Observable<FileObjectModel[]> {
        return this.httpClient.get<FileObjectModel[]>(super.getApplicationServiceUrl() + '/api/ObjectStorage?path=' + path + '&version=' + version)
            .map(
                (response: any) => {
                    const data: FileObjectModel[] = response;
                    return data;
                }
            );
    }

    removeFiles(ids: number[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ObjectStorage/remove', ids)
            .map(
                (response: any) => {
                    return response;
                }
            );
    }

    downloadItems(ids: number[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ObjectStorage/download', ids, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/zip' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    downloadItemsToQuery(ids: number[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/ObjectStorage/downloadquery', ids, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/zip' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }
}

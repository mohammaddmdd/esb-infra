import { Injectable } from "@angular/core";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { QueueExecutorZoneModel } from "../../../shared/models/queueExecutorZone/QueueExecutorZone.model";

@Injectable()
export class QueueExecutorZoneService extends BaseService {
  constructor(private httpClient: HttpClient) {
    super();
  }

  public getExecutorZones(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/QueueExecutorZone/');
  }

  public createExecutorZone(queueExecutorZoneModel: QueueExecutorZoneModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/QueueExecutorZone/', queueExecutorZoneModel);
  }

  public updateExecutorZone(id: number, queueExecutorZoneModel: QueueExecutorZoneModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/QueueExecutorZone/' + id, queueExecutorZoneModel);
  }

  public deleteExecutorZone(queueExecutorZoneId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/QueueExecutorZone/' + queueExecutorZoneId);
  }

}
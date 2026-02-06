import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { QueueExecutorZoneModel } from "../../../shared/models/queueExecutorZone/QueueExecutorZone.model";
import { QueueExecutorZoneService } from "./queueExecutorZone.service";

@Injectable()
export class QueueExecutorZoneManagement {

  constructor(private queueExecutorZoneService: QueueExecutorZoneService) {
  }

  public getExecutorZones(): Observable<QueueExecutorZoneModel[]> {
    return this.queueExecutorZoneService.getExecutorZones();
  }

  public createExecutorZone(queueExecutorZoneModel: QueueExecutorZoneModel): Observable<any> {
    return this.queueExecutorZoneService.createExecutorZone(queueExecutorZoneModel);
  }

  public updateExecutorZone(id: number, queueExecutorZoneModel: QueueExecutorZoneModel): Observable<any> {
    return this.queueExecutorZoneService.updateExecutorZone(id, queueExecutorZoneModel);
  }

  public deleteExecutorZone(clientId: number): Observable<any> {
    return this.queueExecutorZoneService.deleteExecutorZone(clientId);
  }
}
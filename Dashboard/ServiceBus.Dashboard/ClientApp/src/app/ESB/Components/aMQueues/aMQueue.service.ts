import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { AMQueueModel } from "../../../shared/models/aMQueue/aMQueue.model";
import { BaseService } from "../../../shared/services/base.service";
import { AddOrUpdateAMQueueModel } from "../../../shared/models/aMQueue/addOrUpdateAMQueue.model";


@Injectable()
export class AMQueueService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getAMQueueList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/aMQueues')
      .map((response: any) => {
        const data: AMQueueModel[] = response;
        return data;
      });
  }

  public insertAMQueue(aMQueueModel: AddOrUpdateAMQueueModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/aMQueues', aMQueueModel)
      .map((response: any) => {
        const data: AMQueueModel = response;
        return data;
      }
      );
  }

  public updateAMQueue(aMQueueModel: AMQueueModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/aMQueues', aMQueueModel)
      .map((response: any) => {
        const data: AMQueueModel = response;
        return data;
      }
      );
  }

  public deleteAMQueue(aMQueueId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/aMQueues/' + aMQueueId)
  }

}

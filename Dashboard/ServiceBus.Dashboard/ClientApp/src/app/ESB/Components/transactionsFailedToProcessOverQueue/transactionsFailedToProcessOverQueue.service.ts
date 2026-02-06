import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { TransactionsFailedToProcessOverQueueModel } from "../../../shared/models/transactionsFailedToProcessOverQueue/transactionsFailedToProcessOverQueue.model";



@Injectable()
export class TransactionsFailedToProcessOverQueueService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }


  public getTransactionsFailedToProcessOverQueueList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/transactionsFailedToProcessOverQueue')
      .map((response: any) => {
        const data: TransactionsFailedToProcessOverQueueModel = response;
        return data;
      });
  }


  sendToQueue(model: number[]): Observable<any> {
    return this.httpClient.post<number[]>(super.getApplicationServiceUrl() + '/api/transactionsFailedToProcessOverQueue/', model);
  }

  public detailTransactionsFailedToProcessOverQueue(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/transactionsFailedToProcessOverQueue/' + id)
  }

  showPreview(from: Date, to: Date): Observable<TransactionsFailedToProcessOverQueueModel[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/transactionsFailedToProcessOverQueue/preview/' + from.toDateString() + '/' + to.toDateString())
      .map((response: any) => {
        const data: TransactionsFailedToProcessOverQueueModel[] = response;
        return data;
      }
      );
  }

}

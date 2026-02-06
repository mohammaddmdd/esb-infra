import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { CircuitbreakeStateChangeHistoryModel } from "../../../shared/models/circuitBreaker/circuitbreakeStateChangeHistory.model";
import { CurrentCircuitBreakerStateModel } from "../../../shared/models/circuitBreaker/currentCircuitBreakerState.model";



@Injectable()
export class CircuitBreakerService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  public getCurrentCircuitBreakerStateList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/circuitBreaker/getCurrentCircuitBreakerStates')
      .map((response: any) => {
        const data: CurrentCircuitBreakerStateModel[] = response;
        return data;
      });
  }

  public getCircuitbreakeStateChangeHistoryList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/circuitBreaker/getCircuitbreakeStateChangeHistorys')
      .map((response: any) => {
        const data: CircuitbreakeStateChangeHistoryModel = response;
        return data;
      });
  }

  public detailCircuitbreakeStateChangeHistory(circuitBreakerId: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/circuitBreaker/detailCircuitbreakeStateChangeHistory/' + circuitBreakerId)
  }

  public closeCircuitManually(circuitId: any): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/circuitBreaker/closeCircuitManually', { "circuitId": circuitId} )
  }

  public deleteThrottle(circuitBreakerId: string): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/circuitBreaker/' + circuitBreakerId)
  }

  public reloadThrottle(circuitBreakerId: string): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/circuitBreaker/' + circuitBreakerId)
  }

  showPreview(from: Date, to: Date): Observable<CircuitbreakeStateChangeHistoryModel[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/circuitBreaker/preview/' + from.toDateString() + '/' + to.toDateString())
      .map((response: any) => {
        const data: CircuitbreakeStateChangeHistoryModel[] = response;
        return data;
      }
      );
  }

}

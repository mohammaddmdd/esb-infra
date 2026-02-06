import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { CircuitbreakeStateChangeHistoryModel } from "../../../shared/models/circuitBreaker/circuitbreakeStateChangeHistory.model";
import { CurrentCircuitBreakerStateModel } from "../../../shared/models/circuitBreaker/currentCircuitBreakerState.model";
import { ThrottleModel } from "../../../shared/models/throttle/throttle.model";
import { CircuitBreakerService } from "./circuitBreaker.service";

@Injectable()
export class CircuitBreakerManagment {

  constructor(private circuitBreakerService: CircuitBreakerService) {
  }

  public getCircuitbreakeStateChangeHistoryList(): Observable<CircuitbreakeStateChangeHistoryModel[]> {
    return this.circuitBreakerService.getCircuitbreakeStateChangeHistoryList().map((data) => {
      let list: CircuitbreakeStateChangeHistoryModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castCircuitbreakeStateChangeHistoryModelToViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getCurrentCircuitBreakerStateList(): Observable<CurrentCircuitBreakerStateModel[]> {
    return this.circuitBreakerService.getCurrentCircuitBreakerStateList().map((data) => {
      let list: CurrentCircuitBreakerStateModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castCurrentCircuitBreakerStateModelToViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public detailCircuitbreakeStateChangeHistory(id: number): Observable<any> {
    return this.circuitBreakerService.detailCircuitbreakeStateChangeHistory(id).map((data) => { return data; });
  }
  public closeCircuitManually(id: string): Observable<any> {
    return this.circuitBreakerService.closeCircuitManually(id).map((data) => { return true; });
  }


  public deleteThrottle(id: string): Observable<any> {
    return this.circuitBreakerService.deleteThrottle(id).map((data) => { return true; });
  }

  public reloadThrottle(id: string): Observable<any> {
    return this.circuitBreakerService.reloadThrottle(id).map((data) => { return true; });
  }


  public showPreview(from: Date, to: Date): Observable<CircuitbreakeStateChangeHistoryModel[]> {
    return this.circuitBreakerService.showPreview(from, to).map((data) => { return data; });
  }


  private castCircuitbreakeStateChangeHistoryModelToViewModel(CircuitbreakeStateChangeHistoryModel) {
    let item: CircuitbreakeStateChangeHistoryModel = CircuitbreakeStateChangeHistoryModel;
    return item;
  }

  private castCurrentCircuitBreakerStateModelToViewModel(CurrentCircuitBreakerStateModel) {
    let item: CurrentCircuitBreakerStateModel = CurrentCircuitBreakerStateModel;
    return item;
  }

}

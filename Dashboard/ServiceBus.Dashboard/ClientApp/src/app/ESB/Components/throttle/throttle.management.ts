import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { ThrottleService } from "./throttle.service";
import { ThrottleModel } from "../../../shared/models/throttle/throttle.model";

@Injectable()
export class ThrottleManagment {

  constructor(private throttleService: ThrottleService) {
  }

  public getThrottleList(): Observable<ThrottleModel[]> {
    return this.throttleService.getThrottleList().map((data) => {
      let list: ThrottleModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castThrottleModelToThrottleViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getThrottle(id: string): Observable<ThrottleModel> {
    return this.throttleService.getThrottle(id).map((data) => {
      let item: ThrottleModel = this.castThrottleModelToThrottleViewModel(data);
      return item;
    });
  }

  public downloadThrottle(id: string) {
    return this.throttleService.downloadThrottleFile(id).map((data) => {
      return data;
    });
  }

  public deleteThrottle(id: string): Observable<any> {
    return this.throttleService.deleteThrottle(id).map((data) => { return true; });
  }

  public reloadThrottle(id: string): Observable<any> {
    return this.throttleService.reloadThrottle(id).map((data) => { return true; });
  }

  public backupThrottle(): Observable<any> {
    return this.throttleService.backupThrottle().map((data) => { return true; });
  }

  private castThrottleModelToThrottleViewModel(AppSettingModel) {
    let item: ThrottleModel = AppSettingModel;
    return item;
  }

}

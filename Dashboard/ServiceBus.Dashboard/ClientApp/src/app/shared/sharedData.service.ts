import { Injectable } from "@angular/core";
import { BehaviorSubject, Subject } from "rxjs";
import { Observable } from "rxjs/Observable";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { BaseService } from "../shared/services/base.service";
import { UserAccess } from "./models/role/userAccess.model";
import { ActionModel } from "./models/role/action.model";

@Injectable()
export class SharedDataService extends BaseService {

  private dataSource = new BehaviorSubject({});
  private userAccessListDataSource = new BehaviorSubject<UserAccess>({ isAdmin: false, actions: [], isAccessToConfigOperation: false });
  currentData = this.dataSource.asObservable();
  currentUserAccessData = this.userAccessListDataSource.asObservable();
  constructor(private httpClient: HttpClient) {
    super();
  }

  putData(data: any) {
    this.dataSource.next(data);
  }

  putUserAccessData(data: UserAccess) {
    this.userAccessListDataSource.next(data);
  }

  public getUserAccessList(): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/roles/getUserAccesses')
      .map((response: any) => {
        const data: UserAccess[] = response;
        return data;
      });
  }
}

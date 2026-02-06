import { HttpClient, HttpHeaders } from "@angular/common/http";
import { Headers, RequestOptions } from "@angular/http";
import { ToastrService } from "ngx-toastr";
import { Observable } from "rxjs";
import { environment } from "../../../environments/environment";

export class BaseService {

  private settingModel: SettingModel = new SettingModel();
  private fileName = "assets/setting.json";


  getApplicationServiceUrl(): string {
    if (environment.production && this.getUpdateState())
      return sessionStorage.getItem('applicationServiceUrl');

    return environment.applicationServiceUrl;
  }


  getUpdateState(): boolean {
    if (environment.production)
      return sessionStorage.getItem('updated') == true.toString();

    return environment.updated;
  }

  getProduction(): boolean {
    return environment.production;
    //return true;

  }


  getApplicationBankName(): string {
    if (environment.production && this.getUpdateState())
      return sessionStorage.getItem('applicationBankName');

    return environment.applicationBankName;
  }

  getOauthRedirectUrl(): string {
    if (environment.production && !this.getUpdateState())
      return sessionStorage.getItem('oAuthRedirectUrl');

    return environment.oAuthRedirectUrl;
  }

  getRequestOptions() {
    let header = new Headers({
      "Content-Type": "application/json",
      "Accept": "application/json",
      "Authorization": `Bearer ` + sessionStorage.getItem('currentUser')
    });

    let options = new RequestOptions({
      headers: header,
    });
    return options;
  }

  getRequestUploadOptions() {
    let header = new Headers({
      "Content-Type": "api/upload",
      "Accept": "application/json",
    });

    let options = new RequestOptions({
      headers: header,
    });
    return options;
  }

  getRequestOptionsClient() {
    let header = new HttpHeaders({
      "Content-Type": "application/json",
      "Accept": "application/json",
      //"Authorization": `Bearer ` + sessionStorage.getItem('currentUser')
    });

    let options = {
      headers: header
    };
    return options;
  }

  
  public setSettingObservable(httpClient: HttpClient, toastr: ToastrService): Observable<any> {
    try {
      return httpClient.get(this.fileName)
        .catch(res => {
          toastr.error("Error in reading setting.json");
          return Observable.throw(res);
        })
        .map((response: any) => {
          this.settingModel = Object.assign(new SettingModel(), response);

          if (!this.settingModel.applicationServiceUrl || !this.settingModel.applicationBankName || !this.settingModel.oAuthRedirectUrl) {
            toastr.error("One of setting is empty.");
            return Observable.throw(null);
          }

          this.settingModel.setBaseService();
          return response;
        });

    } catch (e) {
      Observable.throw(e);

    }
  }

  public setSetting(httpClient: HttpClient, toastr: ToastrService) {
    try {
      if (this.getProduction() && !this.getUpdateState()) {
        this.setSettingObservable(httpClient, toastr)
          .subscribe(res => { },
            (e) => {
              Observable.throw(e);
            }
          )


      }
    } catch (e) {
      Observable.throw(e);

    }
  }
}



class SettingModel {
  applicationServiceUrl: string;
  applicationBankName: string;
  oAuthRedirectUrl: string;
  setBaseService() {
    environment.applicationServiceUrl = this.applicationServiceUrl;
    environment.applicationBankName = this.applicationBankName;
    environment.oAuthRedirectUrl = this.oAuthRedirectUrl;
    environment.updated = true;

    sessionStorage.setItem('applicationServiceUrl', this.applicationServiceUrl);
    sessionStorage.setItem('applicationBankName', this.applicationBankName);
    sessionStorage.setItem('oAuthRedirectUrl', this.oAuthRedirectUrl);
    sessionStorage.setItem('updated', true.toString());
    
  }
}

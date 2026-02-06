import { Injectable } from '@angular/core';
import {BehaviorSubject, Observable, of} from 'rxjs';
import {AppSettings} from "../shared/appsettings";

@Injectable()
export class AppSettingsService extends BehaviorSubject<any[]>{
  getSettings(): Observable<AppSettings> {
    let settings = new AppSettings();
    return of<AppSettings>(settings);
  }
}

import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber, getUniqueId, sortByRowNumberDescending } from "../../../shared/common/utility";
import { AppSettingService } from "./appSetting.service";
import { AppSettingViewModel } from "../../../shared/models/appSetting/appSettingView.model";
import { AddAppSetting } from "../../../shared/models/appSetting/addAppSetting.model";
import { UpdateAppSetting } from "../../../shared/models/appSetting/updateAppSetting.model";
import { TextModel } from "../../../shared/models/appSetting/text.model";

@Injectable()
export class AppSettingManagment {

  constructor(private appSettingService: AppSettingService) {
  }

  public getAppSettingList(): Observable<AppSettingViewModel[]> {
    return this.appSettingService.getAppSettingList().map((data) => {
      let list: AppSettingViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castAppSettingModelToAppSettingViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }

  public getAppSetting(id: string): Observable<AppSettingViewModel> {
    return this.appSettingService.getAppSetting(id).map((data) => {
      let item: AppSettingViewModel = this.castAppSettingModelToAppSettingViewModel(data);
      return item;
    });
  }

  public insertAppSetting(AppSettingView: AppSettingViewModel): Observable<AppSettingViewModel> {
    let addAppSettingModel: AddAppSetting = AppSettingView;
    return this.appSettingService.insertAppSetting(addAppSettingModel).map((data) => {
      let item: AppSettingViewModel = this.castAppSettingModelToAppSettingViewModel(data);
      return item;
    });
  }

  public updateAppSetting(AppSettingView: AppSettingViewModel): Observable<AppSettingViewModel> {
    let updateAppSetting: UpdateAppSetting = AppSettingView;
    return this.appSettingService.updateAppSetting(updateAppSetting).map((data) => {
      let item: AppSettingViewModel = this.castAppSettingModelToAppSettingViewModel(data);
      return item;
    });
  }

  public deleteAppSetting(id: string): Observable<any> {
    return this.appSettingService.deleteAppSetting(id).map((data) => { return true; });
  }

  private castAppSettingModelToAppSettingViewModel(AppSettingModel) {
    let item: AppSettingViewModel = AppSettingModel;
    return item;
  }

  public encryptRsa(textModel: TextModel): Observable<string> {
    //let updateAppSetting: UpdateAppSetting = AppSettingView;
    return this.appSettingService.encryptRsa(textModel).map((data) => {
      let item: string = data;
      return item;
    });
  }

}

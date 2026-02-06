import { Injectable, HostListener } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { PaginationConfiguration } from "./models/paginationConfiguration.model";
import { getPaginationConfiguration, sortByRowNumberDescending, isListEmpty } from "./common/utility";
import { ConstItem } from "./common/constItems";
import { TranslateService } from "@ngx-translate/core";
import { lang } from "jalali-moment";
import { BaseModel } from "./models/base.Model";
import { ComponentCanDeactivateInterface } from "./core/componentCanDeactivate.interface";
import { LanguageManagerService } from "./services/languageManager.service";
import { environment } from "../../environments/environment";

@Injectable()
export abstract class BaseComponent implements ComponentCanDeactivateInterface {

  hasChanges(): boolean {
    return this.getIsComponentDirty();
  }

  private isLoading: boolean;
  private paginationConfig: PaginationConfiguration;

  public abstract getIsComponentDirty(): boolean;

  constructor(private toaster: ToastrService, private languageManager: LanguageManagerService) {
    this.paginationConfig = this.getPagingConfiguration('advanced', 10, 10, true);
  }

  public getToastr(): ToastrService {
    return this.toaster;
  }

  public getIsLoading(): boolean {
    return this.isLoading;
  }

  public setIsLoading(val: boolean): void {
    this.isLoading = val;
  }

  public getPaginationConfig(): PaginationConfiguration {
    return this.paginationConfig;
  }

  public getNoRecourdFoundMessage(): string {
    return this.languageManager.GetInfo_NoRecordFoundMessage();
  }

  public getLanguageManager(): LanguageManagerService {
    return this.languageManager;
  }

  public resetEditModeForList(list: any[]) {
    list.forEach(obj => obj.isEditMode = false);
  }

  public hasAnyEditModeItemInList(list: any[]) {

    if (list) {
      for (let i = 0; i < list.length; i++) {
        if (list[i].isEditMode == true) {
          return true;
        }
      }
      return false;
    }
    return false;
  }

  public validateEditModeItemInList(list: any[]) {
    if (this.hasAnyEditModeItemInList(list)) {
      this.getToastr().error(this.getLanguageManager().getError_ThereIsARecordInEditMode());
      return false;
    }
    return true;
  }

  public checkEditMode(editedRowIndex: number) {
    if (editedRowIndex!=null && editedRowIndex >= 0) {
      this.getToastr().error(this.getLanguageManager().getError_ThereIsARecordInEditMode());
      return true;
    }
    return false;
  }

  public pushAndOrderInList(list: BaseModel[], item: BaseModel) {
    if (isListEmpty(list))
      item.rowNumber = 1;
    else {
      let maxRowNumber = Math.max.apply(Math, list.map(function (o) { return o.rowNumber; }));
      item.rowNumber = maxRowNumber + 1;
    }
    list.push(item);
    sortByRowNumberDescending(list);
   
  }

  public getPagingConfiguration(id: string, itemPerPage: number, maxSize: number, directionLinks: boolean) {

    let config: PaginationConfiguration = new PaginationConfiguration();
    config.config = {
      id: id,
      itemsPerPage: itemPerPage,
      currentPage: 1
    }
    config.labels = {
      previousLabel: '',
      nextLabel: '',
      screenReaderPaginationLabel: '',
      screenReaderPageLabel: '',
      screenReaderCurrentLabel: ''
    }
    config.directionLinks = directionLinks;
    config.maxSize = maxSize;
    config.responsive = true;
    config.autoHide = false;
    config.filter = '';
    return config;
  }

  getOauthRedirectUrl(): string {
    return environment.oAuthRedirectUrl;
  }

}

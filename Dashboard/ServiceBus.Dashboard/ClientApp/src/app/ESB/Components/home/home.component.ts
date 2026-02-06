import { Component, ViewChild } from "@angular/core";
import { TranslateService } from "@ngx-translate/core";
import { ToastrService } from "ngx-toastr";
import { Location } from '@angular/common';
import { BaseComponent } from "../../../shared/base.component";
import { MenuComponent } from "../../../shared/template/menu/menu.component";
import { environment } from "../../../../environments/environment";
import { LanguageManagerService } from "../../../shared/services/languageManager.service";
import { Router } from "@angular/router";
import { forEach } from "@angular/router/src/utils/collection";
import { clearState, showState } from "../../../shared/common/utility";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { ZoneTypeEnum } from "../../../shared/models/enum/zoneType.enum";



@Component({
  selector: 'esb-home',
  templateUrl: './home.component.html'
})
export class HomeComponent extends BaseComponent {
  public componentName: string = "Home";

  public searchInput = '';
  public IsHiddenSettings = true;
  @ViewChild('menu') menuComponent: MenuComponent;
  public url = environment.applicationServiceUrl;
  public userName = sessionStorage.getItem('currentUserName');

  public getIsComponentDirty(): boolean {
    return false;
  }
    constructor(private translateServiceParameter: TranslateService, private location: Location, private toasterPara: ToastrService,
        private langManager: LanguageManagerService, private router: Router, private httpClient: HttpClient,
        private baseService: BaseService, private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, langManager);
    zoneTypeEnum.init(null);

    baseService.setSetting(httpClient, toasterPara);
  }

  public switchLanguage(language: string) {
    this.translateServiceParameter.use(language);
  }

  public goBack() {
    this.location.back();
  }

  public displayBackButton(): boolean {
    return !this.location.isCurrentPathEqualTo("");
  }

  public onSearch() {
    this.menuComponent.searchMenuList(this.searchInput);
  }

  public goHomePage() {
    this.router.navigate(['/home/']);
    clearState();
    //showState();
  }

  public goChangeAccountInfoPage() {
    this.router.navigate(['/changeAccountInfo/']);
  }

  public goResetPassPage() {
    this.router.navigate(['/resetPass/']);
  }

  public onClickSettingOptions() {
    this.IsHiddenSettings = !this.IsHiddenSettings;
  }

  public goLogInPage() {
    sessionStorage.removeItem('currentUser');
    sessionStorage.removeItem('currentUserName');
    sessionStorage.removeItem('updated');
    this.router.navigate(['/login/']);
    clearState();
    //showState();
  }

}

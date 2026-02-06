import { HttpClient } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from "ngx-toastr";
import { environment } from '../../../../environments/environment';
import { BaseComponent } from "../../../shared/base.component";
import { cloneObject, handleException } from "../../../shared/common/utility";
import { LanguageManagerService } from "../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../shared/sharedData.service";
import { MenuModel } from '../../models/menu.model';
import { UserAccess } from '../../models/role/userAccess.model';


@Component({
  selector: 'esbMenu',
  templateUrl: './menu.component.html',
})

export class MenuComponent extends BaseComponent implements OnInit {

  public componentName: string = "Menu";
  public menuList: MenuModel[];
  public AccessibleMenuList: MenuModel[];
  public menuListConst: MenuModel[] = [];
  public userAccessList: UserAccess;
  public GetBranchesText = "GetBranches";
  public ContradictionText = "Contradiction";

  public isExpanded = false;

  constructor(private shareService: SharedDataService, private _router: Router, private toasterPara: ToastrService, languageManagerParameter: LanguageManagerService,
    private httpClient: HttpClient) {
    super(toasterPara, languageManagerParameter);

    shareService.setSetting(httpClient, toasterPara);

  }

  ngOnInit(): void {

    this.getUserAccessList();
  }
  
  public getIsComponentDirty(): boolean {
    return false;
  }

  getSubMenu(menu: MenuModel) {
    return this.menuList.filter(menuItem => menuItem.parentId == menu.id);
  }


  getUserAccessList() {
    super.setIsLoading(true);
    this.shareService.getUserAccessList().subscribe(
      (response) => {
        this.userAccessList = null;
        if (response) {
          this.userAccessList = response;
          this.shareService.putUserAccessData(this.userAccessList);
          this.fillMenu();
          //if (this.userAccessList.isAdmin && (this.userAccessList.actions.findIndex(x => x.id == this.GetBranchesText) < 0)) {
          //  this.menuList = this.menuList.filter(x => x.action != this.GetBranchesText);
          //}

          //if ((this.userAccessList.actions.findIndex(x => x.id == this.ContradictionText) < 0)) {
          //  this.menuList = this.menuList.filter(x => x.action != this.ContradictionText);
          //}

          if (!this.userAccessList.isAdmin)
            this.FilterMenu();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  collapse() {
    this.isExpanded = false;
  }

  toggle() {
    this.isExpanded = !this.isExpanded;
  }

  toggleClass(menuItem) {
    menuItem.hasChild = !menuItem.hasChild;
  }

  isRootItem(menuItem: MenuModel) {
    if (menuItem.parentId == -1 || menuItem.parentId == 0)
      return true;
    return false;
  }

  getRootMenuItems() {
    return this.fillMenu().filter(menuItem => this.isRootItem(menuItem));
  }

  public fillMenu(): MenuModel[] {
    this.menuListConst = [];
    //this.menuListConst.push(new MenuModel(1, 'مشتری', '/customers', 'GetCustomers', 'customer showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(2, 'کلاینت', '/clients', 'GetClients', 'client showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(3, 'ماژول', '/modules', 'GetModules', 'module showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(12, 'مدیاتور', '/mediators', 'GetMediators', 'mediator showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(16, 'سرویسهای مدیاتور', '/mediatorApis/0', 'GetModuleApisMediator', 'mediatorApi showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(13, 'عبارات با قاعده', '/regexRolls', 'GetRegexRolls', 'regexRoll showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(14, 'سرویس‌دهندگان', '/endpoints', 'GetEndpoints', 'endpoint showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(4, 'دسترسی', '/subscriptions', 'GetSubscriptions', 'access showIcon', -1, false));
    //if (environment.applicationBankName.toLowerCase() == "sepah") {
    //  this.menuListConst.push(new MenuModel(18, 'دسترسی کلاینت اینفو', '', 'GetClientInfoAccesses', 'clientInfo showIcon', 0, true));
    //  this.menuListConst.push(new MenuModel(19, 'نگاشت دسترسیها', '/clientInfoServiceMappings', 'GetClientInfoServiceMappings', 'clientInfoServiceMappings showIcon', 18, false));
    //  this.menuListConst.push(new MenuModel(20, 'دسترسیهای کلاینت اینفو', '/clientInfoAccesses', 'GetClientInfoAccesses', 'clientInfoAccesses showIcon', 18, false));
    //}

    //this.menuListConst.push(new MenuModel(21, 'اسکوپ', '/scopes', 'GetScopes', 'scope showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(5, 'صورتحساب', '', 'GetInvoices', 'invoice showIcon', 0, true));
    //this.menuListConst.push(new MenuModel(6, 'لیست صورتحساب', '/invoices', 'GetInvoices', 'invoice showIcon', 5, false));
    //this.menuListConst.push(new MenuModel(7, 'قیمت گذاری', '/prices', 'GetSubscriptionApiPrices', 'price showIcon', 5, false));
    //this.menuListConst.push(new MenuModel(8, 'صدور صورتحساب', '/invoices/0', 'CreateInvoice', 'invoice showIcon', 5, false));
    //this.menuListConst.push(new MenuModel(9, 'پیام های سیستم', '/resultMessage', 'GetResultMessage', 'resultMessage showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(17, 'نگاشت پیام ها', '/msgMapping', 'GetMsgMapping', 'msgMapping showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(15, 'نقش ها', '/roles', 'GetRoles', 'roles showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(22, 'قوانین کسب و کار', '', 'GetBusinessRuleTemplateLists', 'businessRule showIcon', 0, true));
    //this.menuListConst.push(new MenuModel(23, 'قالب های قوانین', '/businessRuleTemplates', 'GetBusinessRuleTemplateLists', 'businessRuleTemplate showIcon', 22, false));
    //this.menuListConst.push(new MenuModel(24, 'تعاریف پایه', '/brtPropType_Operator', 'GetBrtPropType_Operator', 'brtPropType_Operator showIcon', 22, false));
    //this.menuListConst.push(new MenuModel(10, 'مدیریت کاربران', '/userManagement', 'GetAccounts', 'userManagement showIcon', -1, false));
    //this.menuListConst.push(new MenuModel(11, 'وضعیت سیستم', '/esbStatus', 'GetHealth', 'systemStatus showIcon', -1, false));


    this.menuListConst.push(new MenuModel(1, 'اطلاعات پایه', '', 'BasicInfo', 'BasicInfo showIcon', 0, true));
    this.menuListConst.push(new MenuModel(11, 'عبارات با قاعده', '/regexRolls', 'GetRegexRolls', 'regexRoll showIcon', 1, false));
    this.menuListConst.push(new MenuModel(12, 'اسکوپ‌ها', '/scopes', 'GetScopes', 'scope showIcon', 1, false));
    this.menuListConst.push(new MenuModel(13, 'سرویس‌دهندگان', '/endpoints', 'GetEndpoints', 'endpoint showIcon', 1, false));
    this.menuListConst.push(new MenuModel(14, 'لیست پیام‌ها', '/resultMessage', 'GetResultMessage', 'resultMessage showIcon', 1, false));
    this.menuListConst.push(new MenuModel(15, 'نگاشت پیام‌ها', '/msgMapping', 'GetMsgMapping', 'msgMapping showIcon', 1, false));
    if (environment.applicationBankName.toLowerCase() == "sepah")
      this.menuListConst.push(new MenuModel(16, 'نگاشت کلاینت اینفو', '/clientInfoServiceMappings', 'GetClientInfoServiceMappings', 'clientInfoServiceMappings showIcon', 1, false));

    //this.menuListConst.push(new MenuModel(17, 'قوانین کسب و کار', '', 'GetBusinessRuleTemplateLists', 'businessRule showIcon', 1, true));
    this.menuListConst.push(new MenuModel(171, 'تعاریف پایه قوانین ', '/brtPropType_Operator', 'GetBrtPropTypes', 'brtPropType_Operator showIcon', 1, false));
    this.menuListConst.push(new MenuModel(172, 'تعریف قالب قوانین', '/businessRuleTemplates', 'GetBusinessRuleTemplates', 'businessRuleTemplate showIcon', 1, false));
    this.menuListConst.push(new MenuModel(18, 'لیست تنظیمات', '/appSettings', 'GetAppSettings', 'appSetting showIcon', 1, false));
    this.menuListConst.push(new MenuModel(19, 'لیست صف‌ها', '/aMQueues', 'GetAMQueues', 'aMQueue showIcon', 1, false));
    this.menuListConst.push(new MenuModel(190, 'لیست رویدادها', '/eventBusTopics', 'GetEventBusTopics', 'eventBusTopics showIcon', 1, false));
    this.menuListConst.push(new MenuModel(191, 'لیست زون ها', '/queueExecutorZones', 'QueueExecutorZone-Create', 'showIcon', 1, false));

    this.menuListConst.push(new MenuModel(2, 'سرویس گیرندگان', '', 'Customers', 'customers showIcon', 0, true));
    this.menuListConst.push(new MenuModel(21, 'مشتری‌ها', '/customers', 'GetCustomers', 'customer showIcon', 2, false));
    this.menuListConst.push(new MenuModel(22, 'کلاینت‌ها', '/clients', 'GetClients', 'client showIcon', 2, false));

    this.menuListConst.push(new MenuModel(3, 'ماژول', '/modules', 'GetModules', 'module showIcon', -1, false));
    this.menuListConst.push(new MenuModel(4, 'مدیاتور', '', 'Meiator', 'Mediato showIcon', 0, true));
    this.menuListConst.push(new MenuModel(41, 'لیست مدیاتورها', '/mediators', 'GetMediators', 'mediator showIcon', 4, false));
    this.menuListConst.push(new MenuModel(42, 'سرویسهای مرتبط', '/mediatorApis/0', 'GetModuleApisMediator', 'mediatorApi showIcon', 4, false));

    this.menuListConst.push(new MenuModel(10, 'CircuitBreaker', '', 'CircuitBreaker', 'CircuitBreaker showIcon', 0, true));
    this.menuListConst.push(new MenuModel(31, 'وضعیت', '/circuitBreaker/currentCircuitBreakerState', 'GetCurrentCircuitBreakerStates', 'customer showIcon', 10, false));
    this.menuListConst.push(new MenuModel(32, 'تاریخچه', '/circuitBreaker/circuitbreakeStateChangeHistory', 'GetCircuitbreakeStateChangeHistorys', 'client showIcon', 10, false));

    this.menuListConst.push(new MenuModel(5, 'دسترسی‌ها', '', 'Subscriptions', 'Subscriptions showIcon', 0, true));
    this.menuListConst.push(new MenuModel(51, 'سرویس', '/subscriptions', 'GetSubscriptions', 'access showIcon', 5, false));
    if (environment.applicationBankName.toLowerCase() == "sepah")
      this.menuListConst.push(new MenuModel(52, 'کلاینت اینفو', '/clientInfoAccesses', 'GetClientInfoAccesses', 'clientInfoAccesses showIcon', 5, false));

    this.menuListConst.push(new MenuModel(6, 'صورتحساب', '', 'GetInvoices', 'invoice showIcon', 0, true));
    this.menuListConst.push(new MenuModel(61, 'قیمت گذاری', '/prices', 'GetSubscriptionApiPrices', 'price showIcon', 6, false));
    this.menuListConst.push(new MenuModel(62, 'فاکتورها', '/invoices', 'GetInvoices', 'invoice showIcon', 6, false));
    this.menuListConst.push(new MenuModel(63, 'صدور فاکتور', '/invoices/0', 'CreateInvoice', 'invoice showIcon', 6, false));

    this.menuListConst.push(new MenuModel(7, 'مدیریت داشبورد', '', 'Management', 'Management showIcon', 0, true));
    this.menuListConst.push(new MenuModel(71, 'کاربران', '/userManagement', 'GetAccounts', 'userManagement showIcon', 7, false));
    this.menuListConst.push(new MenuModel(72, 'نقش‌ها', '/roles', 'GetRoles', 'roles showIcon', 7, false));
    this.menuListConst.push(new MenuModel(73, 'نقش های مدیریتی', '/adminRoles', 'GetAdminRoles', 'roles showIcon', 7, false));

    this.menuListConst.push(new MenuModel(8, 'وضعیت سیستم', '/esbStatus', 'GetHealth', 'systemStatus showIcon', -1, false));
    
    
    this.menuListConst.push(new MenuModel(11, 'مغایرت گیری', '', '', 'Management showIcon', 0, true));
    this.menuListConst.push(new MenuModel(111, 'مغایرت پایا (نامشخص)', '/contradictionList/paya', 'GetPayaContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(112, 'مغایرت ساتنا (نامشخص)', '/contradictionList/satna', 'GetSatnaContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(115, 'مغایرت ثبت سند (نامشخص)', '/contradictionList/issueDocument', 'GetIssueDocumentContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(115, 'مغایرت سیاق (نامشخص)', '/contradictionList/siagh', 'GetSiaghContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(126, 'مغایرت انتفال وجه (نامشخص)', '/contradictionList/cardTransfer', 'GetCardTransferContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(113, 'مغایرت پایا (موفق)', '/contradictionList/paya_s', 'GetPayaSuccessContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(114, 'مغایرت ساتنا (موفق)', '/contradictionList/satna_s', 'GetSatnaSuccessContradictions', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(115, 'تراکنشهای ناموفق در صف', '/transactionsFailedToProcessOverQueueList', 'SendToQueue', 'systemStatus showIcon', 11, false));
    this.menuListConst.push(new MenuModel(125, 'مغایرت انتفال وجه (موفق)', '/contradictionList/cardTransfer_s', 'InquirySuccessCardTransfer', 'systemStatus showIcon', 11, false));

    this.menuListConst.push(new MenuModel(12, 'استقرار', '', '', 'Management showIcon', 0, true));
    this.menuListConst.push(new MenuModel(121, 'مدیریت نسخه', '/deploymentList', 'GetBranches', 'deployment showIcon', 12, false));
    this.menuListConst.push(new MenuModel(124, 'مدیریت ذخیره ساز فایل', '/objectStorage/list', 'GetList', 'file showIcon', 12, false));
    this.menuListConst.push(new MenuModel(122, 'مدیریت کش', '/tools/cache', 'GetKeysByPattern', 'systemStatus showIcon', 12, false));
    this.menuListConst.push(new MenuModel(123, 'پشتیبان محدودیت سرویس', '/throttleList', 'GetThrottles', 'throttle showIcon', 12, false));

    this.menuList = cloneObject(this.menuListConst);
    return this.menuList;
  }

  public FilterMenu() {
    var filtered = this.menuList.filter(m => m.hasChild == true || this.userAccessList.actions.map(a => a.id).includes(m.action) || this.userAccessList.actions.map(a => a.displayName).includes(m.action));
    this.AccessibleMenuList = filtered.filter(m => (m.hasChild == false) ||
      (m.hasChild == true && filtered.filter(n => n.parentId == m.id).length > 0));
    this.menuList = this.AccessibleMenuList;
  }



  public searchMenuList(input: string) {
    this.menuList = [];
    for (let i = 0; i < this.menuListConst.length; i++) {
      if (this.menuListConst[i].name.includes(input)) {
        if (this.menuListConst[i].parentId >= 1) {
          let parent: MenuModel = this.getParent(this.menuListConst[i].parentId);
          if (parent != null) {
            if (!this.isExistInTempMenu(parent.id, this.menuList))

              this.menuList.push(parent);
          }
        }
        this.menuList.push(this.menuListConst[i]);
        for (let j = 0; j < this.menuList.length; j++) {
          this.menuList[j].hasChild = false;
        }
      }
    }
  }

  getParent(parentId: number): MenuModel {
    for (let i = 0; i < this.menuListConst.length; i++) {
      if (this.menuListConst[i].id == parentId) {
        return this.menuListConst[i];
      }
    }
    return null;
  }

  isExistInTempMenu(id: number, menuList: MenuModel[]): boolean {
    for (let i = 0; i < menuList.length; i++) {
      if (this.menuList[i].id == id) {
        return true;
      }
    }
    return false;
  }
}

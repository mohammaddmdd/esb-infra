import { Component, OnInit, ViewChild } from "@angular/core";
import { FormGroup } from "@angular/forms";
import { ActivatedRoute, Router, Params } from "@angular/router";
import { GridComponent, PageChangeEvent, CellClickEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subscription } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, setState } from "../../../../shared/common/utility";
import { BusinessRuleApiAndSubscriptionModel } from "../../../../shared/models/businessRuleApiAndSubscription/businessRuleApiAndSubscription.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { BusinessRuleManagement } from "../businessRule.management";
import { BusinessRuleTemplateViewModel } from "../../../../shared/models/businessRuleTemplate/businessRuleTemplateView.model";
import { BusinessRuleTemplateModel } from "../../../../shared/models/businessRuleTemplate/businessRuleTemplate.model";
import { BusinessRuleTypeEnum } from "../../../../shared/models/enum/businessRuleType.enum";
import { ConstItem } from "../../../../shared/common/constItems";
import { GridContextMenuComponent } from "../../../../shared/directives/grid-context-menu.component";

@Component({
  selector: 'app-api',
  templateUrl: './businessRuleApiSubscription.component.html',
  host: { }
})

export class BusinessRuleApiSubscriptionComponent extends BaseComponent implements OnInit {
  public componentName: string = "BusinessRuleApiSubscription";


  public problemDetailApiList: ProblemDetail;
  public brtRouteSubscription: Subscription;
  public MethodTypeEnum: EnumModel[];
  public hasApiFile: boolean = false;
  public isSelectApiFileForImportClicked: boolean = false;
  public kendoConsts: KendoConsts = new KendoConsts();
  @ViewChild(GridComponent)
  private grid: GridComponent;
  public executeModeTypeList: EnumModel[];
  public businessRuleApiSubscriptionList: BusinessRuleApiAndSubscriptionModel[];
  public businessRuleTemplate: BusinessRuleTemplateViewModel = new BusinessRuleTemplateViewModel();
  public userAccessList: UserAccess = new UserAccess();
  public fromUrlId: string = "";
  public menuItems: string[];


  public HasBusinessRuleMapAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private sharedData: SharedDataService,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedDataService: SharedDataService,
    private businessRuleManager: BusinessRuleManagement,
    private sharedService: SharedDataService){
    super(toasterPara, translateServiceParameter);

  }

  ngOnInit() {

    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.brtRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.fromUrlId = param['businessRuleTemplateId'];
        this.getBusinessRuleTemplate(this.fromUrlId);
      });


    this.businessRuleApiSubscriptionList = null;
    this.getBusinessApiSubscriptionList(this.fromUrlId);
    setState(this);

  }


  //////////////////////////////////////

  getBusinessApiSubscriptionList(id : any) {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleMaps(id).subscribe(
      (response) => {
        this.businessRuleApiSubscriptionList = null;
        if (response) {
          this.businessRuleApiSubscriptionList = response;
          this.loadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedData.getUserAccessList().subscribe(
      (response) => {
        this.userAccessList = null;
        if (response) {
          this.userAccessList = response;
          this.CheckAccess();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  CheckAccess() {
    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        this.ManageAccesses();
      }
    } else {

      this.HasBusinessRuleMapAccess = true;

    }
  }


  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);

    if (actions.indexOf("GetBusinessRuleMap") > -1)
      this.HasBusinessRuleMapAccess = true;
  }


  //createFormGroup = dataItem =>
  //  new FormGroup({
  //    'id': new FormControl(dataItem.id),
  //    'rowNumber': new FormControl(dataItem.rowNumber),
  //    'operationId': new FormControl(dataItem.operationId),
  //  });


  public gridData: any[];
  public formGroup: FormGroup;

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.grid.autoFitColumns;
    this.dataStateChange(this.state);

  }
    
  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    this.gridData = process(cloneObject(this.businessRuleApiSubscriptionList), this.state) as any;
  }


  //////////////////////////////////////




  redirectToItem(model: BusinessRuleApiAndSubscriptionModel) {
    if (model.subApiId == null)
      this.router.navigate(['/modules/' + model.apiId + '/apis/' + model.apiId + '/businessRules']);
    else
      this.router.navigate(['/subscriptions/' + model.subApiId + '/subApis/' + model.subApiId + '/businessRules']);
  }

  getBusinessRuleTemplate(brtId: string) {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleTemplateList().subscribe(
      (response) => {
        if (response) {
          let businessRuleTemplate = response.filter(x => x.id.toString() == brtId);
          if (businessRuleTemplate.length == 1) {
            this.businessRuleTemplate = businessRuleTemplate[0];
            this.businessRuleTemplate.ruleTypeText = this.getRuleTypeName(this.businessRuleTemplate.ruleType);
          }
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  public getRuleTypeName(id: number): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameById(id);
  }

  redirectToModuleApi(id) {
    this.router.navigate(['/modules/' + id + "/apis"]); 
  }


  redirectToSubscriptionApi(id) {
    this.router.navigate(['/subscriptions/' + id + "/apis"]); 
  }


  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "Details":
        {
          this.redirectToItem(dataItem);
          break;
        }
      case "ModuleApi":
        {
          this.redirectToModuleApi(dataItem.moduleId);
          break;
        }

      case "SubscriptionApi":
        {
          this.redirectToSubscriptionApi(dataItem.subscriptionId);
        }
      default:
        {
          break;
        }
    }
  }



  public onCellClick({ dataItem, item, e }): void {
    if (dataItem != null && dataItem.subscriptionId != 0 )
      this.getMenuItems(true);
    else
      this.getMenuItems(false);
  }

  getMenuItems(addSubscription: boolean): any {
    var result = new Array();
    result.push("Details");
    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        var actions = this.userAccessList.actions.map(a => a.id);
        if (actions.indexOf("GetModuleApi") > -1)
          result.push("ModuleApi");
        if (addSubscription && actions.indexOf("GetSubscriptions") > -1 && actions.indexOf("GetSubscriptionApis") > -1)
          result.push("SubscriptionApi");
      }
    }
    else {
      result.push("ModuleApi");
      if (addSubscription)
        result.push("SubscriptionApi");
    }
    this.menuItems = result;
  }


}


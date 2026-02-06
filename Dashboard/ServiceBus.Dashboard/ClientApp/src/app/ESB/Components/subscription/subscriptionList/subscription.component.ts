import { Component, OnInit, ViewChild } from "@angular/core";
import { SubscriptionManagement } from "../subscription.management";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { CustomerManagment } from "../../customer/customer.management";
import { ClientManagment } from "../../client/client.management";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { ModuleManagment } from "../../modules/module.management";
import { TranslateService } from "@ngx-translate/core";
import { BaseComponent } from "../../../../shared/base.component";
import { SubscriptionViewModel } from "../../../../shared/models/subscription/subscriptionView.model";
import { CustomerViewModel } from "../../../../shared/models/customer/customerView.model";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ClientViewModel } from "../../../../shared/models/client/clientView.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { sortByIdDescending, handleException, cloneObject, generateRowNumber, validateForm, isNullOrWhiteSpace, saveState, setState } from "../../../../shared/common/utility";
import { ConstItem } from "../../../../shared/common/constItems";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-subscription',
  templateUrl: './subscription.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class SubscriptionComponent extends BaseComponent implements OnInit {

  public componentName: string = "Subscription";
  public subscriptionList: SubscriptionViewModel[];
  public confirmationMessage: string;
  public displayDeleteConfirmationBox: boolean;
  public subscritionIdForDelete: number;
  public customerList: CustomerViewModel[];
  public customerListFiltered: CustomerViewModel[];
  public selectedCustomer: CustomerViewModel = new CustomerViewModel();
  public clientList: ClientViewModel[];
  public clientListFiltered: ClientViewModel[];
  public selectedClient: ClientViewModel = new ClientViewModel();
  public moduleList: ModuleViewModel[];
  public moduleListFiltered: ModuleViewModel[];
  public selectedModule: ModuleViewModel = new ModuleViewModel();
  public problemDetailSubscription: ProblemDetail;
  public problemDetailEditSubscription: ProblemDetail;
  public addsubscriptionModel: SubscriptionViewModel = new SubscriptionViewModel();
  public subScriptionModelForEdit: SubscriptionViewModel;
  public selectedSubscriptionId: number;
  public SubscriptionId: string = "";
  public tempSubscriptionList: SubscriptionViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public menuItems: string[];
  public globalValue: string;
  myIntervalId: any;

  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor(private moduleManager: ModuleManagment, private customerManager: CustomerManagment, private clientManager: ClientManagment,
    private subscriptionManager: SubscriptionManagement, private router: Router, private toasterPara: ToastrService,
    private sharedDataService: SharedDataService, private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }


  ////////////////////////////////////////////////////////////////////////////////

  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedDataService.getUserAccessList().subscribe(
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
        this.menuItems = this.getMenuItems();

        this.ManageAccesses();
      }
    } else {
      this.menuItems = this.getMenuItems();

      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateSubscription") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateSubscription") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteSubscription") > -1)
      this.HasDeleteAccess = true;
  }
  getMenuItems(): any {
    var menuItems = new Array();
    var actions = this.userAccessList.actions.map(a => a.id);
    if (this.userAccessList.isAdmin) {
      menuItems.push('Api');
      menuItems.push('End Point');
      menuItems.push('IP Limitation');
      menuItems.push('Group Rules');
      menuItems.push('StaticValue');
    }
    else {
      if (actions.indexOf("GetSubscription") > -1 && actions.indexOf("GetSubscriptionApis") > -1)
        menuItems.push('Api');
      if (actions.indexOf("GetSubscriptionEndpoints") > -1)
        menuItems.push('End Point');
      if (actions.indexOf("GetIpLimitation") > -1)
        menuItems.push('IP Limitation');
      if (actions.indexOf("GetSubscriptionApis") > -1)
        menuItems.push('Group Rules');
      if (actions.indexOf("GetStaticValues") > -1)
        menuItems.push('StaticValue');
    }

    return menuItems;
  }

  public subscription(id: number): any {
    return this.subscriptionList.find(x => x.id === id);
  }

  //CustomerViewModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.subscriptionId),
      'customerName': new FormControl(dataItem.customerName),
      'clientName': new FormControl(dataItem.clientName),
      'moduleName': new FormControl(dataItem.moduleName),
      'isActive': new FormControl(dataItem.isActive),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  /*public distinctAuthenticationSchema: any[] =
    AuthenticationSchemeStateEnum.getAuthenticationSchemeStateList();*/

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = new FormGroup({
        'subscriptionId': new FormControl(dataItem.subscriptionId),
        'customerName': new FormControl(dataItem.customerName),
        'clientName': new FormControl(dataItem.clientName),
        'moduleName': new FormControl(dataItem.moduleName),
        'isActive': new FormControl(dataItem.isActive),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
      });
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var subs = formGroup.value;
    //this.updateSubscription(subs);
    //this.updateSubscription(dataItem);

    this.problemDetailEditSubscription = null;
    super.setIsLoading(true);
    this.subscriptionManager.updateSubscription(dataItem)
      .subscribe(
        (response) => {
          this.getSubscriptionList();
          super.getToastr().success("عملیات ویرایش دسترسی با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditSubscription = handleException(error, super.getToastr());
          if (this.problemDetailEditSubscription == null)
            this.closeCurrentRow(sender);

          super.setIsLoading(false);
        }
      );
    this.closeCurrentRow(sender);
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف دسترسی ' + dataItem.customerName + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.subscritionIdForDelete = dataItem.subscriptionId;
    }
  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  //public dataStateChange(state: DataStateChangeEvent): void {
  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.subscriptionList), this.state) as any;
  }


  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "Api":
        {
          this.redirectToSubscriptionApis(dataItem);
          break;
        }
      case "End Point":
        {
          this.redirectToSubscriptionEndPoint(dataItem);
          break;
        }
      case "IP Limitation":
        {
          this.redirectToSubscriptionIpLimition(dataItem);
          break;
        }
      case "Group Rules":
        {
          this.redirectToSubscriptionGroupRules(dataItem);
          break;
        }
      case "StaticValue":
        {
          this.redirectToStaticValue(dataItem);
          break;
        }
      default:
        {
          break;
        }
    }
  }


  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


  ngOnInit() {


    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.subscriptionList = null;
    this.customerList = null;
    this.clientList = null;
    this.moduleList = null;
    this.displayDeleteConfirmationBox = false;
    this.getCustomerList();
    this.getModuleList();
    this.getSubscriptionList();
    setState(this);
    this.handleClientFilter("");

  }

  changeCustomer(customerId) {
    this.clientList = null;
    this.selectedClient = null;
    if (this.selectedCustomer != undefined) {
      //this.getClientList(this.selectedCustomer.id);
      this.getPagedClientList("");
    }
  }

  getCustomerList() {
    super.setIsLoading(true);

    this.customerManager.getCustomerList().subscribe(
      (response) => {
        this.customerList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.customerList = response;
          //sortByIdDescending(this.customerList);
          this.customerList.sort(function (a, b) {
            if (a.name < b.name) { return -1; }
            if (a.name > b.name) { return 1; }
            return 0;
          });

        }
        this.customerListFiltered = this.customerList;
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }


  getModuleList() {
    super.setIsLoading(true);
    this.moduleManager.getModuleList().subscribe(
      (response) => {
        this.moduleList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.moduleList = response;
          this.moduleList.sort(function (a, b) {
            if (a.name < b.name) { return -1; }
            if (a.name > b.name) { return 1; }
            return 0;
          });

          //sortByIdDescending(this.moduleList);
        }
        this.moduleListFiltered = this.moduleList;
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  getClientList(customerId: number) {

    super.setIsLoading(true);
    this.clientManager.getClientListByCustomerId(customerId).subscribe(
      (response) => {
        this.clientList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.clientList = response;
          sortByIdDescending(this.clientList);

        }
        this.clientListFiltered = this.clientList;
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  getPagedClientList(value: string) {
    //super.setIsLoading(true);
    var queryString = "$top=10&$orderby=name";
    if (!isNullOrWhiteSpace(value))
      queryString += "&$filter=(contains(name,%27" + value + "%27))";
    this.clientManager.searchPagedClientList(null, null, queryString, this.selectedCustomer.id, null).subscribe(
      (response) => {
        this.clientList = response.items;
        this.clientListFiltered = this.clientList;

        //super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        //super.setIsLoading(false);
      }
    );
  }

  deletesubscription(subscriptionId: number) {
    super.setIsLoading(true);
    this.subscriptionManager.deleteSubscripttion(subscriptionId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getSubscriptionList();
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getSubscriptionList() {
    super.setIsLoading(true);
    this.subscriptionManager.getSubscriptionList().subscribe(
      (response) => {
        this.subscriptionList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.subscriptionList = response;
          this.loadItems();
          this.tempSubscriptionList = cloneObject(this.subscriptionList);
          generateRowNumber(this.subscriptionList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateSubscription(subscriptionViewModel: SubscriptionViewModel) {
    this.problemDetailEditSubscription = null;
    super.setIsLoading(true);
    this.subscriptionManager.updateSubscription(subscriptionViewModel)
      .subscribe(
        (response) => {
          this.getSubscriptionList();
          super.getToastr().success("عملیات ویرایش دسترسی با موفقیت انجام شد.", "");
        },
        (error) => {
          this.problemDetailEditSubscription = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  saveSubscription(form: NgForm) {
    this.addsubscriptionModel.customerId = this.selectedCustomer.id;
    this.addsubscriptionModel.clientId = this.selectedClient.id;
    this.addsubscriptionModel.moduleId = this.selectedModule.id;
    super.setIsLoading(true);
    this.subscriptionManager.insertSubscription(this.addsubscriptionModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت دسترسی با موفقیت انجام شد.", "");
          form.reset();
          this.addsubscriptionModel = new SubscriptionViewModel();
          this.getSubscriptionList();
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailSubscription = handleException(error, super.getToastr());
        }
      );
  }

  //gotoEditMode(subscription: SubscriptionViewModel) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.subscriptionList);
  //  this.subScriptionModelForEdit = cloneObject(subscription);
  //  subscription.isEditMode = true;
  //}

  //cancelEdit(subscriptionViewModel: SubscriptionViewModel) {
  //  this.resetProblemDetails();
  //  subscriptionViewModel.isEditMode = false;
  //}

  onSubscriptionSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    //if (isFormValid && !isEditMode) {
    //  this.saveSubscription(form);
    //}
    if (isFormValid && !isEditMode &&
      this.selectedCustomer != undefined && this.selectedCustomer.id != undefined &&
      this.selectedClient != undefined && this.selectedClient.id != undefined &&
      this.selectedModule != undefined && this.selectedModule.id != undefined) {
      this.saveSubscription(form);
    }
    else {
      super.getToastr().error("فیلد های ستاره دار را تکمیل نمایید", "");
    }

  }

  showSubMenu(subscriptionViewModel: SubscriptionViewModel) {
    this.selectedSubscriptionId = subscriptionViewModel.subscriptionId;
    this.SubscriptionId = "Menu_" + subscriptionViewModel.subscriptionId;
  }

  redirectToSubscriptionIpLimition(subscriptionViewModel: SubscriptionViewModel) {
    this.router.navigate(['/subscriptions/' + subscriptionViewModel.subscriptionId + '/ipLimitation']);
  }

  redirectToSubscriptionEndPoint(subscriptionViewModel: SubscriptionViewModel) {
    this.router.navigate(['/subscriptions/' + subscriptionViewModel.subscriptionId + '/endpoints']);
  }

  redirectToSubscriptionApis(subscriptionViewModel: SubscriptionViewModel) {
    this.router.navigate(['/subscriptions/' + subscriptionViewModel.subscriptionId + '/apis']);
  }

  redirectToSubscriptionGroupRules(subscriptionViewModel: SubscriptionViewModel) {
    this.router.navigate(['/subscriptions/' + subscriptionViewModel.subscriptionId + '/grouprules']);
  }

  redirectToStaticValue(subscription: SubscriptionViewModel) {
    console.log("subscription", subscription);
    this.router.navigate(['/staticValues/subscription/' + subscription.subscriptionId])

  }


  onSubsucriptionEditSubmit(form: NgForm) {
    this.selectedSubscriptionId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateSubscription(this.subScriptionModelForEdit);
    }
  }

  onDeletesubScription(subscription: SubscriptionViewModel) {

    this.resetProblemDetails();
    this.displayDeleteConfirmationBox = true;
    let message = 'آیا از حذف دسترسی ' + subscription.customerName + ' اطمینان دارید؟ ';
    this.sharedDataService.putData(message);
    this.subscritionIdForDelete = subscription.subscriptionId;
  }

  onNoConfirmClicked() {
    this.subscritionIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deletesubscription(this.subscritionIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.subscriptionList);
      this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  redirectTosubscriptions(subscriptionViewModel: SubscriptionViewModel) {
    this.router.navigate(['/subscriptions', subscriptionViewModel.subscriptionId]);
  }

  resetProblemDetails() {
    this.problemDetailSubscription = null;
    this.problemDetailEditSubscription = null;
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.SubscriptionId);
    let target = event.target || event.srcElement;
    if (elem != null) {
      if (!(<HTMLElement>target).classList.contains("popUp")) {
        elem.style.visibility = "hidden";
      }
      else {
        elem.style.visibility = "";
      }
    }
  }

  handleCustomerFilter(value) {
    this.customerListFiltered = this.customerList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleClientFilter(value) {
    //this.clientListFiltered = this.clientList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);

    this.globalValue = value;
    this.clientListFiltered = [];
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
    this.myIntervalId = setInterval(() => {
      this.myFunction();
    }, 1000);
  }

  handleModuleFilter(value) {
    this.moduleListFiltered = this.moduleList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }


  myFunction() {
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
    this.getPagedClientList(this.globalValue);
  }

  ngOnDestroy() {
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
  }


  //public searchOnTable() {
  //  this.subscriptionList = [];
  //  for (let i = 0; i < this.tempSubscriptionList.length; i++) {
  //    let isFound: boolean = false;
  //    if (this.tempSubscriptionList[i].customerName.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempSubscriptionList[i].clientName.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempSubscriptionList[i].moduleName.includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (isFound) {
  //      this.subscriptionList.push(this.tempSubscriptionList[i]);
  //    }
  //  }
  //}
}


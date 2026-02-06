import { Component, OnInit, ViewChild } from "@angular/core";
import { Router, ActivatedRoute } from "@angular/router";
import { Response } from "@angular/http";
import { ToastrService } from "ngx-toastr";
import { Subject } from 'rxjs/Rx';
import { CustomerService } from "../../customer/customer.service";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { ClipboardService } from "ngx-clipboard";
import { ClientManagment } from "../client.management";
import { TranslateService } from "@ngx-translate/core";
import { BaseComponent } from "../../../../shared/base.component";
import { ClientViewModel } from "../../../../shared/models/client/clientView.model";
import { SearchClientModel } from "../../../../shared/models/client/searchClient.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { handleException, cloneObject, validateForm, getNewGuid, isListEmpty, myToODataString } from "../../../../shared/common/utility";
import { ConstItem } from "../../../../shared/common/constItems";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { GridDataResult, PageChangeEvent } from "@progress/kendo-angular-grid";
import { DataResult, process, State } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { CustomerModel } from "../../../../shared/models/customer/customer.model";
import { PageClientViewModel } from "../../../../shared/models/client/pageClientView.model";


@Component({
  selector: 'app-clientList',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './clientList.component.html'
})
export class ClientListComponent extends BaseComponent implements OnInit {
  public componentName: string = "ClientList";

  public clientList: ClientViewModel[] = [];
  //public customerList = null;
  public customerList: CustomerModel[] = [];
  public customerListFiltered: CustomerModel[] = [];
  public searchClientModel: SearchClientModel = new SearchClientModel();
  public customerSelected: CustomerModel = new CustomerModel();
  public displayDeleteConfirmationBox: boolean;
  public clientIdForDelete: number;
  public clientEditModel: ClientViewModel = new ClientViewModel();
  public problemDetailEditClient: ProblemDetail;
  public tempClientList: ClientViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public menuItems: string[];
  private userAccessList: UserAccess = new UserAccess();
  public HasSearchAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasSSOAccess = false;
  public HasClientBusinessRuleAccess = false;
  public clientId: number;
  public pageClientView: PageClientViewModel = new PageClientViewModel();

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private clientManager: ClientManagment, private _clipboardService: ClipboardService,
    private router: Router, private route: ActivatedRoute, private toasterPara: ToastrService, private customerService: CustomerService, private translateServiceParameter: LanguageManagerService) {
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
    this.displayDeleteConfirmationBox = false;
    this.getCustomerAndClients();

  }

  ////////////////////////////////////////////////////////////////////////////////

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
        this.menuItems = this.getMenuItems();
        this.ManageAccesses();
      }
    } else {
      this.menuItems = this.getMenuItems();
      this.HasSearchAccess = true;
      this.HasSSOAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasClientBusinessRuleAccess = true;
    }
  }

  public client(id: number): any {
    return this.pageClientView.items.find(x => x.id === id);
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateClient") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("GetCustomers") > -1 && actions.indexOf("GetClients") > -1)
      this.HasSearchAccess = true;

    if (actions.indexOf("DeleteClient") > -1)
      this.HasDeleteAccess = true;
    if (actions.indexOf("UpdateCustomerClients") > -1)
      this.HasSSOAccess = true;

    if (actions.indexOf("GetClientBusinessRuleAccess") > -1) {
      this.HasClientBusinessRuleAccess = true;
    }


  }

  //CustomerViewModel
  createFormGroup = dataItem => new FormGroup({
    'id': new FormControl(dataItem.id),
    'rowNumber': new FormControl(dataItem.rowNumber),
    'name': new FormControl(dataItem.name, Validators.required),
    'registerDate': new FormControl(dataItem.registerDate),
    'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
  });

  public gridData: GridDataResult;//any[];
  public categories: any[];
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

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }

  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push("ClientIps");
      menuItems.push("StaticValue");
      menuItems.push("ValidAccounts");
    }
    else {
      let actions = this.userAccessList.actions.map(a => a.id);

      if (actions.indexOf("GetClientIp") > -1)
        menuItems.push("ClientIps");

      if (actions.indexOf("GetStaticValues") > -1)
        menuItems.push("StaticValue");

      if (actions.indexOf("GetClientAccounts") > -1)
        menuItems.push("ValidAccounts");
    }
    return menuItems;
  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var client = dataItem;
    let isFormValid = (dataItem.name != "") && (dataItem.apiKey != "");// && (dataItem.cryptographyResponsePublicKey != "") && (dataItem.publicKey != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.clientManager.saveClient(client.id, client)
        .subscribe(
          (response) => {
            this.clientEditModel = new ClientViewModel();
            super.getToastr().success("عملیات ویرایش کلاینت با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            this.filterClients();
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditClient = handleException(error, super.getToastr());
            if (this.problemDetailEditClient == null)
              this.closeCurrentRow(sender);
            super.setIsLoading(false);
          });
    }
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.displayDeleteConfirmationBox = true;
      this.sharedData.putData('آیا از حذف  ' + dataItem.name + ' اطمینان دارید؟ ');
      this.clientIdForDelete = dataItem.id;
    }
  }

  //private closeEditor(grid, rowIndex = this.editedRowIndex) {
  //  grid.closeRow(rowIndex);
  //  this.editedRowIndex = undefined;
  //  this.formGroup = undefined;
  //}

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    //this.loadItems();
    this.loadPagedItem();
  }

  //public dataStateChange(state: DataStateChangeEvent): void {
  public dataStateChange(state): void {
    this.state = state;
    this.gridData =
    {
      data: cloneObject(this.pageClientView.items), 
      total: this.pageClientView.total
    };
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "ClientIps":
        {
          this.redirectToClientIps(dataItem);
          break;
        }
      case "StaticValue":
        {
          this.redirectToStaticValue(dataItem);
          break;
        }
      case "ValidAccounts":
        {
          this.redirectToValidAccount(dataItem);
          break;
        }

      default:
        {
          break;
        }
    }
  }

  redirectToClientIps(client: ClientViewModel) {
    this.clientId = client.id;
    this.router.navigate(['clients/' + this.clientId + '/clientIps']);
    //this.router.navigate(["mediators"]);
  }

  redirectToStaticValue(client: ClientViewModel) {
    this.router.navigate(['/staticValues/client/' + client.id])

  }

  redirectToValidAccount(client: ClientViewModel) {
    this.router.navigate(['/clients/' + client.id + '/clientAccounts']);
  }

  ////////////////////////////////////// 

  getCustomerAndClients() {
    super.setIsLoading(true);
    this.customerService.getCustomers().subscribe(
      (response) => {
        this.customerList = null;
        this.customerList = response;
        let customerModel: CustomerModel = new CustomerModel()
        customerModel.id = 0;
        customerModel.name = "همه";

        this.customerList.unshift(customerModel);
        this.customerListFiltered = this.customerList;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  filterClients() {
    //super.setIsLoading(true);

    //let customerId: number = null;
    //if (this.searchClientModel.customerId != 0)
    //  customerId = this.searchClientModel.customerId;

    //this.clientManager.searchClientList(this.searchClientModel.apiKey, this.searchClientModel.clientName, customerId)
    //  .subscribe(
    //    (response) => {
    //      this.clientList = response;
    //      this.loadItems();
    //      this.tempClientList = cloneObject(this.clientList);
    //      super.setIsLoading(false);
    //    },
    //    (error) => {
    //      handleException(error, super.getToastr());
    //      super.setIsLoading(false);
    //    }
    //  );

    this.loadPagedItem();
  }

  //onDeleteClient(client: ClientViewModel) {
  //  this.displayDeleteConfirmationBox = true;
  //  this.sharedService.putData('آیا از حذف  ' + client.name + ' اطمینان دارید؟ ');
  //  this.clientIdForDelete = client.id;
  //}

  //gotoEditMode(client: ClientViewModel) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.clientList);
  //  client.isEditMode = true;
  //  let copy = cloneObject(client);
  //  this.clientEditModel = copy;
  //}
  //}

  onClientFilterSubmit(form: NgForm) {
    this.searchClientModel.customerId = this.customerSelected ?  this.customerSelected.id : 0;
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) 
      this.filterClients();
  }

  onYesConfirmClicked() {
    super.setIsLoading(true);
    this.clientManager.deleteClient(this.clientIdForDelete).subscribe(
      (response) => {
        this.displayDeleteConfirmationBox = false;
        this.filterClients();
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      });
  }

  onNoConfirmClicked() {
    this.clientIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  outPutFile(client: ClientViewModel, value) {
    client.publicKey = value;
  }

  hotkeys(event) {
    if (this.getIsLoading()) {
      event.preventDefault();
      return;
    }

    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.clientList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  onGenerateGuid(editClintApiKey: ClientViewModel) {
    editClintApiKey.apiKey = getNewGuid();
  }

  //cancelEdit(client: ClientViewModel) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.clientList);
  //  this.clientEditModel = new ClientViewModel();
  //}

  resetProblemDetails() {
    this.problemDetailEditClient = null;
  }

  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  copy(textToCopy: string) {
    this._clipboardService.copyFromContent(textToCopy);
  }

  //onClientSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    super.setIsLoading(true);
  //    this.clientManager.saveClient(this.clientEditModel.id, this.clientEditModel)
  //      .subscribe(
  //      (response) => {
  //        this.clientEditModel = new ClientViewModel();
  //        this.filterClients();
  //        super.getToastr().success("عملیات ویرایش کلاینت با موفقیت انجام شد.", "");
  //        super.setIsLoading(false);
  //      },
  //      (error) => {
  //        this.problemDetailEditClient = handleException(error, super.getToastr());
  //        super.setIsLoading(false);
  //      });
  //  }
  //}

  outUpdatePutFilecryptographyResponsePublicKey(client: ClientViewModel, value) {
    client.cryptographyResponsePublicKey = value;
  }

  //isClientListEmpty() {
  //  return isListEmpty(this.clientList);
  //}

  //public searchOnTable() {
  //  this.clientList = [];
  //  for (let i = 0; i < this.tempClientList.length; i++) {
  //    let isFound: boolean = false;
  //    if (this.tempClientList[i].name.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempClientList[i].apiKey.includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempClientList[i].persianRegisteredDate.includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (isFound) {
  //      this.clientList.push(this.tempClientList[i]);
  //    }
  //  }
  //}

  redirectToSSO(client: any) {
    super.setIsLoading(true);
    this.clientManager.getSSOToken().subscribe(
      (response) => {
        this.filterClients();
        super.setIsLoading(false);
        if (response != null) {
          let url = super.getOauthRedirectUrl() + response;
          sessionStorage.setItem("clientId", client.id);
          sessionStorage.setItem("clientName", client.name);
          window.open(url, "_self");
        }
        else {
          super.getToastr().error("خطا در هنگام دریافت توکن");
          super.setIsLoading(false);
        }

      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });

  }

  handleFilter(value) {
    this.customerListFiltered = this.customerList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  redirectToClientBusinessRuleAccess(client: any) {
    this.router.navigate(['/clientBusinessRuleAccess/' + client.id]);
  }

  public loadPagedItem() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      let customerId: number = null;
      if (this.searchClientModel.customerId != 0)
        customerId = this.searchClientModel.customerId;

      super.setIsLoading(true);

      this.clientManager.searchPagedClientList(this.searchClientModel.apiKey, this.searchClientModel.clientName, myToODataString(this.state), customerId, true)
        .subscribe(
          (response) => {
            this.pageClientView = response;

            if (this.pageClientView.items != null) {
              this.gridData =
              {
                data: this.pageClientView.items, 
                total: this.pageClientView.total
              };
            }
            this.loadItems();
            //this.tempClientList = cloneObject(this.clientList);
            super.setIsLoading(false);
          },
          (error) => {
            handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
    }

  }

  public filterChange(event): void {
    this.loadPagedItem();
  }

  public sortChange(event): void {
    this.loadPagedItem();

  }

}

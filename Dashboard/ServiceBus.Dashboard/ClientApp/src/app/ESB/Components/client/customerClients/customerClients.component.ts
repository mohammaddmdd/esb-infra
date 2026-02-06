import { Component, OnInit, OnDestroy } from "@angular/core";
import { NgForm, Validators, FormControl, FormGroup } from "@angular/forms";
import { ClientService } from "../client.service";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { CustomerService } from "../../customer/customer.service";
import { Subscription } from "rxjs";
import { CustomerManagment } from "../../customer/customer.management";
import { ClientManagment } from "../client.management";
import { ClipboardService } from "ngx-clipboard";
import { BaseComponent } from "../../../../shared/base.component";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { ClientViewModel } from "../../../../shared/models/client/clientView.model";
import { CustomerModel } from "../../../../shared/models/customer/customer.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { handleException, cloneObject, getNewGuid, validateForm, updateListItem, isListEmpty, getItemFromList, isNullOrWhiteSpace, myToODataString } from "../../../../shared/common/utility";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { ConstItem } from "../../../../shared/common/constItems";
import { DataResult, process, State } from "@progress/kendo-data-query";
import { GridDataResult, PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { environment } from "../../../../../environments/environment";
import { forEach } from "@angular/router/src/utils/collection";
import { TextModel } from "../../../../shared/models/client/text.model";
import { PageClientViewModel } from "../../../../shared/models/client/pageClientView.model";

@Component({
  selector: 'app-customerClients',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './customerClients.component.html'
})

export class CustomerClientsComponent extends BaseComponent implements OnInit, OnDestroy {
  public componentName: string = "CustomerClients";

  public customerRouteSubscription: Subscription;
  public problemDetailClients: ProblemDetail;
  public clientList: ClientViewModel[] = [];
  public customerModel: CustomerModel = new CustomerModel();
  public addClintModel: ClientViewModel = new ClientViewModel();
  public editClientModel: ClientViewModel = new ClientViewModel();
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public menuItems: string[];
  public isSepah: boolean = environment.applicationBankName.toLowerCase() == "sepah";
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasClientBusinessRuleAccess = false;
  public displayConfirmationBox: boolean;
  public displayDeleteConfirmationBox = false;
  private isEditedRow: boolean = false;
  public pageClientView: PageClientViewModel = new PageClientViewModel();
  public clientEditModel: ClientViewModel = new ClientViewModel();
  public clientListAddEdit: ClientViewModel[] = [];
  public clientForDelete: ClientViewModel;


  customerIdFromUrl: number = 0;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private customerManager: CustomerManagment, private clientManager: ClientManagment, private router: Router,
    private route: ActivatedRoute, private _clipboardService: ClipboardService, private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService, private sharedService: SharedDataService, ) {
    super(toasterPara, translateServiceParameter);
  }

  ngOnInit(): void {
    this.customerRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.customerIdFromUrl = param['id'];
        //this.getCustomerClients(this.customerIdFromUrl);
        this.loadPagedItem();
      });

    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

  }


  ngOnDestroy(): void {
    this.customerRouteSubscription.unsubscribe();
  }

  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push("ClientIps");
      menuItems.push('StaticValue');
    }
    else {
      let actions = this.userAccessList.actions.map(a => a.id);

      if (actions.indexOf("GetClientIp") > -1)
        menuItems.push("ClientIps");

      if (actions.indexOf("GetStaticValues") > -1)
        menuItems.push('StaticValue');
    }
    return menuItems;
  }

  //////////////////////////////////////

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
        {
          this.ManageAccesses();
          this.menuItems = this.getMenuItems();
        }
      }
    } else {
      this.menuItems = this.getMenuItems();
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasClientBusinessRuleAccess = true;
    }
  }


  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);

    if (actions.indexOf("UpdateCustomerClients") > -1) {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
    if (actions.indexOf("GetClientBusinessRuleAccess") > -1) {
      this.HasClientBusinessRuleAccess = true;
    }
  }

  public client(id: number): any {
    //return this.clientList.find(x => x.id === id);
    return this.pageClientView.items.find(x => x.id === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'apiKey': new FormControl(dataItem.apiKey, Validators.required),
      'cryptographyResponsePublicKey': new FormControl(dataItem.apiKey, Validators.required),
      'publicKey': new FormControl(dataItem.apiKey, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: GridDataResult;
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


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      this.editClientModel = dataItem;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid: boolean = validateForm(null);

    isFormValid = isFormValid && (dataItem.name != "") && (dataItem.apiKey != "");
    if (isFormValid) {

      let duplicateIndex = this.getDuplicateApiKeyIndex(dataItem.apiKey, this.editClientModel.apiKey);

      if (duplicateIndex >= 0) {
        super.getToastr().error("شناسه وارد شده با شناسه ردیف " + (duplicateIndex + 1) + " تکراری است. ");
      }
      else {
        if (this.editClientModel.id)
          this.editClientModel.EntityStatus = EntityStatusEnum.Update;
        //updateListItem(this.clientList, dataItem, this.editClientModel.uniqueRowId);
        if (this.editClientModel.EntityStatus == EntityStatusEnum.Update)
          this.isEditedRow = true;

        let copy = cloneObject(this.editClientModel);
        this.clientListAddEdit = [];
        super.pushAndOrderInList(this.clientListAddEdit, copy);
        this.saveAndApply();
        //this.loadItems();

        this.closeCurrentRow(sender);
      }
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    //let isEditMode = super.checkEditMode(this.editedRowIndex);
    //if (!isEditMode) {
    //  let client = this.client(dataItem.id);
    //  this.onDeleteClient(client, rowIndex);
    //}

    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = "آیا از حذف کلاینت " + " <p class='direction'> " + dataItem.name + " </p> " + " اطمینان دارید؟ ";
      this.sharedService.putData(message);
      this.clientForDelete = dataItem;

    }
  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.editClientModel = undefined;
    this.clientForDelete = undefined;
    this.formGroup = undefined;
  }



  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    //this.loadItems();
    this.loadPagedItem();

  }




  public dataStateChange(state): void {
    this.state = state;
    this.gridData =
    {
      data: cloneObject(this.pageClientView.items), 
      total: this.pageClientView.total
    };
  }



  public loadPagedItem() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      let customerId: number = this.customerIdFromUrl;
      super.setIsLoading(true);
      this.clientManager.searchPagedClientList(null, null, myToODataString(this.state), customerId, true)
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
            if (isNullOrWhiteSpace(this.customerModel.name)) {
              this.getCustomer(this.customerIdFromUrl);
            }
            super.setIsLoading(false);
          },
          (error) => {
            handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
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

  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "ClientIps":
        {
          this.redirectToClientIps(dataItem.id);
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

  redirectToClientIps(clientId: number) {
    this.router.navigate(['clients/' + clientId + '/clientIps']);
    //this.router.navigate(["mediators"]);
  }

  redirectToStaticValue(client: ClientViewModel) {
    this.router.navigate(['/staticValues/client/' + client.id])

  }
  //////////////////////////////////////

  updateClients(isSendSms: boolean) {
    this.problemDetailClients = null;
    //super.setIsLoading(true);
    if (this.isSepah) {
      this.saveClients(isSendSms);
    } else {
      this.saveClients(false); 
    }
    //super.setIsLoading(false);
  }

  saveClients(isSendSms: boolean) {
    super.setIsLoading(true);
    this.clientManager.saveClientList(this.customerModel.id, isSendSms, this.clientListAddEdit)
      .subscribe(
        (response) => {
          this.getPagedClientList(this.customerIdFromUrl, myToODataString(this.state));
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          if (isSendSms)
            this.isEditedRow = true;

          this.problemDetailClients = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  getCustomerClients(customerId: number) {
  //  super.setIsLoading(true);
  //  this.customerManager.getCustomer(customerId).subscribe(
  //    (response) => {
  //      this.customerModel = response;
  //      this.getClientList(customerId);
  //      super.setIsLoading(false);
  //    },
  //    (error) => {
  //      handleException(error, super.getToastr());
  //      super.setIsLoading(false);
  //    }
  //  );
  }

  getCustomer(customerId: number) {
    super.setIsLoading(true);
    this.customerManager.getCustomer(customerId).subscribe(
      (response) => {
        this.customerModel = response;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getClientList(customerId: number) {
  //  super.setIsLoading(true);
  //  this.clientManager.getClientListByCustomerId(customerId).subscribe(
  //    (response) => {
  //      this.clientList = response;

  //      this.loadItems();
  //      super.setIsLoading(false);
  //    },
  //    (error) => {
  //      handleException(error, super.getToastr());
  //      super.setIsLoading(false);
  //    }
  //  );
  }

  getPagedClientList(customerId: number, stateQuery: string) {
    super.setIsLoading(true);
    this.clientManager.getPagedClientListByCustomerId(customerId, stateQuery).subscribe(
      (response) => {
        this.pageClientView = response;

        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  onNoConfirmClicked() {
    this.displayConfirmationBox = false;
    this.updateClients(false);
  }

  onYesConfirmClicked() {
    this.displayConfirmationBox = false;
    this.updateClients(true);
  }

  //goToEditMode(clientViewModel: ClientViewModel) {
  //  super.resetEditModeForList(this.clientList);

  //  this.editClientModel = cloneObject(clientViewModel);
  //  clientViewModel.isEditMode = true;
  //}

  //cancelEdit(client: ClientViewModel) {
  //  client.isEditMode = false;
  //  this.editClientModel = new ClientViewModel();
  //}

  onGenerateGuid(clientViewModel: ClientViewModel) {
    clientViewModel.apiKey = getNewGuid();
  }


  outPutFile(client: ClientViewModel, value) {
    client.publicKey = value;
  }

  outPutcryptographyResponsePublicKey(client: ClientViewModel, value) {
    client.cryptographyResponsePublicKey = value;
  }

  outUpdatePutFile(client: ClientViewModel, value) {
    this.outPutFile(client, value);
    this.changeState(EntityStatusEnum.Update, client);
  }

  outUpdatePutFilecryptographyResponsePublicKey(client: ClientViewModel, value) {
    this.outPutcryptographyResponsePublicKey(client, value);
    this.changeState(EntityStatusEnum.Update, client);
  }

  onClientUpdateChange(client: ClientViewModel) {
    this.changeState(EntityStatusEnum.Update, client);
  }

  changeState(newState: EntityStatusEnum, client: ClientViewModel) {
    if (client.EntityStatus != EntityStatusEnum.Add && newState == EntityStatusEnum.Update)
      client.EntityStatus = newState;
  }

  copy(textToCopy: string) {
    this._clipboardService.copyFromContent(textToCopy);
  }

  onDeleteClient(client: ClientViewModel, index: number) {
    ////if (client.id)
    ////  client.EntityStatus = EntityStatusEnum.Delete;
    ////else
    ////  this.clientList.splice(index, 1);

    //  client.EntityStatus = EntityStatusEnum.Delete;
    //  let copy = cloneObject(client);
    //  this.clientListAddEdit = [];
    //  super.pushAndOrderInList(this.clientListAddEdit, copy);
    //  this.saveAll();

    //  this.problemDetailClients = null;
    //  this.loadItems();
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

    }
  }

  backToCustomerList() {
    this.router.navigate(['/customers']);
  }

  resetProblemDetails() {
    this.problemDetailClients = null;
  }

  onAddClient(form: NgForm) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    let isFormValid: boolean = validateForm(form);
    if (isFormValid && !isEditMode) {
      let duplicateIndex = this.getDuplicateApiKeyIndex(this.addClintModel.apiKey, null);
      if (duplicateIndex >= 0) {
        super.getToastr().error("شناسه وارد شده با شناسه ردیف " + (duplicateIndex + 1) + " تکراری است. ");
      }
      else {
        this.addClintModel.EntityStatus = EntityStatusEnum.Add;
        this.isEditedRow = true;
        let copy = cloneObject(this.addClintModel);
        this.clientListAddEdit = [];
        super.pushAndOrderInList(this.clientListAddEdit, copy);
        this.saveAndApply();
        this.loadItems();
        form.reset();
        this.addClintModel = new ClientViewModel();
      }
    }
  }

  saveAll() {
    //let isEditMode = super.checkEditMode(this.editedRowIndex);
    //if (!isEditMode) {
    //  if (this.isSepah && this.isEditedRow) {
    //    this.displayConfirmationBox = true;
    //    this.sharedService.putData('آیا میخواهید پیامک ارسال شود؟');
    //    this.isEditedRow = false;
    //  } else {
    //    this.updateClients(false);
    //  }
    //}

  }

  saveAndApply() {
    if (this.isSepah && this.isEditedRow) {
      this.displayConfirmationBox = true;
      this.sharedService.putData('آیا میخواهید پیامک ارسال شود؟');
      this.isEditedRow = false;
    } else {
      this.updateClients(false);
    }
  }


  onSHA1(addClintModel: ClientViewModel, num: number) {

    super.setIsLoading(true);
    let textModel: TextModel = new TextModel();

    if (num == 1)
      textModel.text = addClintModel.password;
    else if (num == 2)
      textModel.text = addClintModel.cifStaticPassword;
    else if (num == 3)
      textModel.text = addClintModel.basicAuthPassword;

    this.clientManager.setSHA1(textModel).subscribe(
      (response) => {

        if (num == 1) {
          addClintModel.passwordMain = addClintModel.password;
          addClintModel.password = response;
        }
        else if (num == 2) {
          addClintModel.cifStaticPasswordMain = addClintModel.cifStaticPassword;
          addClintModel.cifStaticPassword = response;
        }
        else if (num == 3) {
          addClintModel.basicAuthPasswordMain = addClintModel.basicAuthPassword;
          addClintModel.basicAuthPassword = response;
        }

        super.setIsLoading(false);
      },
      (error) => {
        this.problemDetailClients = handleException(error, super.getToastr());
        //super.getToastr().error("برای رمزنگاری مقدار را وارد کنید");
        super.setIsLoading(false);
      }
    );
  }

  onSHA1Grid(dataItem, num: number) {

    super.setIsLoading(true);
    let textModel: TextModel = new TextModel();

    if (num == 1)
      textModel.text = dataItem.password;
    else if (num == 2)
      textModel.text = dataItem.cifStaticPassword;
    else if (num == 3)
      textModel.text = dataItem.basicAuthPassword;

    this.clientManager.setSHA1(textModel).subscribe(
      (response) => {

        if (num == 1)
          dataItem.password = response;
        else if (num == 2)
          dataItem.cifStaticPassword = response;
        else if (num == 3)
          dataItem.basicAuthPassword = response;

        super.setIsLoading(false);
      },
      (error) => {
        this.problemDetailClients = handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }
  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  //onSaveClient(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {

  //    let oldApiKey = getItemFromList(this.clientList, this.editClientModel.uniqueRowId);
  //    let duplicateIndex = this.getDuplicateApiKeyIndex(this.editClientModel.apiKey, oldApiKey.apiKey);
  //    if (duplicateIndex >= 0) {
  //      super.getToastr().error("شناسه وارد شده با شناسه ردیف " + (duplicateIndex + 1) + " تکراری است. ");
  //    }
  //    else {
  //      if (this.editClientModel.id)
  //        this.editClientModel.EntityStatus = EntityStatusEnum.Update;
  //      updateListItem(this.clientList, this.editClientModel, this.editClientModel.uniqueRowId);
  //    }
  //  }
  //}

  public getDuplicateApiKeyIndex(newApiKey: string, oldApiKey: string): number {
    if (newApiKey == oldApiKey)
      return -1;

    if (!isListEmpty(this.clientList)) {
      for (let i = 0; i < this.clientList.length; i++) {

        if (this.clientList[i].EntityStatus != EntityStatusEnum.Delete &&
          this.clientList[i].apiKey == newApiKey.trim())
          return i;
      }
      return -1;
    }
    return -1;
  }

  public filterChange(state): void {
    this.loadPagedItem();
  }

  public sortChange(state): void {
    this.loadPagedItem();
  }

  //isCustomerClientsListEmpty() {
  //  return isListEmpty(this.clientList);
  //}

  redirectToClientBusinessRuleAccess(client: any) {
    this.router.navigate(['/clientBusinessRuleAccess/' + client.id]);
  }

  onNoDeleteConfirmClicked() {
    this.clientForDelete = undefined;
    this.displayDeleteConfirmationBox = false;
  }

  onYesDeleteConfirmClicked() {
    //this.deleteClient(this.clientIdForDelete);
    this.displayDeleteConfirmationBox = false;

    this.clientForDelete.EntityStatus = EntityStatusEnum.Delete;
    let copy = cloneObject(this.clientForDelete);
    this.clientListAddEdit = [];
    super.pushAndOrderInList(this.clientListAddEdit, copy);
    this.saveAndApply();
    this.clientForDelete = undefined;
    this.problemDetailClients = null;
    this.loadItems();
  }

  deleteClient(clientId: number) {
    //  super.setIsLoading(true);
    //  this.clientManager.deleteClient(clientId).subscribe(
    //    (response) => {
    //      super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
    //      this.displayDeleteConfirmationBox = false;
    //      this.loadPagedItem();
    //      //this.getCustomerList();
    //      super.setIsLoading(false);
    //    },
    //    (error: Response) => {
    //      handleException(error, super.getToastr());
    //      this.displayDeleteConfirmationBox = false;
    //      super.setIsLoading(false);
    //    }
    //  );


  }

}

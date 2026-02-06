import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, generateRowNumber, handleException, isNullOrWhiteSpace, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ClientBusinessRuleAccessViewModel } from "../../../../shared/models/clientBusinessRuleAccess/clientBusinessRuleAccessView.model";
import { ClientManagment } from "../client.management";
import { ClientViewModel } from "../../../../shared/models/client/clientView.model";
import { Subscription } from "rxjs";

@Component({
  selector: 'app-clientBusinessRuleAccess',
  templateUrl: './clientBusinessRuleAccess.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ClientBusinessRuleAccessComponent extends BaseComponent implements OnInit {

  public componentName: string = "ClientBusinessRuleAccess";
  public clientBusinessRuleAccessList: ClientBusinessRuleAccessViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public clientBusinessRuleAccessIdForDelete: string;
  public problemDetailClientBusinessRuleAccess: ProblemDetail;
  public problemDetailEditClientBusinessRuleAccess: ProblemDetail;
  public addClientBusinessRuleAccessModel: ClientBusinessRuleAccessViewModel = new ClientBusinessRuleAccessViewModel();
  public kendoConsts: KendoConsts = new KendoConsts();
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public clientIdFromUrl: number = 0;
  public clientBusinessRuleAccessRouteSubscription: Subscription;
  public clientModel: ClientViewModel = new ClientViewModel();


  public clientList: ClientViewModel[]
  public clientListFiltered: ClientViewModel[]
  public clientSelected: ClientViewModel;
  public globalValue: string;
  myIntervalId: any;


  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor(
    private clientManager: ClientManagment,
    private router: Router,
    private route: ActivatedRoute,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    private translateServiceParameter: LanguageManagerService) {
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
    console.log("actions", this.userAccessList.actions.map(a => a.id));

    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        this.ManageAccesses();
      }
    } else {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddClientBusinessRuleAccess") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateClientBusinessRuleAccess") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteClientBusinessRuleAccess") > -1)
      this.HasDeleteAccess = true;
  }

  public clientBusinessRuleAccess(id: number): any {
    return this.clientBusinessRuleAccessList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'name': new FormControl(dataItem.name),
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

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }

  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = new FormGroup({
        'id': new FormControl(dataItem.id),
        'name': new FormControl(dataItem.name),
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
    this.problemDetailEditClientBusinessRuleAccess = null;
    super.setIsLoading(true);
    this.clientManager.updateClientBusinessRuleAccess(dataItem)
      .subscribe(
        (response) => {
          this.getClientBusinessRuleAccessList(this.clientIdFromUrl);
          super.getToastr().success("عملیات ویرایش رویداد با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditClientBusinessRuleAccess = handleException(error, super.getToastr());
          if (this.problemDetailEditClientBusinessRuleAccess == null)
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
      let message = 'آیا از حذف  ' + dataItem.child.name + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.clientBusinessRuleAccessIdForDelete = dataItem.id;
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

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.clientBusinessRuleAccessList), this.state) as any;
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

    this.clientBusinessRuleAccessList = null;
    this.displayDeleteConfirmationBox = false;
    this.clientBusinessRuleAccessRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.clientBusinessRuleAccessList = null;
        this.clientIdFromUrl = param['id'];
        this.getClientBusinessRuleAccessList(this.clientIdFromUrl);
        this.getClient(this.clientIdFromUrl);

      });
    setState(this);
    this.handleClientFilter("");

  }

  deleteclientBusinessRuleAccess(clientBusinessRuleAccessId: string) {

    super.setIsLoading(true);
    this.clientManager.deleteClientBusinessRuleAccess(clientBusinessRuleAccessId).subscribe(
      (response) => {

        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getClientBusinessRuleAccessList(this.clientIdFromUrl);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getClientBusinessRuleAccessList(clientId: number) {
    super.setIsLoading(true);
    this.clientManager.getClientBusinessRuleAccessList(clientId).subscribe(
      (response) => {
        this.clientBusinessRuleAccessList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.clientBusinessRuleAccessList = response;
          this.loadItems();
          generateRowNumber(this.clientBusinessRuleAccessList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateClientBusinessRuleAccess(ClientBusinessRuleAccessViewModel: ClientBusinessRuleAccessViewModel) {
    //  this.problemDetailEditClientBusinessRuleAccess = null;
    //  super.setIsLoading(true);
    //  this.clientManager.updateClientBusinessRuleAccess(ClientBusinessRuleAccessViewModel)
    //    .subscribe(
    //      (response) => {
    //        this.getClientBusinessRuleAccessList();
    //        super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
    //      },
    //      (error) => {
    //        this.problemDetailEditClientBusinessRuleAccess = handleException(error, super.getToastr());
    //        super.setIsLoading(false);
    //      }
    //    );
  }

  saveClientBusinessRuleAccess(form: NgForm) {
    this.addClientBusinessRuleAccessModel.parentId = this.clientIdFromUrl;
    this.addClientBusinessRuleAccessModel.childId = this.clientSelected.id;

    super.setIsLoading(true);
    this.clientManager.insertClientBusinessRuleAccess(this.addClientBusinessRuleAccessModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          form.reset();
          this.addClientBusinessRuleAccessModel = new ClientBusinessRuleAccessViewModel();
          this.getClientBusinessRuleAccessList(this.clientIdFromUrl);
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailClientBusinessRuleAccess = handleException(error, super.getToastr());
        }
      );
  }

  onClientBusinessRuleAccessSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveClientBusinessRuleAccess(form);
    }
  }

  onNoConfirmClicked() {
    this.clientBusinessRuleAccessIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteclientBusinessRuleAccess(this.clientBusinessRuleAccessIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (this.getIsLoading()) {
      event.preventDefault();
      return;
    }

    if (event.keyCode === ConstItem.EscKeyCode) {
      this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailClientBusinessRuleAccess = null;
    this.problemDetailEditClientBusinessRuleAccess = null;
  }


  getPagedClientList(value: string) {
    //super.setIsLoading(true);
    var queryString = "$top=10&$orderby=name";
    if (!isNullOrWhiteSpace(value))
      queryString += "&$filter=(contains(name,%27" + value + "%27))";
    this.clientManager.searchPagedClientList(null, null, queryString, null, null).subscribe(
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

  getClient(clientId: number) {
    super.setIsLoading(true);
    this.clientManager.getClient(clientId).subscribe(
      (response) => {
        this.clientModel = response;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  handleClientFilter(value) {
    //this.clientListFiltered = this.clientList.filter((s) => s.customerNameAndName.toLowerCase().indexOf(value.toLowerCase()) !== -1);
    //this.getPagedClientList(value);

    this.globalValue = value;
    this.clientListFiltered = [];
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
    this.myIntervalId = setInterval(() => {
      this.myFunction();
    }, 1000);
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

}

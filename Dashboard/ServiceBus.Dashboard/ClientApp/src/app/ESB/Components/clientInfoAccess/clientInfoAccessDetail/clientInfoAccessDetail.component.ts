import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subscription } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem, Messages } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, updateListItem, validateForm } from "../../../../shared/common/utility";
import { ClientInfoAccessViewModel } from "../../../../shared/models/clientInfoAccess/clientInfoAccessView.model";
import { ClientInfoAccessDetailViewModel } from "../../../../shared/models/clientInfoAccessDetail/clientInfoAccessDetailView.model";
import { ClientInfoAccessDetailWithState } from "../../../../shared/models/clientInfoAccessDetail/clientInfoAddessDetailWithState";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { SubscriptionManagement } from "../../subscription/subscription.management";
import { ClientInfoAccessManagement } from "../clientInfoAccess.management";
import { ClientManagment } from "../../client/client.management";
import { ClientModel } from "../../../../shared/models/client/client.model";
import { ClientViewModel } from "../../../../shared/models/client/clientView.model";

@Component({
  selector: 'app-clientInfoAccessDetail',
  templateUrl: './clientInfoAccessDetail.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ClientInfoAccessDetailComponent extends BaseComponent implements OnInit {

  public componentName: string = "ClientInfoAccessDetail";
  public clientInfoAccessDetailList: ClientInfoAccessDetailWithState[];
  public confirmationMessage: string;
  public clientInfoAccessDetailIdForDelete: number;
  public problemDetailAccessList: ProblemDetail;
  public problemDetailEdit: ProblemDetail;
  public addClientInfoAccessDetailModel: ClientInfoAccessDetailWithState = new ClientInfoAccessDetailWithState();
  public editClientInfoAccessDetailModel: ClientInfoAccessDetailWithState = new ClientInfoAccessDetailWithState();
  public kendoConsts: KendoConsts = new KendoConsts();
  public clientInfoAccessDetailViewModel: ClientInfoAccessDetailViewModel = new ClientInfoAccessDetailViewModel();
  public clientInfoAccessIdFromUrl: number = 0;
  public clientInfoAccessRouteSubscription: Subscription;
  public clientInfoAccessViewModel: ClientInfoAccessViewModel = new ClientInfoAccessViewModel();
  public clientList: ClientViewModel[] = [];

  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor(
    private clientInfoAccessManager: ClientInfoAccessManagement,
    private route: ActivatedRoute,
    private router: Router,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    private translateServiceParameter: LanguageManagerService,
    private subscriptionManagement: SubscriptionManagement,
    private clientManagment: ClientManagment) {
    super(toasterPara, translateServiceParameter);
  }

  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


  public access(id: number): any {
    return this.clientInfoAccessDetailList.find(x => x.id === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'access': new FormControl(dataItem.access),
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
        'access': new FormControl(dataItem.access),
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
    let isFormValid = (dataItem.access != "");
    if (isFormValid) {
      this.editClientInfoAccessDetailModel = dataItem;
      let isValidAccess = this.getIsValidAccessError(this.editClientInfoAccessDetailModel)
      if (isValidAccess != "") {
        super.getToastr().error(isValidAccess, "");
        return;
      }
      this.onSaveAccess(null);
      this.closeCurrentRow(sender);
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.onDeleteAccess(dataItem, rowIndex);
      this.loadItems();
    }
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    let filteredAccessList = this.clientInfoAccessDetailList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(filteredAccessList), this.state) as any;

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

    this.clientInfoAccessRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.clientInfoAccessDetailList = null;
        this.clientInfoAccessIdFromUrl = param['id'];
        this.getClientInfoAccessById(this.clientInfoAccessIdFromUrl);
      });

  }


  onAddClientInfoAccess(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      let getIsValidAccessError = this.getIsValidAccessError(this.addClientInfoAccessDetailModel)
      if (getIsValidAccessError != "") {
        super.getToastr().error(getIsValidAccessError, "");
        return;
      }

      this.addClientInfoAccessDetailModel.EntityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.addClientInfoAccessDetailModel);
      super.pushAndOrderInList(this.clientInfoAccessDetailList, copy);
      this.loadItems();
      form.reset();
      this.addClientInfoAccessDetailModel = new ClientInfoAccessDetailWithState();
    }
  }

  getIsValidAccessError(clientInfoAccessDetailWithState: ClientInfoAccessDetailWithState) {
    let result = "";
    if (clientInfoAccessDetailWithState.access.length != 7 ||
      clientInfoAccessDetailWithState.access.slice(0, 3) != "101" ||
      clientInfoAccessDetailWithState.access > "1013999")
      return "کد نامعتبر است";

    let filteredList =
      this.clientInfoAccessDetailList.filter(
        item => item.EntityStatus != EntityStatusEnum.Delete &&
          item.access == clientInfoAccessDetailWithState.access &&
          item.uniqueRowId != clientInfoAccessDetailWithState.uniqueRowId)
    if (filteredList.length > 0)
      return "رکورد تکراری است";
    return result;
  }

  onSaveAccess(form: NgForm) {
    if (this.editClientInfoAccessDetailModel.access)
      this.editClientInfoAccessDetailModel.EntityStatus = EntityStatusEnum.Update;
    updateListItem(this.clientInfoAccessDetailList, this.editClientInfoAccessDetailModel, this.editClientInfoAccessDetailModel.uniqueRowId);
  }

  onAccessUpdateChange(access: ClientInfoAccessDetailWithState) {
    this.changeState(EntityStatusEnum.Update, access);
  }

  changeState(newState: EntityStatusEnum, access: ClientInfoAccessDetailWithState) {
    if (access.EntityStatus != EntityStatusEnum.Add && newState == EntityStatusEnum.Update)
      access.EntityStatus = newState;
  }


  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      this.closeCurrentRow(this.grid);
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailAccessList = null;
    this.problemDetailEdit = null;
  }

  onDeleteAccess(access: ClientInfoAccessViewModel, index: number) {
    if (access.id)
      this.access(access.id).EntityStatus = EntityStatusEnum.Delete;
    else
      this.clientInfoAccessDetailList.splice(index, 1);

    this.problemDetailAccessList = null;
  }

  submitAll() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.problemDetailAccessList = null;
      if (this.clientInfoAccessDetailList) {
        super.setIsLoading(true)

        var queryString = "$filter=(basicAuthUsername eq %27" + this.clientInfoAccessViewModel.userName + "%27)";
        this.clientManagment.searchPagedClientList(null, null, queryString, null, null).subscribe(
          (response) => {
            var list = [];
            for (var i = 0; i < this.clientInfoAccessDetailList.length; i++) {
              if (this.clientInfoAccessDetailList[i].EntityStatus == EntityStatusEnum.Add) {
                list.push(this.clientInfoAccessDetailList[i].access);
              }
            }

            if (list.length > 0 && response.items.length != 1) {
              super.setIsLoading(false)
              super.getToastr().error("نام مشتری معادل 0 یا بیش از یک BasicAuthUsername در جدول Clients میباشد .", "");
              return;
            }
            else {
              this.updateMethod(response.items[0].id, list);
            }
          },
          (error) => {
            handleException(error, super.getToastr());
            super.setIsLoading(false);
            return;
          }
        );

      }
    }
  }

  updateMethod(clientId: number, list: any[]) {
    this.fillAccessField();
    this.clientInfoAccessManager.updateClientInfoAccess(this.clientInfoAccessViewModel)
      .subscribe((response) => {
         if (list.length > 0) {
          this.subscriptionManagement.subscriptionApiRulesByDefault(clientId, list)
            .subscribe((response) => {
              this.getClientInfoAccessById(this.clientInfoAccessIdFromUrl);
              super.getToastr().success(Messages.successMessage, "");
            }, (error) => {
              this.problemDetailAccessList = handleException(error, super.getToastr());
              super.setIsLoading(false);
            });
        }
        else {
          this.getClientInfoAccessById(this.clientInfoAccessIdFromUrl);
          super.getToastr().success(Messages.successMessage, "");
        }
      }, (error) => {
        this.problemDetailAccessList = handleException(error, super.getToastr());
        super.setIsLoading(false);
      });

  }

  getClientInfoAccessById(clientInfoAccessId: number) {
    super.setIsLoading(true);
    this.clientInfoAccessManager.getClientInfoAccess(clientInfoAccessId).subscribe(
      (response) => {
        this.clientInfoAccessViewModel = response;
        this.fillAccessList(this.clientInfoAccessViewModel);
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  fillAccessList(clientInfoAccessViewModel: ClientInfoAccessViewModel) {
    this.clientInfoAccessDetailList = new Array(0);

    for (var i = 0; i < 4000; i++) {
      if (clientInfoAccessViewModel.access[i] == '1') {
        let clientInfoAccessDetailModel = new ClientInfoAccessDetailWithState();
        clientInfoAccessDetailModel.access = "101" + String("0000" + i.toString()).slice(-4)
        this.clientInfoAccessDetailList.push(clientInfoAccessDetailModel);
      }
    }
  }

  fillAccessField() {
    let newStringArray = new Array(4000);//"0".repeat(4000).split("");
    for (var i = 0; i < 4000; i++) {
      newStringArray[i] = '0'
    }
    for (var i = 0; i < this.clientInfoAccessDetailList.length; i++) {
      var index = Number(this.clientInfoAccessDetailList[i].access.slice(-4));
      newStringArray[index] = '1';
    }
    this.clientInfoAccessViewModel.access = newStringArray.join("");
  }


}

import { Component, OnInit } from '@angular/core';
import { BaseComponent } from '../../../../shared/base.component';
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { AddAccountModel } from '../../../../shared/models/account/addAccount.model';
import { FormGroup, FormControl, Validators, NgForm } from '@angular/forms';
import { State, process } from "@progress/kendo-data-query";
import { KendoConsts } from '../../../../shared/common/kendoConsts';
import { ProblemDetail } from '../../../../shared/models/problemDetail.model';
import { CustomerManagment } from '../../customer/customer.management';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { SharedDataService } from '../../../../shared/sharedData.service';
import { AccountService } from "../account.service";
import { handleException, generateRowNumber, validateForm, cloneObject, sortByIdDescending, isNullOrWhiteSpace, setState, saveState } from "../../../../shared/common/utility";
import { UpdateAccountModel } from '../../../../shared/models/account/updateAccount.model';
import { AccountModel } from '../../../../shared/models/account/Account.model';
import { Observable } from 'rxjs/Observable';
import { ConstItem } from '../../../../shared/common/constItems';
import { Role } from '../../../../shared/models/account/role.model';
import { UserAccess } from '../../../../shared/models/role/userAccess.model';

@Component({
  selector: 'app-userManagement',
  templateUrl: './userManagement.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class UserManagementComponent extends BaseComponent implements OnInit {

  public componentName: string = "UserManagement";
  public addAccountModel: AddAccountModel = new AddAccountModel();
  private accountList: AccountModel[];
  private updateAccount: UpdateAccountModel;
  private roles: Role[];
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public problemDetailUser: ProblemDetail;
  private problemDetailEditUser: ProblemDetail;
  public displayDeleteConfirmationBox: boolean;
  private accountIdForDelete: number;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasUpdatePasswordAccess = false;
  public HasUpdateIsAdminAccess = false;
  public IsAdmin = false;

  constructor(
    private sharedDataService: SharedDataService,
    private accountService: AccountService,
    private router: Router,
    private toasterPara: ToastrService,
    translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }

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
        this.ManageAccesses();
      }
    } else {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasUpdateIsAdminAccess = true;
      this.HasUpdatePasswordAccess = true;
    }
  }

  ngOnInit() {

    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.accountList = null;
    this.displayDeleteConfirmationBox = false;
    this.getAccounts();
    this.getRoles();
    setState(this);
  }

  public getIsComponentDirty(): boolean {
    return false;
  }


  //-----------start grid functions------------------

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    //if (actions.indexOf("CreateAccount") > -1)
    //  this.HasCreateAccess = true;

    if (actions.indexOf("Delete") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("UpdateAccount") > -1 || actions.indexOf("ChangeRole") > -1 || actions.indexOf("UpdateCurrentAccount") > -1)
      this.HasUpdateAccess = true;
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'userName': new FormControl(dataItem.userName),
      'email': new FormControl(dataItem.email),
      'enable': new FormControl(dataItem.enable),
      'isAdmin': new FormControl(dataItem.isAdmin),
      'joinDate': new FormControl(dataItem.joinDate),
      'roles': new FormControl(dataItem.roles),
      'isAccessToConfigOperation': new FormControl(dataItem.isAccessToConfigOperation),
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
    this.gridData = process(cloneObject(this.accountList), this.state) as any;
  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }, formEdit): void {
    var account: AccountModel = dataItem;
    let isFormValid: boolean = validateForm(formEdit);
    isFormValid = isFormValid && (dataItem.userName != "");
    this.resetProblemDetails();
    if (isFormValid) {
      this.problemDetailEditUser = null;
      super.setIsLoading(true);
      this.updateAccount = new UpdateAccountModel();
      this.updateAccount.id = account.id;
      this.updateAccount.email = account.email;
      this.updateAccount.password = account.password;
      this.updateAccount.enable = account.enable;
      this.updateAccount.isAdmin = account.isAdmin;
      this.updateAccount.userName = account.userName;
      this.updateAccount.isAccessToConfigOperation = account.isAccessToConfigOperation;
      this.updateAccount.roles = account.roles.map(function (item) {
        return item.id;
      });

      this.accountService.updateAccount(this.updateAccount)
        .subscribe(
          (response) => {
            this.getAccounts();
            super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
            this.closeCurrentRow(sender);
            this.editedRowIndex = undefined;
          },
          (error) => {
            this.problemDetailEditUser = handleException(error, super.getToastr());
            if (this.problemDetailEditUser == null)
              this.closeCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = "آیا از حذف کاربر " + " <p class='direction'> " + dataItem.userName + " </p> " + " اطمینان دارید؟ ";
      this.sharedDataService.putData(message);
      this.accountIdForDelete = dataItem.id;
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

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.loadItems();
  }

  onItemSelect(item: any) {
    console.log(item);
  }

  onSelectAll(items: any) {
    console.log(items);
  }
  //-----------end grid functions------------------

  onAccountSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      super.setIsLoading(true);
      this.accountService.createAccount(this.addAccountModel)
        .subscribe(
          (response) => {
            this.getAccounts();
            super.getToastr().success(this.getLanguageManager().GetInfo_CustomerRegisterationWasSuccess(), "");
            form.reset();
            this.addAccountModel = new AddAccountModel();
          },
          (error) => {
            this.problemDetailUser = handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
    }
  }

  onNoConfirmClicked() {
    this.accountIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.accountService.deleteAccount(this.accountIdForDelete)
      .subscribe(
        (response) => {
          super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
          this.displayDeleteConfirmationBox = false;
          this.getAccounts();
          super.setIsLoading(false);
        },
        (error: Response) => {
          handleException(error, super.getToastr());
          this.displayDeleteConfirmationBox = false;
          super.setIsLoading(false);
        }
      );
  }

  resetProblemDetails() {
    this.problemDetailUser = null;
    this.problemDetailEditUser = null;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  getAccounts(): void {
    super.setIsLoading(true);
    this.accountService.getAccounts().subscribe(
      (response) => {
        if (response) {
          this.accountList = response;
          sortByIdDescending(this.accountList);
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

  getRoles(): void {
    super.setIsLoading(true);
    this.accountService.getRoles().subscribe(
      (response) => {
        if (response) {
          this.roles = response;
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

import { Component, OnInit, ViewChild } from '@angular/core';
import { CustomerService } from '../customer.service';
import { Response } from "@angular/http";
import { Subject } from 'rxjs/Rx';
import { Subscription } from 'rxjs/Subscription';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { PaginationInstance } from 'ngx-pagination';
import { forEach } from '@angular/router/src/utils/collection';
import { NgForm, FormGroup, FormControl, Validators } from '@angular/forms';
import { CustomerManagment } from '../customer.management';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../shared/base.component';
import { CustomerViewModel } from '../../../../shared/models/customer/customerView.model';
import { ProblemDetail } from '../../../../shared/models/problemDetail.model';
import { SharedDataService } from '../../../../shared/sharedData.service';
import { cloneObject, handleException, validateForm, isNullOrWhiteSpace, setState, saveState } from '../../../../shared/common/utility';
import { ConstItem } from '../../../../shared/common/constItems';
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { products } from './products';
import { GridDataResult, PageChangeEvent } from '@progress/kendo-angular-grid';
import { Observable } from 'rxjs/Observable';
//import { CategoriesService } from './northwind.service';
import { State, process, SortDescriptor } from '@progress/kendo-data-query';
import { concat } from 'rxjs/operators';
import { KendoConsts } from '../../../../shared/common/kendoConsts';
import { ExcelExportData } from '@progress/kendo-angular-excel-export';
import { JalaliPipe } from '../../../../shared/pipes/jalaliDate.pipe';
import { ActionModel } from '../../../../shared/models/role/action.model';
import { UserAccess } from '../../../../shared/models/role/userAccess.model';


@Component({
  selector: 'app-customer',
  templateUrl: './customer.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class CustomerComponent extends BaseComponent implements OnInit {

  public componentName: string = "Customer";
  public customerList: CustomerViewModel[];
  public tempCustomerList: CustomerViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public customerIdForDelete: number;
  public problemDetailCustomer: ProblemDetail;
  public problemDetailEditCustomer: ProblemDetail;
  public addcustomerModel: CustomerViewModel = new CustomerViewModel();
  public customerModelForEdit: CustomerViewModel;
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess= new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasClientsAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private customerManager: CustomerManagment, private router: Router, private toasterPara: ToastrService,
    private sharedDataService: SharedDataService, private translateServiceParameter: LanguageManagerService, private jalaliPipe: JalaliPipe) {
    super(toasterPara, translateServiceParameter);

    //This for all Export Excel
    //this.allData = this.allData.bind(this);

  }

  ngOnInit() {
    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.customerList = null;
    this.displayDeleteConfirmationBox = false;
    this.getCustomerList();

    setState(this);


    //var element = document.getElementById("kendo-gridId");
    //console.log(element);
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
        this.ManageAccesses();
      }
    } else {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasClientsAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateCustomer") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateCustomer") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteCustomer") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("UpdateCustomerClients") > -1 )
      this.HasClientsAccess = true;
  }

  public customer(id: number): any {
    return this.customerList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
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
    var customer = dataItem;
    let isFormValid: boolean = validateForm(formEdit);
    isFormValid = isFormValid && (dataItem.name != "");
    this.resetProblemDetails();
    if (isFormValid) {
      super.setIsLoading(true);
      this.customerManager.updateCustomer(customer)
        .subscribe(
          (response) => {
            this.getCustomerList();
            super.getToastr().success(this.getLanguageManager().GetInfo_EditCustomerSucceed(), "");
            this.closeCurrentRow(sender);
          },
          (error) => {
            this.problemDetailEditCustomer = handleException(error, super.getToastr());
            if (this.problemDetailEditCustomer == null)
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
      let message = "آیا از حذف مشتری " + " <p class='direction'> " + dataItem.name + " </p> " + " اطمینان دارید؟ ";
      this.sharedDataService.putData(message);
      this.customerIdForDelete = dataItem.id;
    }
  }

  //private closeEditor(grid, rowIndex = this.editedRowIndex) {
  //  grid.closeRow(rowIndex);
  //  this.editedRowIndex = undefined;
  //  this.formGroup = undefined;
  //}

  //public pageChange(event: PageChangeEvent): void {
  //  this.state.skip = event.skip;
  //  this.state.take = event.take;
  //  this.loadItems();
  //}

  //protected pageChange({ skip, take }: PageChangeEvent): void {
  //  this.state.skip = skip;
  //  this.state.pageSize = take;
  //  this.loadItems();
  //}

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.customerList), this.state) as any;//process(this.customerList, this.state) as any;

  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
      //this.resetProblemDetails();
    }
  }


  //this is used for All Export to Excel
  //public allData(): ExcelExportData {
  //   this.state.take = 50;
  //  var state1: State = { skip: 0 };
  //  const result: ExcelExportData = {

  //    data: process(this.customerList, state1).data,
  //  };

  //  return result;
  //}
  //////////////////////////////////////


  getCustomerList() {
    this.customerManager.getCustomerList().subscribe(
      (response) => {
        this.customerList = null;
        if (response) {
          this.customerList = response;
          this.customerList.forEach(item => {
            item.persianRegisteredDate = this.jalaliPipe.transform(item.registerDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
          })
          this.loadItems();
          this.tempCustomerList = cloneObject(this.customerList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  //updateCustomer(customer: CustomerViewModel) {
  //  this.problemDetailEditCustomer = null;
  //  super.setIsLoading(true);
  //  this.customerManager.updateCustomer(customer)
  //    .subscribe(
  //      (response) => {
  //        this.getCustomerList();
  //        super.getToastr().success(this.getLanguageManager().GetInfo_EditCustomerSucceed(), "");
  //      },
  //      (error) => {
  //        this.problemDetailEditCustomer = handleException(error, super.getToastr());
  //        super.setIsLoading(false);
  //      }
  //    );
  //}

  deleteCustomer(customerId: number) {
    super.setIsLoading(true);
    this.customerManager.deleteCustomer(customerId).subscribe(
      (response) => {
        super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
        this.displayDeleteConfirmationBox = false;
        this.getCustomerList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  saveCustomer(form: NgForm) {
    super.setIsLoading(true);
    this.customerManager.insertCustomer(this.addcustomerModel)
      .subscribe(
        (response) => {
          this.getCustomerList();
          super.getToastr().success(this.getLanguageManager().GetInfo_CustomerRegisterationWasSuccess(), "");
          form.reset();
          this.addcustomerModel = new CustomerViewModel();
        },
        (error) => {
          this.problemDetailCustomer = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  //gotoEditMode(customer: CustomerViewModel) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.customerList);
  //  this.customerModelForEdit = cloneObject(customer);
  //  customer.isEditMode = true;
  //}

  //cancelEdit(customer: CustomerViewModel) {
  //  this.resetProblemDetails();
  //  customer.isEditMode = false;
  //}

  onCustomerSubmit(form: NgForm) {

    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.saveCustomer(form);
    }
  }

  //onCustomerEditSubmit(form: NgForm) {
  //  this.resetProblemDetails();
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    this.updateCustomer(this.customerModelForEdit);
  //  }
  //}

  //onDeleteCustomer(customer: CustomerViewModel) {

  //  this.resetProblemDetails();
  //  this.displayDeleteConfirmationBox = true;
  //  let message = "آیا از حذف مشتری " + " <p class='direction'> " + customer.name + " </p> " + " اطمینان دارید؟ ";
  //  // this.getLanguageManager().GetInfo_DeleteCustomerConfirmMessage(customer.name);
  //  this.sharedDataService.putData(message);
  //  this.customerIdForDelete = customer.id;
  //}

  onNoConfirmClicked() {
    this.customerIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteCustomer(this.customerIdForDelete);
  }

  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.customerList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  redirectToCustomerClients(customer: CustomerViewModel) {
    this.router.navigate(['/customers/' + customer.id + '/clients']);
  }

  resetProblemDetails() {
    this.problemDetailCustomer = null;
    this.problemDetailEditCustomer = null;
  }

  //public searchOnTable() {
  //  this.customerList = [];
  //  for (let i = 0; i < this.tempCustomerList.length; i++) {
  //    let isFound: boolean = false;
  //    if (this.tempCustomerList[i].name.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempCustomerList[i].persianRegisteredDate.includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (isFound) {
  //      this.customerList.push(this.tempCustomerList[i]);
  //    }
  //  }
  //}
}

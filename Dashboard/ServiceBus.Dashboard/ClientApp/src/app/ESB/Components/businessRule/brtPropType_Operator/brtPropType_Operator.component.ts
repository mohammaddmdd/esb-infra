import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { BrtPropOperatorViewModel } from "../../../../shared/models/businessRule/brtPropOperator/brtPropOperatorView.model";
import { BrtPropTypeViewModel } from "../../../../shared/models/businessRule/brtPropType/brtPropTypeView.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { InputTypeEnum } from "../../../../shared/models/enum/inputType.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { BusinessRuleManagement } from "../businessRule.management";

@Component({
  selector: 'app-brtPropType_Operator',
  templateUrl: './brtPropType_Operator.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class BrtPropType_OperatorComponent extends BaseComponent implements OnInit {

  public componentName: string = "brtPropType_Operator";
  public displayDeleteConfirmationBox: boolean;


  ///PropType///
  public inputTypeList: EnumModel[];
  public brtPropTypeList: BrtPropTypeViewModel[];
  public brtPropTypeIdForDelete: string;
  public problemDetail: ProblemDetail;
  public addBrtPropTypeModel: BrtPropTypeViewModel = new BrtPropTypeViewModel();
  public brtDetailRouteSubscription: Subscription;
  public propTypeKendoConsts: KendoConsts = new KendoConsts();
  private propTypeGrid;
  //

  ///propOperator////
  public brtPropOperatorList: BrtPropOperatorViewModel[];
  public brtPropOperatorIdForDelete: string;
  public addBrtPropOperatorModel: BrtPropOperatorViewModel = new BrtPropOperatorViewModel();
  public propOperatorKendoConsts: KendoConsts = new KendoConsts();
  private propOperatorGrid;
  //////


  private userAccessList: UserAccess = new UserAccess()
  public HasPropTypeCreateAccess = false;
  public HasPropTypeUpdateAccess = false;
  public HasPropTypeDeleteAccess = false;
  public HasPropOperatorCreateAccess = false;
  public HasPropOperatorUpdateAccess = false;
  public HasPropOperatorDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private businessRuleManagement: BusinessRuleManagement) {
    super(toasterPara, translateServiceParameter);

  }
  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.brtDetailRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.brtPropTypeList = null;
        this.brtPropOperatorList = null;
        this.displayDeleteConfirmationBox = false;
        this.getBrtPropTypeList();
        this.inputTypeList = InputTypeEnum.getInputTypeList();
        this.getBrtPropOperatorList();
      });
    setState(this, "propOperatorState");
    setState(this, "propTypeState");
  }


  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedService.getUserAccessList().subscribe(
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
      this.HasPropTypeCreateAccess = true;
      this.HasPropTypeUpdateAccess = true;
      this.HasPropTypeDeleteAccess = true;
      this.HasPropOperatorCreateAccess = true;
      this.HasPropOperatorUpdateAccess = true;
      this.HasPropOperatorDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddBrtPropType") > -1)
      this.HasPropTypeCreateAccess = true;

    if (actions.indexOf("UpdateBrtPropType") > -1)
      this.HasPropTypeUpdateAccess = true;

    if (actions.indexOf("DeleteBrtPropType") > -1)
      this.HasPropTypeDeleteAccess = true;

    if (actions.indexOf("AddBrtPropOperator") > -1) 
      this.HasPropOperatorCreateAccess = true;

    if (actions.indexOf("UpdateBrtPropOperator") > -1)
      this.HasPropOperatorUpdateAccess = true;

    if (actions.indexOf("DeleteBrtPropOperator") > -1)
      this.HasPropOperatorDeleteAccess = true;

  }

  ////////////////////////propType////////
  public brtPropType(id: string): any {
    return this.brtPropTypeList.find(x => x.guid === id);
  }

  public propTypePageChange(event: PageChangeEvent): void {
    this.propTypeState.skip = event.skip;
    this.propTypeLoadItems();
  }

  propTypeCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public propTypeGridData: any[];
  public propTypesData: any[];
  public categories: any[];
  public propTypeFormGroup: FormGroup;
  private propTypeEditedRowIndex: number;

  public propTypeState: State = {
    skip: 0,
    take: this.propTypeKendoConsts.tinyTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private propTypeLoadItems(): void {
    this.resetProblemDetails();
    this.propTypeDataStateChange(this.propTypeState);
  }


  public propTypeEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.propTypeEditedRowIndex) || super.checkEditMode(this.propTypeEditedRowIndex);
    if (!isEditMode) {
      this.propTypeCloseCurrentRow(sender);
      this.propTypeFormGroup = this.propTypeCreateFormGroup(dataItem);
      this.propTypeEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.propTypeGrid = sender;
    }
  }

  public propTypeCancelHandler({ sender, rowIndex }) {
    this.propTypeCloseCurrentRow(sender);

  }

  public propTypeSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetail = null;
    let isFormValid = (dataItem.name != "") && (dataItem.title != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManagement.updateBrtPropType(dataItem)
        .subscribe(
          (response) => {
            this.getBrtPropTypeList();
            this.getBrtPropOperatorList();
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.propTypeCloseCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            if (this.problemDetail == null)
              this.propTypeCloseCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }
  }

  public propTypeRemoveHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.propTypeEditedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.name + ' اطمینان دارید؟ ');
      this.brtPropTypeIdForDelete = dataItem.id;
      this.brtPropOperatorIdForDelete = "";
    }
  }


  public propTypeDataStateChange(state): void {
    this.propTypeState = state;
    saveState(this, "propTypeState");
    if (this.brtPropTypeList)
      this.propTypeGridData = process(cloneObject(this.brtPropTypeList), state) as any;
  }



  private propTypeCloseCurrentRow(sender) {
    if (this.propTypeEditedRowIndex >= 0) {
      sender.closeRow(this.propTypeEditedRowIndex);
      this.propTypeEditedRowIndex = undefined;
      this.propTypeFormGroup = undefined;
      this.propTypeLoadItems();
    }
  }


  ////brtPropOperator//////
  public brtPropOperator(id: string): any {
    return this.brtPropOperatorList.find(x => x.guid === id);
  }

  public propOperatorPageChange(event: PageChangeEvent): void {
    this.propOperatorState.skip = event.skip;
    this.propOperatorLoadItems();
  }

  propOperatorCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public propOperatorGridData: any[];
  public propOperatorFormGroup: FormGroup;
  private propOperatorEditedRowIndex: number;

  public propOperatorState: State = {
    skip: 0,
    take: this.propOperatorKendoConsts.tinyTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private propOperatorLoadItems(): void {
    this.resetProblemDetails();
    this.propOperatorDataStateChange(this.propOperatorState);
  }

  public propOperatorEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.propOperatorEditedRowIndex) || super.checkEditMode(this.propTypeEditedRowIndex);
    if (!isEditMode) {
      this.propOperatorCloseCurrentRow(sender);
      this.propOperatorFormGroup = this.propOperatorCreateFormGroup(dataItem);
      this.propOperatorEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.propOperatorGrid = sender;
    }
  }

  public propOperatorCancelHandler({ sender, rowIndex }) {
    this.propOperatorCloseCurrentRow(sender);

  }

  public propOperatorSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetail = null;
    let isFormValid = (dataItem.name != "") && (dataItem.title != "") && (dataItem.propTypeId != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManagement.updateBrtPropOperator(dataItem)
        .subscribe(
          (response) => {
            this.getBrtPropOperatorList();
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.propOperatorCloseCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            if (this.problemDetail == null)
              this.propOperatorCloseCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }

  }

  public propOperatorRemoveHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.propOperatorEditedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.name + ' اطمینان دارید؟ ');
      this.brtPropOperatorIdForDelete = dataItem.id;
      this.brtPropTypeIdForDelete = "";
    }
  }


  public propOperatorDataStateChange(state): void {
    this.propOperatorState = state;
    saveState(this, "propOperatorState");
    if (this.brtPropOperatorList)
      this.propOperatorGridData = process(cloneObject(this.brtPropOperatorList), state) as any;
  }



  private propOperatorCloseCurrentRow(sender) {
    if (this.propOperatorEditedRowIndex >= 0) {
      sender.closeRow(this.propOperatorEditedRowIndex);
      this.propOperatorEditedRowIndex = undefined;
      this.propOperatorFormGroup = undefined;
      this.propOperatorLoadItems();
    }
  }

  //////////



  getBrtPropTypeList() {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtPropTypeList().subscribe(
      (response) => {
        this.brtPropTypeList = null;
        if (response) {
          this.brtPropTypeList = response;
          this.propTypeLoadItems();

        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  saveBrtPropType(form: NgForm) {
    super.setIsLoading(true);
    this.businessRuleManagement.insertBrtPropType(this.addBrtPropTypeModel)
      .subscribe(
        (response) => {
          this.getBrtPropTypeList();
          form.reset();
          this.addBrtPropTypeModel = new BrtPropTypeViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateBrtPropType(brtPropTypeViewModel: BrtPropTypeViewModel) {
    this.problemDetail = null;
    super.setIsLoading(true);
    this.businessRuleManagement.updateBrtPropType(brtPropTypeViewModel)
      .subscribe(
        (response) => {
          this.getBrtPropTypeList();
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteBrtPropType(brtPropTypeId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.deleteBrtPropType(brtPropTypeId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBrtPropTypeList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  onNoConfirmClicked() {
    this.brtPropTypeIdForDelete = "";
    this.brtPropOperatorIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    if (this.brtPropTypeIdForDelete != "") {
      this.deleteBrtPropType(this.brtPropTypeIdForDelete);
    }
    else
      if (this.brtPropOperatorIdForDelete != "") {
        this.deleteBrtPropOperator(this.brtPropOperatorIdForDelete);
      }
  }

  onPropTypePageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onPropOperatorPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }


  onBrtPropTypeSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.saveBrtPropType(form);
    }
  }

  onBrtPropOperatorSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.saveBrtPropOperator(form);
    }
  }




  resetProblemDetails() {
    this.problemDetail = null;
  }

  
  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.propTypeGrid)
        this.propTypeCloseCurrentRow(this.propTypeGrid);

      if (this.propOperatorGrid)
        this.propOperatorCloseCurrentRow(this.propOperatorGrid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();

    }
  }

  deleteBrtPropOperator(brtPropOperatorId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.deleteBrtPropOperator(brtPropOperatorId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBrtPropOperatorList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  public getInputTypeName(id: number): string {
    return InputTypeEnum.getInputTypeNameById(id);
  }


  getBrtPropOperatorList() {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtPropOperatorList().subscribe(
      (response) => {
        this.brtPropOperatorList = null;
        if (response) {
          this.brtPropOperatorList = response;
          this.brtPropOperatorList.forEach(item => {
            item.inputTypeName = this.getInputTypeName(item.inputType);
          });

          this.propOperatorLoadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  saveBrtPropOperator(form: NgForm) {
    super.setIsLoading(true);
    this.businessRuleManagement.insertBrtPropOperator(this.addBrtPropOperatorModel)
      .subscribe(
        (response) => {
          this.getBrtPropOperatorList();
          form.reset();
          this.addBrtPropOperatorModel = new BrtPropOperatorViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateBrtPropOperator(brtPropOperatorViewModel: BrtPropOperatorViewModel) {
    this.problemDetail = null;
    super.setIsLoading(true);
    this.businessRuleManagement.updateBrtPropOperator(brtPropOperatorViewModel)
      .subscribe(
        (response) => {
          this.getBrtPropOperatorList();
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }



}

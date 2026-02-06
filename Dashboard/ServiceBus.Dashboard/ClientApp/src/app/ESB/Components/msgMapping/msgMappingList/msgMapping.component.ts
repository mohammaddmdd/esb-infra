import { Component, OnInit, OnDestroy } from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject } from "rxjs";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { saveAs as importedSaveAs } from "file-saver";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { BaseComponent } from "../../../../shared/base.component";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { handleException, cloneObject, validateForm, isNullOrWhiteSpace, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { forEach } from "@angular/router/src/utils/collection";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { MsgMappingViewModel } from "../../../../shared/models/msgMapping/msgMappingView.model";
import { MsgMappingModel } from "../../../../shared/models/msgMapping/msgMapping.model";
import { ResultMessageModel } from "../../../../shared/models/resultMessage/resultMessage.model";
import { ResultMessageManagement } from "../../resultMessage/resultMessage.management";
import { MsgMappingManagement } from "../msgMapping.management";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-modele',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './msgMapping.component.html',
})

export class MsgMappingComponent extends BaseComponent implements OnInit, OnDestroy {
  public componentName: string = "MsgMapping";

  public subscription: Subscription;
  public problemDetailEditModule: ProblemDetail;
  public resultMessageList: ResultMessageModel[];
  public msgMappingList: MsgMappingModel[];
  public addMsgMappingModel: MsgMappingViewModel = new MsgMappingViewModel();
  public problemDetailMsgMapping: ProblemDetail;
  public problemDetailEdit: ProblemDetail;
  public problemDetailAddMsgMapping: ProblemDetail;
  public deleteMsgMappingModel: MsgMappingViewModel = new MsgMappingViewModel();
  public displayDeleteConfirmationBox: boolean;
  public displayFillRedisConfirmationBox: boolean;
  public resultMessageListFilter: ResultMessageModel[];
  public kendoConsts: KendoConsts = new KendoConsts();
  public resultMessagekendoConsts: KendoConsts = new KendoConsts();
  public gridData: any[];
  public formGroup: FormGroup;
  public resultMessageData: any[];
  public rscode: string = "";
  public selectedRscode: string[] = [];
  public selectableSettings: SelectableSettings;
  public checkboxOnly = false;

  private editedRowIndex: number;
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasFillOnRedisAccess = false;

  constructor(private sharedService: SharedDataService, private msgMappingManagement: MsgMappingManagement, private resultMessageManagement: ResultMessageManagement, private router: Router, private toasterPara: ToastrService, private translateServiceParameter: LanguageManagerService, private route: ActivatedRoute) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
  }

  ngOnInit(): void {

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.subscription = this.route.params
      .subscribe((param: Params) => {
        this.displayDeleteConfirmationBox = false;
        this.getResultMessageList();
        this.getMsgMappingList();
      });
  }



  ////////////////////////////////////////////////////////////////////////////////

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
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasFillOnRedisAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("InsertMsgMapping") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("DeleteMsgMapping") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("FillResultMessageOnRedis") > -1)
      this.HasFillOnRedisAccess = true;
  }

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
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);
  }

  //public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
  //    var msgMappingModel = dataItem;
  //    this.problemDetailEditModule = null;
  //    let isFormValid = (dataItem.ipgRsCode != "");
  //    if (isFormValid) {
  //        super.setIsLoading(true);
  //      this.msgMappingManagement.(msgMappingModel)
  //            .subscribe(
  //                (response) => {
  //                    this.getMsgMappingListById(this.moduleId);
  //                    if (response.isSuccess)
  //                        super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
  //                    else {
  //                        if (response.message == "Input field are null or empty." || response.message == "ESBRsCode must be numeric.")
  //                            super.getToastr().error("ESBRsCode معتبر نمیباشد.", "خطای فرمت داده");
  //                        else
  //                            super.getToastr().error(response.message, "");
  //                    }
  //                    this.closeCurrentRow(sender);
  //                    super.setIsLoading(false);
  //                },
  //                (error) => {
  //                    this.problemDetailEditModule = handleException(error, super.getToastr());
  //                    if (this.problemDetailEditModule == null)
  //                        this.closeCurrentRow(sender);
  //                    super.setIsLoading(false);
  //                }
  //            );
  //    }

  //}

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = "آیا از حذف منبع و کد مربوطه " + " <p class='direction'> " + dataItem.sourceName + ":" + dataItem.sourceRsCode + " </p> " + " اطمینان دارید؟ ";
      this.sharedService.putData(message);
      this.deleteMsgMappingModel.sourceRsCode = dataItem.sourceRsCode;
      this.deleteMsgMappingModel.sourceName = dataItem.sourceName;
    }
  }

  public fillRedis(): void {
    this.resetProblemDetails();
    this.displayFillRedisConfirmationBox = true;
    this.sharedService.putData('آیا از ثبت تمامی رکورد های پیام های سیستم در ردیس اطمینان دارید؟');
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
    this.gridData = process(cloneObject(this.msgMappingList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;

      this.msgMappingList.forEach(item => {
        this.closeCurrentRow(item);
      });

      this.loadItems();
    }
  }

  //////////////////////////////////////
  public resultMessageState: State = {
    skip: 0,
    take: this.resultMessagekendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: this.checkboxOnly,
      mode: 'single'
    };
  }

  public resultMessagepageChange(event: PageChangeEvent): void {
    this.resultMessageState.skip = event.skip;
    this.resultMessageloadItems();
  }

  public resultMessageDataStateChange(state): void {
    this.resultMessageState = state;
    saveState(this);
    this.resultMessageData = process(cloneObject(this.resultMessageList), this.resultMessageState) as any;
  }

  private resultMessageloadItems(): void {
    this.resetProblemDetails();
    this.resultMessageDataStateChange(this.resultMessageState);
  }

  public onSelectedKeysChange(e) {
    this.rscode = this.selectedRscode[0];
  }

  //////////////////////////////////////

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  getResultMessageList() {
    super.setIsLoading(true);
    this.resultMessageManagement.getResultMessageList().subscribe(
      (response) => {
        this.resultMessageList = response;
        this.resultMessageloadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  getMsgMappingList() {
    super.setIsLoading(true);
    this.msgMappingManagement.getMsgMappingList().subscribe(
      (response) => {
        this.msgMappingList = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  fillResultMessageOnRedis(): void {
    super.setIsLoading(true);
    this.msgMappingManagement.fillMsgMappingOnRedis().subscribe(
      (response) => {
        if (response)
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
        else
          super.getToastr().error(response.message, "");
        super.setIsLoading(false);
        this.displayFillRedisConfirmationBox = false;
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  fillRedisYesConfirmClicked(): void {
    this.fillResultMessageOnRedis();
  }

  fillRedisNoConfirmClicked(): void {
    this.displayFillRedisConfirmationBox = false;
  }

  onNoConfirmClicked() {
    this.deleteMsgMappingModel = new MsgMappingViewModel();
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.onDelete();
  }

  onDelete() {
    super.setIsLoading(true);
    this.msgMappingManagement.deleteMsgMapping(this.deleteMsgMappingModel).subscribe(
      (response) => {
        if (response) {
          super.getToastr().success("عملیات حذف با موفقیت انجام شد.", "");
          this.getMsgMappingList();
        }
        else
          super.getToastr().error(response.message, "");
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.endpointList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  onAddSubmit(form: NgForm) {
    this.resetProblemDetails();
    if (isNullOrWhiteSpace(this.addMsgMappingModel.sourceRsCode)) {
      super.getToastr().error("کد منبع معتبر نمی باشد.", "خطای فرمت داده");
      return;
    }
    if (isNullOrWhiteSpace(this.addMsgMappingModel.sourceName)) {
      super.getToastr().error("نام منبع معتبر نمی باشد.", "خطای فرمت داده");
      return;
    }
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      let alreadyExist = false;
      this.msgMappingList.forEach(item => {
        if (item.sourceRsCode == this.addMsgMappingModel.sourceRsCode && item.sourceName == this.addMsgMappingModel.sourceName) {
          alreadyExist = true;
        }
      });
      if (alreadyExist)
        super.getToastr().error(" برای این کدها قبلا رکورد ثبت شده است.", "");
      else
        this.saveMsgMapping(form);
    }
  }

  saveMsgMapping(form: NgForm) {
    super.setIsLoading(true);
    this.addMsgMappingModel.ipgRsCode = Number(this.rscode);
    this.msgMappingManagement.insertMsgMapping(this.addMsgMappingModel)
      .subscribe(
        (response) => {
          this.getMsgMappingList();
          if (response)
            super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          else
            super.getToastr().error(response.message, "");

          form.reset();
          this.addMsgMappingModel = new MsgMappingViewModel();
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailAddMsgMapping = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  private resetProblemDetails(): void {
    this.problemDetailEdit = null;
    this.problemDetailMsgMapping = null;
  }

  public getIsComponentDirty(): boolean {
    return false;
  }
}

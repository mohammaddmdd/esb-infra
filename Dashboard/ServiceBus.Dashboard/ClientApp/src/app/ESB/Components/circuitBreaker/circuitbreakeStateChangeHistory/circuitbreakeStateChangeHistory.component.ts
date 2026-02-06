import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import * as moment from 'jalali-moment';
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, datePickerConfig, generateRowNumberAny, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { saveAs as importedSaveAs } from "file-saver";
import { CircuitBreakerManagment } from "../circuitBreaker.management";
import { CircuitbreakeStateChangeHistoryModel } from "../../../../shared/models/circuitBreaker/circuitbreakeStateChangeHistory.model";
import { CircuitBreakerStateChangerEnum } from "../../../../shared/models/enum/circuitBreakerStateChanger.enum";

@Component({
  selector: 'app-circuitbreakeStateChangeHistory',
  templateUrl: './circuitbreakeStateChangeHistory.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' },
  styleUrls: ['./modal.component.css']
})

export class CircuitbreakeStateChangeHistoryComponent extends BaseComponent implements OnInit {

  public componentName: string = "circuitbreakeStateChangeHistory";
  public circuitbreakeStateChangeHistory: CircuitbreakeStateChangeHistoryModel[];
  public displayDeleteConfirmationBox: boolean;
  public displayReloadConfirmationBox: boolean;
  public circuitbreakeStateChangeHistoryId: number;
  public problemDetailCircuitbreakeStateChangeHistory: ProblemDetail;
  public circuitbreakeStateChangeHistoryModel: CircuitbreakeStateChangeHistoryModel = new CircuitbreakeStateChangeHistoryModel();
  public circuitbreakeStateChangeHistoryModelForEdit: CircuitbreakeStateChangeHistoryModel;
  public problemDetailEditCircuitbreakeStateChangeHistory: ProblemDetail;
  public selectedCircuitbreakeStateChangeHistoryId: number;
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempCircuitbreakeStateChangeHistory: CircuitbreakeStateChangeHistoryModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasBackupAccess = false;
  public HasRestoreAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;
  public showEditDialog: boolean = false;
  public circuitBreaker: string = "";
  datePickerConfig: any

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private circuitBreakerManager: CircuitBreakerManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private jalaliPipe: JalaliPipe) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.circuitbreakeStateChangeHistory = null;
    this.displayDeleteConfirmationBox = false;

    //this.getCircuitbreakeStateChangeHistory();
    setState(this);
    this.datePickerConfig = datePickerConfig;

    var formatDate = new Date().toISOString().slice(0, 10);
    this.circuitbreakeStateChangeHistoryModel.fromDate = formatDate;
    this.circuitbreakeStateChangeHistoryModel.toDate = formatDate;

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
      this.HasBackupAccess = true;
      this.HasRestoreAccess = true;
      this.HasDeleteAccess = true;
      this.HasDownloadAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);

    if (actions.indexOf("DeleteCircuitbreakeStateChangeHistory") > -1)
      this.HasDeleteAccess = true;

  }

  //public circuitbreakeStateChangeHistory(id: number): any {
  //  return this.circuitbreakeStateChangeHistory.find(x => x.id === id);
  //}

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: any[];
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

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var client = dataItem;
    this.problemDetailEditCircuitbreakeStateChangeHistory = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      //this.circuitBreakerManager.updateAppSetting(client)
      //  .subscribe(
      //    (response) => {
      //      this.getcircuitbreakeStateChangeHistory();
      //      super.getToastr().success("عملیات ویرایش تنظیمات با موفقیت انجام شد.", "");
      //      this.closeCurrentRow(sender);
      //      super.setIsLoading(false);
      //    },
      //    (error) => {
      //      this.problemDetailEditCircuitbreakeStateChangeHistory = handleException(error, super.getToastr());
      //      if (this.problemDetailEditCircuitbreakeStateChangeHistory == null)
      //        this.closeCurrentRow(sender);
      //      super.setIsLoading(false);
      //    }
      //  );
    }

  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف پشتیبان ' + dataItem.persianDateTime + ' اطمینان دارید؟ ');
      this.circuitbreakeStateChangeHistoryId = dataItem.guid;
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
    this.gridData = process(cloneObject(this.circuitbreakeStateChangeHistory), this.state) as any;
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

  getCircuitbreakeStateChangeHistory() {
    super.setIsLoading(true);
    this.circuitBreakerManager.getCircuitbreakeStateChangeHistoryList().subscribe(
      (response) => {
        this.circuitbreakeStateChangeHistory = null;
        if (response) {
          this.circuitbreakeStateChangeHistory = response;
          this.circuitbreakeStateChangeHistory.forEach(item => {
            item.persianLastChangeState = this.jalaliPipe.transform(item.lastChangeState, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
            item.circuitBreakerStateChangerText = this.getCircuitBreakerStateChangerName((item.circuitBreakerStateChanger));
          })
          this.loadItems();
          this.tempCircuitbreakeStateChangeHistory = cloneObject(this.circuitbreakeStateChangeHistory);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }



  redirectToBrDetail(circuitbreakeStateChangeHistory: CircuitbreakeStateChangeHistoryModel) {
    this.resetProblemDetails();
    this.showEditDialog = true;
    //this.sharedService.putData('آیا از انتقال فایل پشتیبان : ' + circuitbreakeStateChangeHistory.persianLastChangeState + ' به ردیس اطمینان دارید؟ ');
    //this.circuitbreakeStateChangeHistoryId = circuitbreakeStateChangeHistory.id;
    console.log(circuitbreakeStateChangeHistory.id);
    this.detailCircuitbreakeStateChangeHistory(circuitbreakeStateChangeHistory.id);

  }


  detailCircuitbreakeStateChangeHistory(circuitbreakeStateChangeHistoryId: number) {
    super.setIsLoading(true);
    this.circuitBreakerManager.detailCircuitbreakeStateChangeHistory(circuitbreakeStateChangeHistoryId).subscribe(
      (response) => {
        console.log(JSON.parse(JSON.stringify(response)));
        var jsonObject = JSON.parse(response);
        this.circuitBreaker = JSON.stringify(jsonObject, null, 2);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.showEditDialog = false;
        super.setIsLoading(false);
      }
    );
  }

  //deleteCircuitbreakeStateChangeHistory(circuitbreakeStateChangeHistoryId: number) {
  //  super.setIsLoading(true);
  //  this.circuitBreakerManager.deleteCircuitbreakeStateChangeHistory(circuitbreakeStateChangeHistoryId).subscribe(
  //    (response) => {
  //      super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
  //      this.displayDeleteConfirmationBox = false;
  //      this.getCircuitbreakeStateChangeHistory();
  //      super.setIsLoading(false);
  //    },
  //    (error: Response) => {
  //      handleException(error, super.getToastr());
  //      this.displayDeleteConfirmationBox = false;
  //      super.setIsLoading(false);
  //    }
  //  );
  //}

  onNoConfirmClicked() {
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    //this.deleteCircuitbreakeStateChangeHistory(this.circuitbreakeStateChangeHistoryId);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onCircuitbreakeStateChangeHistorySubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {

    }
  }

  resetProblemDetails() {
    this.problemDetailCircuitbreakeStateChangeHistory = null;
    this.problemDetailEditCircuitbreakeStateChangeHistory = null;
  }

  public getCircuitBreakerStateChangerName(id: number): string {
    return CircuitBreakerStateChangerEnum.getCircuitBreakerStateChangerNameById(id);
  }

  onNoConfirmEditClicked() {
    this.showEditDialog = false;
  }

  /////////////////////////////////////////////////////////////////////////////////////////////////////

  circuitbreakeStateChangeHistoryPreview(): void {
    //This essential because DateTimePicker not work properly for 1399-06-31

    if (!this.circuitbreakeStateChangeHistoryModel.toDate || !this.circuitbreakeStateChangeHistoryModel.fromDate) {
      super.getToastr().error(" اطلاعت پر نشده است.", "");
      return;
    }

    if (!moment.utc(this.circuitbreakeStateChangeHistoryModel.toDate, 'jYYYY-jMM-jDD').isValid() ||
      !moment.utc(this.circuitbreakeStateChangeHistoryModel.fromDate, 'jYYYY-jMM-jDD').isValid()) {
      super.getToastr().error("فرمت تاریخ نامعتبر است.", "");
      return;
    }

    let fromDate: Date = new Date(moment.utc(this.circuitbreakeStateChangeHistoryModel.fromDate, 'jYYYY-jMM-jDD').toISOString());
    let toDate: Date = new Date(moment.utc(this.circuitbreakeStateChangeHistoryModel.toDate, 'jYYYY-jMM-jDD').toISOString());
    if (fromDate > toDate) {
      super.getToastr().error("تاریخ شروع بزرگتر از تاریخ خاتمه است.", "");
      return;
    }

    let fromDate1 = moment.utc(this.circuitbreakeStateChangeHistoryModel.fromDate, 'jYYYY-jMM-jDD');
    let toDate1 = moment.utc(this.circuitbreakeStateChangeHistoryModel.toDate, 'jYYYY-jMM-jDD');
    let diff = Math.abs(fromDate1.diff(toDate1, 'days'));
    if (diff > 5) {
      super.getToastr().error("بازه تاریخ نباید بیشتر از 5 روز باشد.", "");
      return;
    }

    super.setIsLoading(true);
    this.circuitBreakerManager.showPreview(fromDate, toDate).subscribe(
      (response) => {
        if (response) {
          this.fillCircuitbreakeStateChangeHistoryItems(response)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );

  }

  fillCircuitbreakeStateChangeHistoryItems(circuitbreakeStateChangeHistoryItems) {
    this.circuitbreakeStateChangeHistory = null;
    if (circuitbreakeStateChangeHistoryItems) {
      this.circuitbreakeStateChangeHistory = circuitbreakeStateChangeHistoryItems;
      this.circuitbreakeStateChangeHistory.forEach(item => {
        item.persianLastChangeState = this.jalaliPipe.transform(item.lastChangeState, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
        item.circuitBreakerStateChangerText = this.getCircuitBreakerStateChangerName((item.circuitBreakerStateChanger));
      })
      this.loadItems();
      this.tempCircuitbreakeStateChangeHistory = cloneObject(this.circuitbreakeStateChangeHistory);
    }    //this.loadItems();
  }

  onPreviewSubmit(form: NgForm) {
    this.fillCircuitbreakeStateChangeHistoryItems(null);
    let isFormValid: boolean = validateForm(form);
    //This essential because DateTimePicker not work properly for 1399-06-31
    isFormValid = true;
    //
    if (isFormValid) {
      this.circuitbreakeStateChangeHistoryPreview();
    }

  }

  hotkeys(event) {
  }

  onClickClosePopUp(event) {
  }

}




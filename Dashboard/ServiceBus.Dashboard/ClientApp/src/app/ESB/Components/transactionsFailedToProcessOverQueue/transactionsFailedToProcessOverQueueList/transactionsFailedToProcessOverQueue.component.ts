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
import { TransactionsFailedToProcessOverQueueService } from "../transactionsFailedToProcessOverQueue.service";
import { KeysModel, TransactionsFailedToProcessOverQueueModel } from "../../../../shared/models/transactionsFailedToProcessOverQueue/transactionsFailedToProcessOverQueue.model";
import { SelectableSettings } from '@progress/kendo-angular-grid';

@Component({
  selector: 'app-transactionsFailedToProcessOverQueueComponent',
  templateUrl: './transactionsFailedToProcessOverQueue.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' },
  styleUrls: ['./modal.component.css']
})

export class TransactionsFailedToProcessOverQueueComponent extends BaseComponent implements OnInit {

  public componentName: string = "transactionsFailedToProcessOverQueue";
  public transactionsFailedToProcessOverQueue: TransactionsFailedToProcessOverQueueModel[];
  public displaySendConfirmationBox: boolean;
  public displayDeleteConfirmationBox: boolean;
  public displayReloadConfirmationBox: boolean;
  public transactionsFailedToProcessOverQueueId: number;
  public problemDetailCircuitbreakeStateChangeHistory: ProblemDetail;
  public transactionsFailedToProcessOverQueueModel: TransactionsFailedToProcessOverQueueModel = new TransactionsFailedToProcessOverQueueModel();
  public circuitbreakeStateChangeHistoryModelForEdit: TransactionsFailedToProcessOverQueueModel;
  public problemDetailEditTransactionsFailedToProcessOverQueue: ProblemDetail;
  public selectedTransactionsFailedToProcessOverQueueId: number;
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempTransactionsFailedToProcessOverQueue: TransactionsFailedToProcessOverQueueModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasBackupAccess = false;
  public HasRestoreAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;
  public showEditDialog: boolean = false;
  public transactionsFailedToProcessOverQueueData: string = "";
  datePickerConfig: any
  public selectedKeys: number[] = [];
  public keysResult: KeysModel = new KeysModel();

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };


  public selectableSettings: SelectableSettings;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private transactionsFailedToProcessOverQueueService: TransactionsFailedToProcessOverQueueService, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private jalaliPipe: JalaliPipe) {
    super(toasterPara, languageManagerParameter);
    this.setSelectableSettings();
  }

  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.transactionsFailedToProcessOverQueue = null;
    this.displayDeleteConfirmationBox = false;

    //this.getCircuitbreakeStateChangeHistory();
    setState(this);
    this.datePickerConfig = datePickerConfig;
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

    //if (actions.indexOf("DeleteCircuitbreakeStateChangeHistory") > -1)
    //  this.HasDeleteAccess = true;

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
    this.problemDetailEditTransactionsFailedToProcessOverQueue = null;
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
      this.transactionsFailedToProcessOverQueueId = dataItem.guid;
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
    this.gridData = process(cloneObject(this.transactionsFailedToProcessOverQueue), this.state) as any;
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
    this.transactionsFailedToProcessOverQueueService.getTransactionsFailedToProcessOverQueueList().subscribe(
      (response) => {
        this.transactionsFailedToProcessOverQueue = null;
        if (response) {
          this.transactionsFailedToProcessOverQueue = response;
          this.transactionsFailedToProcessOverQueue.forEach(item => {
            item.persianInsertDate = this.jalaliPipe.transform(item.insertDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
          })
          this.loadItems();
          this.tempTransactionsFailedToProcessOverQueue = cloneObject(this.transactionsFailedToProcessOverQueue);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: false,
      mode: 'multiple'
    };
  }


  public onSelectedKeysChange(e) {
    console.table(this.selectedKeys);
  }

  public sendHandler(): void {
    if (this.selectedKeys.length == 0) {
      super.getToastr().warning("حداقل یک سطر باید انتخاب گردد", "");
      return;
    }

    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      if (this.keysResult && this.keysResult.keys && this.keysResult.keys.length > 0)
        this.selectedKeys = this.keysResult.keys;
      this.sharedService.putData('آیا از ارسال سطرهای انتخاب شده به صف اطمینان دارید؟');
    }
  }

  onNoConfirmClicked() {
    this.selectedKeys = [];
    this.displaySendConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.sendKeys();
  }

  public sendKeys(): void {
    if (this.selectedKeys.length == 0) {
      super.getToastr().warning("آیتمی جهت ارسال به صف وجود ندارد.", "");
      return;
    }

    super.setIsLoading(true);
    this.transactionsFailedToProcessOverQueueService.sendToQueue(this.selectedKeys).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.selectedKeys = [];
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displaySendConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  redirectToBrDetail(transactionsFailedToProcessOverQueue: TransactionsFailedToProcessOverQueueModel) {
    this.resetProblemDetails();
    this.showEditDialog = true;
    //this.sharedService.putData('آیا از انتقال فایل پشتیبان : ' + circuitbreakeStateChangeHistory.persianLastChangeState + ' به ردیس اطمینان دارید؟ ');
    //this.transactionsFailedToProcessOverQueueId = transactionsFailedToProcessOverQueue.id;
    console.log(transactionsFailedToProcessOverQueue.id);
    this.detailTransactionsFailedToProcessOverQueue(transactionsFailedToProcessOverQueue.id);

  }


  detailTransactionsFailedToProcessOverQueue(transactionsFailedToProcessOverQueueId: number) {
    super.setIsLoading(true);
    this.transactionsFailedToProcessOverQueueService.detailTransactionsFailedToProcessOverQueue(transactionsFailedToProcessOverQueueId).subscribe(
      (response) => {
        console.log(JSON.parse(JSON.stringify(response)));
        var jsonObject = JSON.parse(response);
        this.transactionsFailedToProcessOverQueueData = JSON.stringify(jsonObject, null, 2);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.showEditDialog = false;
        super.setIsLoading(false);
      }
    );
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
    this.problemDetailEditTransactionsFailedToProcessOverQueue = null;
  }

  onNoConfirmEditClicked() {
    this.showEditDialog = false;
  }

  /////////////////////////////////////////////////////////////////////////////////////////////////////

  circuitbreakeStateChangeHistoryPreview(): void {
    //This essential because DateTimePicker not work properly for 1399-06-31

    if (!this.transactionsFailedToProcessOverQueueModel.toDate || !this.transactionsFailedToProcessOverQueueModel.fromDate) {
      super.getToastr().error(" اطلاعت پر نشده است.", "");
      return;
    }

    if (!moment.utc(this.transactionsFailedToProcessOverQueueModel.toDate, 'jYYYY-jMM-jDD').isValid() ||
      !moment.utc(this.transactionsFailedToProcessOverQueueModel.fromDate, 'jYYYY-jMM-jDD').isValid()) {
      super.getToastr().error("فرمت تاریخ نامعتبر است.", "");
      return;
    }

    let fromDate: Date = new Date(moment.utc(this.transactionsFailedToProcessOverQueueModel.fromDate, 'jYYYY-jMM-jDD').toISOString());
    let toDate: Date = new Date(moment.utc(this.transactionsFailedToProcessOverQueueModel.toDate, 'jYYYY-jMM-jDD').toISOString());
    if (fromDate > toDate) {
      super.getToastr().error("تاریخ شروع بزرگتر از تاریخ خاتمه است.", "");
      return;
    }

    let fromDate1 = moment.utc(this.transactionsFailedToProcessOverQueueModel.fromDate, 'jYYYY-jMM-jDD');
    let toDate1 = moment.utc(this.transactionsFailedToProcessOverQueueModel.toDate, 'jYYYY-jMM-jDD');
    let diff = Math.abs(fromDate1.diff(toDate1, 'days'));
    if (diff > 30) {
      super.getToastr().error("بازه تاریخ نباید بیشتر از 30 روز باشد.", "");
      return;
    }

    super.setIsLoading(true);
    this.transactionsFailedToProcessOverQueueService.showPreview(fromDate, toDate).subscribe(
      (response) => {
        if (response) {
          this.fillTransactionsFailedToProcessOverQueueItems(response)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );

  }

  fillTransactionsFailedToProcessOverQueueItems(circuitbreakeStateChangeHistoryItems) {
    this.transactionsFailedToProcessOverQueue = null;
    if (circuitbreakeStateChangeHistoryItems) {
      this.transactionsFailedToProcessOverQueue = circuitbreakeStateChangeHistoryItems;
      this.transactionsFailedToProcessOverQueue.forEach(item => {
        item.persianInsertDate = this.jalaliPipe.transform(item.insertDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
      })
      this.loadItems();
      this.tempTransactionsFailedToProcessOverQueue = cloneObject(this.transactionsFailedToProcessOverQueue);
    }    //this.loadItems();
  }

  onPreviewSubmit(form: NgForm) {
    this.fillTransactionsFailedToProcessOverQueueItems(null);
    let isFormValid: boolean = validateForm(form);
    //This essential because DateTimePicker not work properly for 1399-06-31
    isFormValid = true;
    //
    if (isFormValid) {
      this.circuitbreakeStateChangeHistoryPreview();
    }

  }

}




import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ThrottleModel } from "../../../../shared/models/throttle/throttle.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ThrottleManagment } from "../throttle.management";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { saveAs as importedSaveAs } from "file-saver";

@Component({
  selector: 'app-throttle',
  templateUrl: './throttle.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ThrottleComponent extends BaseComponent implements OnInit {

  public componentName: string = "throttle";
  public throttleList: ThrottleModel[];
  public displayDeleteConfirmationBox: boolean;
  public displayReloadConfirmationBox: boolean;
  public throttleId: string;
  public problemDetailThrottle: ProblemDetail;
  public throttleModel: ThrottleModel = new ThrottleModel();
  public throttleModelForEdit: ThrottleModel;
  public problemDetailEditThrottle: ProblemDetail;
  public selectedThrottleId: number;
  public appSettingId: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempThrottleList: ThrottleModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasBackupAccess = false;
  public HasRestoreAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private throttleManager: ThrottleManagment, private router: Router, private toasterPara: ToastrService,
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
    this.throttleList = null;
    this.displayDeleteConfirmationBox = false;

      this.getThrottleList();
    setState(this);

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
    if (actions.indexOf("BackupThrottle") > -1)
      this.HasBackupAccess = true;

    if (actions.indexOf("RestoreThrottle") > -1)
      this.HasRestoreAccess = true;

    if (actions.indexOf("DeleteThrottle") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("DownloadThrottleFile") > -1)
      this.HasDownloadAccess = true;
  }

  public throttle(id: number): any {
    return this.throttleList.find(x => x.id === id);
  }

  //AppSettingViewModel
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
    this.problemDetailEditThrottle = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      //this.throttleManager.updateAppSetting(client)
      //  .subscribe(
      //    (response) => {
      //      this.getThrottleList();
      //      super.getToastr().success("عملیات ویرایش تنظیمات با موفقیت انجام شد.", "");
      //      this.closeCurrentRow(sender);
      //      super.setIsLoading(false);
      //    },
      //    (error) => {
      //      this.problemDetailEditThrottle = handleException(error, super.getToastr());
      //      if (this.problemDetailEditThrottle == null)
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
      this.throttleId = dataItem.guid;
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
    this.gridData = process(cloneObject(this.throttleList), this.state) as any;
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
  downloadFile(throttle: ThrottleModel) {
    console.log(throttle.guid);
    super.setIsLoading(true);
    this.throttleManager.downloadThrottle(throttle.guid).subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        //change file to moduleName
        importedSaveAs(response, "Throttle.json");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  getThrottleList() {
    super.setIsLoading(true);
    this.throttleManager.getThrottleList().subscribe(
      (response) => {
        this.throttleList = null;
        if (response) {
          this.throttleList = response;
          this.throttleList.forEach(item => {
            item.persianDateTime = this.jalaliPipe.transform(item.dateTime, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
          })
          this.loadItems();
          this.tempThrottleList = cloneObject(this.throttleList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }



  redirectToBrDetail(throttle: ThrottleModel) {
    this.resetProblemDetails();
    this.displayReloadConfirmationBox = true;
    this.sharedService.putData('آیا از انتقال فایل پشتیبان : ' + throttle.persianDateTime + ' به ردیس اطمینان دارید؟ ');
    this.throttleId = throttle.guid;
  }


  deleteThrottle(throttleId: string) {
    super.setIsLoading(true);
    this.throttleManager.deleteThrottle(throttleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getThrottleList();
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
    this.throttleId = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteThrottle(this.throttleId);
  }

  onBackupClick() {
    super.setIsLoading(true);
    this.throttleManager.backupThrottle().subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayReloadConfirmationBox = false;
        this.getThrottleList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayReloadConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  ReloadThrottle(throttleId: string) {
    super.setIsLoading(true);
    this.throttleManager.reloadThrottle(throttleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayReloadConfirmationBox = false;
        this.getThrottleList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayReloadConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  onNoReloadConfirmClicked() {
    this.throttleId = "";
    this.displayReloadConfirmationBox = false;
  }

  onYesReloadConfirmClicked() {
    this.ReloadThrottle(this.throttleId);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onThrottleSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {

    }
  }



  resetProblemDetails() {
    this.problemDetailThrottle = null;
    this.problemDetailEditThrottle = null;
  }



  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.appSettingId);
    let target = event.target || event.srcElement;
    if (elem != null) {
      if (!(<HTMLElement>target).classList.contains("popUp")) {
        elem.style.visibility = "hidden";
      }
      else {
        elem.style.visibility = "";
      }
    }
  }


}




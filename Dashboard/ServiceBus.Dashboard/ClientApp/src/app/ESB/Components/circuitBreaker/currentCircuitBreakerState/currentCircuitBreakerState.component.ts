import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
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
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { saveAs as importedSaveAs } from "file-saver";
import { CircuitBreakerManagment } from "../circuitBreaker.management";
import { CurrentCircuitBreakerStateModel } from "../../../../shared/models/circuitBreaker/currentCircuitBreakerState.model";
import { CircuitBreakerStateChangerEnum } from "../../../../shared/models/enum/circuitBreakerStateChanger.enum";

@Component({
  selector: 'app-currentCircuitBreakerState',
  templateUrl: './currentCircuitBreakerState.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class CurrentCircuitBreakerStateComponent extends BaseComponent implements OnInit {

  public componentName: string = "currentCircuitBreakerState";
  public currentCircuitBreakerState: CurrentCircuitBreakerStateModel[];
  public displayDeleteConfirmationBox: boolean;
  public displayReloadConfirmationBox: boolean;
  public currentCircuitBreakerStateId: number;
  public problemDetailCurrentCircuitBreakerState: ProblemDetail;
  public currentCircuitBreakerStateModel: CurrentCircuitBreakerStateModel = new CurrentCircuitBreakerStateModel();
  public currentCircuitBreakerStateModelForEdit: CurrentCircuitBreakerStateModel;
  public problemDetailEditCurrentCircuitBreakerState: ProblemDetail;
  public CurrentCircuitBreakerStateIdId: number;
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempCurrentCircuitBreakerState: CurrentCircuitBreakerStateModel[];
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
    this.currentCircuitBreakerState = null;
    this.displayDeleteConfirmationBox = false;

    this.getCurrentCircuitBreakerState();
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

    if (actions.indexOf("RestoreCurrentCircuitBreakerState") > -1)
      this.HasRestoreAccess = true;

    if (actions.indexOf("DeleteCurrentCircuitBreakerState") > -1)
      this.HasDeleteAccess = true;

  }

  //public currentCircuitBreakerState(id: number): any {
  //  return this.currentCircuitBreakerState.find(x => x.id === id);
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
    this.problemDetailEditCurrentCircuitBreakerState = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      //this.circuitBreakerManager.updateAppSetting(client)
      //  .subscribe(
      //    (response) => {
      //      this.getCurrentCircuitBreakerState();
      //      super.getToastr().success("عملیات ویرایش تنظیمات با موفقیت انجام شد.", "");
      //      this.closeCurrentRow(sender);
      //      super.setIsLoading(false);
      //    },
      //    (error) => {
      //      this.problemDetailEditCurrentCircuitBreakerState = handleException(error, super.getToastr());
      //      if (this.problemDetailEditCurrentCircuitBreakerState == null)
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
      this.currentCircuitBreakerStateId = dataItem.guid;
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
    this.gridData = process(cloneObject(this.currentCircuitBreakerState), this.state) as any;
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

  getCurrentCircuitBreakerState() {
    super.setIsLoading(true);
    this.circuitBreakerManager.getCurrentCircuitBreakerStateList().subscribe(
      (response) => {
        this.currentCircuitBreakerState = null;
        if (response) {
          this.currentCircuitBreakerState = response;
          this.currentCircuitBreakerState.forEach(item => {
            item.persianCreationDateTime = this.jalaliPipe.transform(item.creationDateTime, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
            item.persianLastUpdateDateTime = this.jalaliPipe.transform(item.lastUpdateDateTime, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
            item.circuitBreakerStateChangerText = this.getCircuitBreakerStateChangerName((item.circuitBreakerStateChanger));
          })
          this.loadItems();
          this.tempCurrentCircuitBreakerState = cloneObject(this.currentCircuitBreakerState);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }



  redirectToBrDetail(currentCircuitBreakerState: CurrentCircuitBreakerStateModel) {
    this.resetProblemDetails();
    this.displayReloadConfirmationBox = true;
    this.sharedService.putData('آیا از انتقال فایل پشتیبان : ' + currentCircuitBreakerState.creationDateTime + ' به ردیس اطمینان دارید؟ ');
    this.currentCircuitBreakerStateId = currentCircuitBreakerState.id;
  }

  redirectToCloseCircuitManually(currentCircuitBreakerState: CurrentCircuitBreakerStateModel) {
    this.resetProblemDetails();
    this.CloseCircuitManually(currentCircuitBreakerState.circuitId);
  }

  CloseCircuitManually(circuitId: string) {
    super.setIsLoading(true);
    this.circuitBreakerManager.closeCircuitManually(circuitId).subscribe(
      (response) => {
        this.getCurrentCircuitBreakerState();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  //deleteCurrentCircuitBreakerState(currentCircuitBreakerStateId: number) {
  //  super.setIsLoading(true);
  //  this.circuitBreakerManager.deleteCurrentCircuitBreakerState(currentCircuitBreakerStateId).subscribe(
  //    (response) => {
  //      super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
  //      this.displayDeleteConfirmationBox = false;
  //      this.getCurrentCircuitBreakerState();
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
    //this.deleteCurrentCircuitBreakerState(this.currentCircuitBreakerStateId);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onCurrentCircuitBreakerStateSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {

    }
  }

  resetProblemDetails() {
    this.problemDetailCurrentCircuitBreakerState = null;
    this.problemDetailEditCurrentCircuitBreakerState = null;
  }

  public getCircuitBreakerStateChangerName(id: number): string {
    return CircuitBreakerStateChangerEnum.getCircuitBreakerStateChangerNameById(id);
  }

  onClickClosePopUp(event) {
  }

  hotkeys(event) {
  }

}




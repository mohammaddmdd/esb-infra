import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Observable, Subject, Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../../../shared/base.component";
import { ConstItem } from "../../../../../../shared/common/constItems";
import { KendoConsts } from "../../../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState } from "../../../../../../shared/common/utility";
import { AppSettingViewModel } from "../../../../../../shared/models/appSetting/appSettingView.model";
import { ApiAppSettingViewModel } from "../../../../../../shared/models/module/api/apiAppSetting/apiAppSettingView.model";
import { ApiWithState } from "../../../../../../shared/models/module/api/apiwithstate";
import { NotifierModel } from "../../../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../../../shared/sharedData.service";
import { AppSettingManagment } from "../../../../appSettings/appSetting.management";
import { ModuleManagment } from "../../../module.management";
import { TextModel } from "../../../../../../shared/models/appSetting/text.model";
import { UpdateAppSetting } from "../../../../../../shared/models/appSetting/updateAppSetting.model";
import { EnumModel } from "../../../../../../shared/models/enum.model";
import { ConfigTypeEnum } from "../../../../../../shared/models/enum/configType.enum";

@Component({
  selector: 'app-apiAppSetting',
  templateUrl: './apiAppSetting.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ApiAppSettingComponent extends BaseComponent implements OnInit {

  public componentName: string = "apiAppSetting";
  public apiAppSettingList: ApiAppSettingViewModel[];
  public appSettingList: AppSettingViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public apiAppSettingIdForDelete: string;
  public problemDetailapiStep: ProblemDetail;
  public addApiAppSettingModel: ApiAppSettingViewModel = new ApiAppSettingViewModel();
  public moduleIdFromUrl: string = "";
  public apiIdFromUrl: string = "";
  public apiAppSettingRouteSubscription: Subscription;
  public problemDetailEditApiStep: ProblemDetail;
  public selectedApiStepId: number;
  public apiStepId: string = "";
  
  public tempApiAppSettingList: ApiAppSettingViewModel[];
  public tempAppSettingList: AppSettingViewModel[];
  public selectedAppSetting: string[] = [];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  public appSettingKendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public apiModel: ApiWithState = new ApiWithState();
  public confirmationMessage: string;
  apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public checkboxOnly = false;
  public selectableSettings: SelectableSettings;
  public problemDetailEditAppSetting: ProblemDetail;
  private userAccessList: UserAccess = new UserAccess()
  public HasCreateAccess = false;
  public HasDeleteAccess = false;
  public HasAppSettingUpdateAccess = false;
  public configTypeList: EnumModel[];
  public HasAccessConfigOperation = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private moduleManager: ModuleManagment,
    private appSettingManagement: AppSettingManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private appSettingManager: AppSettingManagment) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
  }
  ngOnInit() {

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;

      if (this.userAccessList.isAdmin || this.userAccessList.isAccessToConfigOperation)
        this.HasAccessConfigOperation = true;

      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.apiAppSettingRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiAppSettingList = null;
        this.appSettingList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid'];
        this.moduleIdFromUrl = param['moduleid'];
        this.getAppSettingList();
        this.configTypeList = ConfigTypeEnum.getConfigTypeList();
        this.getApiAppSettingList(this.apiIdFromUrl);
        setState(this);
      });

  }



  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: this.checkboxOnly,
      mode: 'multiple'
    };
  }


  public mediatorPageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadAppSettingDataItems();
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
      this.HasAppSettingUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);

    if (actions.indexOf("AddApiAppSetting") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("DeleteApiAppSetting") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("UpdateAppSetting") > -1)
      this.HasAppSettingUpdateAccess = true;

  }

  public apiAppSetting(id: string): any {
    return this.apiAppSettingList.find(x => x.guid === id);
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
  public appSetingsData: any[];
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
  public apiAppSettingState: State = {
    skip: 0,
    take: this.appSettingKendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.apiAppSettingState);
  }

  private loadAppSettingDataItems(): void {
    this.resetProblemDetails();
    this.appSetingDataStateChange(this.state);
  }




  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.appSetting.key + ' اطمینان دارید؟ ');
      this.apiAppSettingIdForDelete = dataItem.appSettingId;
    }
  }


  public pageChange(event: PageChangeEvent): void {
    this.apiAppSettingState.skip = event.skip;
    this.loadAppSettingDataItems();
  }

  public dataStateChange(state): void {
    this.apiAppSettingState = state;
    saveState(this);
    
    this.gridData = process(cloneObject(this.apiAppSettingList), this.apiAppSettingState) as any;
  }

  public appSetingDataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.appSetingsData = process(cloneObject(this.appSettingList), this.state) as any;
  }




  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


  getApiAppSettingList(apiId: string) {
    super.setIsLoading(true);
    this.moduleManager.getApiAppSettingList(apiId).subscribe(
      (response) => {
        this.apiAppSettingList = null;
        if (response) {
          this.apiAppSettingList = response;
          this.loadItems();
          this.tempApiAppSettingList = cloneObject(this.apiAppSettingList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getAppSettingList() {
    super.setIsLoading(true);
    this.appSettingManagement.getAppSettingList().subscribe(
      (response) => {
        //this.apiAppSettingList = null;
        this.appSettingList = null;
        if (response) {
          this.appSettingList = response;
          this.appSettingList.forEach(item => {
            item.configTypeText = this.getConfigTypeName(item.configType);
          });
          this.loadAppSettingDataItems();
          this.tempAppSettingList = cloneObject(this.appSettingList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  public getConfigTypeName(id: number): string {
    return ConfigTypeEnum.getConfigTypeNameById(id);
  }


  saveapiAppSetting(form: NgForm) {

    if (this.selectedAppSetting.length == 0) {
      super.getToastr().error("لیست انتخاب شده خالی میباشد.", "");
      return;
    }

    super.setIsLoading(true);
    let observables: Observable<any>[] = [];
    for (let i = 0; i < this.selectedAppSetting.length; i++) {
      this.addApiAppSettingModel.appSettingId = this.selectedAppSetting[i];
      observables.push(this.moduleManager.insertApiAppSetting(cloneObject(this.addApiAppSettingModel), this.apiIdFromUrl));
    }

    Observable.forkJoin(observables)
      .subscribe(
        (response) => {
          this.selectedAppSetting = [];
          this.getApiAppSettingList(this.apiIdFromUrl);
          super.setIsLoading(false);
        },
        (error) => {
          this.selectedAppSetting = [];
          this.getApiAppSettingList(this.apiIdFromUrl);
          super.setIsLoading(false);
        }
      );

  }


  deleteApiAppSetting(appSettingId: string) {
    super.setIsLoading(true);
    this.moduleManager.deleteApiAppSetting(this.apiIdFromUrl, appSettingId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getApiAppSettingList(this.apiIdFromUrl);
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
    this.apiAppSettingIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteApiAppSetting(this.apiAppSettingIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onApiAppSettingSubmit(form: NgForm) {

    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.saveapiAppSetting(form);
    }

  }


  resetProblemDetails() {
    this.problemDetailapiStep = null;
    this.problemDetailEditApiStep = null;
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }


  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.apiStepId);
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

  public appSettingEditHandler({ sender, rowIndex, dataItem }) {

    if (dataItem.configType == ConfigTypeEnum.Operation && !this.HasAccessConfigOperation) {
      super.getToastr().error("شما دسترسی ویرایش کانفیگ‌های عملیاتی را ندارید.", "");
      super.setIsLoading(false);
      return;
    }

    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.grid = sender;
    }
  }

  public appSettingCancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public appSettingSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var client = dataItem;
    this.problemDetailEditAppSetting = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.appSettingManager.updateAppSetting(client)
        .subscribe(
          (response) => {
            this.getAppSettingList();
            this.getApiAppSettingList(this.apiIdFromUrl);
            super.getToastr().success("عملیات ویرایش تنظیمات با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditAppSetting = handleException(error, super.getToastr());
            if (this.problemDetailEditAppSetting == null)
              this.closeCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }

  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadAppSettingDataItems();
    }
  }

  onEncrypt(addAppSettingModel: AppSettingViewModel) {

    //if (addAppSettingModel.value.endsWith("=")) {
    //  super.getToastr().error("رشته انتخابی Base64 میباشد.", "");
    //  return 
    //}

    super.setIsLoading(true);
    let textModel: TextModel = new TextModel();
    textModel.text = addAppSettingModel.value
    this.appSettingManager.encryptRsa(textModel).subscribe(
      (response) => {
        this.displayDeleteConfirmationBox = false;
        //this.getAppSettingList();
        addAppSettingModel.value = response;
        addAppSettingModel.isEncrypted = true;
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

}

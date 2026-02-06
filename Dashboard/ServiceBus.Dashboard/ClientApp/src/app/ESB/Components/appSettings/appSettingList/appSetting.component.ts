import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { AppSettingManagment } from "../appSetting.management";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { AppSettingViewModel } from "../../../../shared/models/appSetting/appSettingView.model";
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
import { TextModel } from "../../../../shared/models/appSetting/text.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { ConfigTypeEnum } from "../../../../shared/models/enum/configType.enum";

@Component({
  selector: 'app-appSetting',
  templateUrl: './appSetting.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class AppSettingComponent extends BaseComponent implements OnInit {

  public componentName: string = "appSetting";
  public appSettingList: AppSettingViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public appSettingIdForDelete: string;
  public problemDetailAppSetting: ProblemDetail;
  public addAppSettingModel: AppSettingViewModel = new AppSettingViewModel();
  public appSettingModelForEdit: AppSettingViewModel;
  public problemDetailEditAppSetting: ProblemDetail;
  public selectedAppSettingId: number;
  public appSettingId: string = "";
  public appSettingsAdded: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempAppSettingList: AppSettingViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public configTypeList: EnumModel[];
  public HasAccessConfigOperation = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private appSettingManager: AppSettingManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, languageManagerParameter);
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
    this.appSettingList = null;
    this.displayDeleteConfirmationBox = false;

    this.appSettingsAdded = sessionStorage.getItem("appSettingsAdded");
    sessionStorage.removeItem("appSettingsAdded")
    this.configTypeList = ConfigTypeEnum.getConfigTypeList();

    this.getAppSettingList();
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
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddAppSetting") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateAppSetting") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteAppSetting") > -1)
      this.HasDeleteAccess = true;
  }

  public appSetting(id: number): any {
    return this.appSettingList.find(x => x.id === id);
  }

  public getConfigTypeName(id: number): string {
    return ConfigTypeEnum.getConfigTypeNameById(id);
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
    console.log(dataItem);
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

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var client = dataItem;
    this.problemDetailEditAppSetting = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.appSettingManager.updateAppSetting(client)
        .subscribe(
          (response) => {
            this.getAppSettingList();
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

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف تنظیمات ' + dataItem.key + ' اطمینان دارید؟ ');
      this.appSettingIdForDelete = dataItem.guid;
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
    this.gridData = process(cloneObject(this.appSettingList), this.state) as any;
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


  getAppSettingList() {
    super.setIsLoading(true);
    this.appSettingManager.getAppSettingList().subscribe(
      (response) => {
        this.appSettingList = null;
        if (response) {
          this.appSettingList = response;

          if (this.appSettingsAdded != null && this.appSettingsAdded.trim() != "") {
            var idList = this.appSettingsAdded.replace(/\s/g, '').trim().toLowerCase().split(",");
            if (idList.length > 0) {
              this.appSettingList = this.appSettingList.filter(x => idList.indexOf(x.guid.toLowerCase()) > -1);
              this.appSettingList.forEach(item => {
                item.configTypeText = this.getConfigTypeName(item.configType);
              });
            }
          }
          this.loadItems();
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

  saveAppSetting(form: NgForm) {
    if (this.addAppSettingModel.configType == ConfigTypeEnum.Operation && !this.HasAccessConfigOperation) {
      super.getToastr().error("شما دسترسی ثبت کانفیگ‌های عملیاتی را ندارید.", "");
      super.setIsLoading(false);
      return;
    }

    super.setIsLoading(true);
    this.appSettingManager.insertAppSetting(this.addAppSettingModel)
      .subscribe(
        (response) => {
          this.getAppSettingList();
          form.reset();
          this.addAppSettingModel = new AppSettingViewModel();
          super.getToastr().success("عملیات ثبت تنظیمات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailAppSetting = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateAppSetting(AppSetting: AppSettingViewModel) {
    this.problemDetailEditAppSetting = null;
    super.setIsLoading(true);
    this.appSettingManager.updateAppSetting(AppSetting)
      .subscribe(
        (response) => {
          this.getAppSettingList();
          super.getToastr().success("عملیات ویرایش تنظیمات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditAppSetting = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteAppSetting(moduleId: string) {
    super.setIsLoading(true);
    this.appSettingManager.deleteAppSetting(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getAppSettingList();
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
    this.appSettingIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteAppSetting(this.appSettingIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onAppSettingSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveAppSetting(form);
    }
  }

  showSubMenu(AppSetting: AppSettingViewModel) {
    this.selectedAppSettingId = AppSetting.id;
    this.appSettingId = "Menu_" + AppSetting.id;
  }



  resetProblemDetails() {
    this.problemDetailAppSetting = null;
    this.problemDetailEditAppSetting = null;
  }

  onAppSettingEditSubmit(form: NgForm) {
    this.selectedAppSettingId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateAppSetting(this.appSettingModelForEdit);
    }
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.moduleList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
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
  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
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




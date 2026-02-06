import { OnInit, Component, ViewChild, ElementRef } from "@angular/core";
import { ApiService } from "../api.service";
import { ToastrService } from "ngx-toastr";
import { isInteger } from "fast-json-patch/lib/helpers";
import { Subscription, Subject } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { EnumValues } from "enum-values";
import { Session } from "selenium-webdriver";
import { compare } from "fast-json-patch";
import { forEach } from "@angular/router/src/utils/collection";
import { BaseComponent } from "../../../../../shared/base.component";
import { ModuleViewModel } from "../../../../../shared/models/module/moduleView.model";
import { ApiWithState } from "../../../../../shared/models/module/api/apiwithstate";
import { ApiCreateModel } from "../../../../../shared/models/module/api/apiCreateModel";
import { EnumModel } from "../../../../../shared/models/enum.model";
import { ModuleStatusEnum } from "../../../../../shared/models/enum/modulestatus.enum";
import { NotifierModel } from "../../../../../shared/models/notifier.model";
import { ConstItem, Messages } from "../../../../../shared/common/constItems";
import { EntityStatusEnum } from "../../../../../shared/models/enum/entityStatus.enum";
import { MethodTypeEnum } from "../../../../../shared/models/enum/httpmethodtype.enum";
import { ProblemDetail } from "../../../../../shared/models/problemDetail.model";
import { validateForm, cloneObject, handleException, updateListItem, getNewGuid, setState, saveState } from "../../../../../shared/common/utility";
import { SharedDataService } from "../../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent, GridComponent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../../shared/common/kendoConsts";
import { EsbConnectionTypeEnum } from "../../../../../shared/models/enum/esbConnectionType.enum";
import { UrlModel } from "../../../../../shared/models/module/api/url.model";
import { ModuleService } from "../../module.service";
import { ZoneTypeEnum } from "../../../../../shared/models/enum/zoneType.enum";
import { saveAs as importedSaveAs } from "file-saver";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { PreventableEvent } from "@progress/kendo-angular-buttons/dist/es2015/preventable-event";
import { ActionModel } from "../../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../../shared/models/role/userAccess.model";
import { RunningStrategyEnum } from "../../../../../shared/models/enum/runningStrategy.enum";
import { ReverseGroupConfigEnum } from "../../../../../shared/models/enum/reverseGroupconfig.enum";
import { async } from "@angular/core/testing";
import { SendAckBeforeProcessEnum } from "../../../../../shared/models/enum/sendAckBeforeProcess.enum";

@Component({
  selector: 'app-api',
  templateUrl: './api.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ApiComponent extends BaseComponent implements OnInit {
  public componentName: string = "Api";
  public moduleModel: ModuleViewModel = new ModuleViewModel();
  public urlModel: UrlModel = new UrlModel();
  public apiList: ApiWithState[];
  public apiForImportList: ApiCreateModel[];
  public moduleStateRestful = ModuleStatusEnum.Restful;
  public moduleStateSoap = ModuleStatusEnum.Soap;
  public confirmationMessage: string;
  public displayDeleteConfirmationBox: boolean;
  public ApiIdForDelete: number;
  public moduleIdFromUrl: number = 0;
  public problemDetailApiList: ProblemDetail;
  public apiRouteSubscription: Subscription;
  public moduleTypeName: string;
  public editApiModel: ApiWithState = new ApiWithState();
  public addApiModel: ApiWithState = new ApiWithState();
  public MethodTypeEnum: EnumModel[];
  private isSelectedRestFile: boolean = true;
  private isSelectedRestUrl: boolean = false;
  public hasApiFile: boolean = false;
  private isSelectedSoapFile: boolean = true;
  private isSelectedSoapUrl: boolean = false;
  public isSelectApiFileForImportClicked: boolean = false;
  private selectItemsForImport: boolean = false;
  public problemDetailEdit: ProblemDetail;
  public compareServiceModel: CompareServiceModel = new CompareServiceModel();
  public apiFileForImportServiceModel: CompareServiceModel = new CompareServiceModel();
  public moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public soapModuleType = ModuleStatusEnum.Soap;
  public urlRegex = ConstItem.UrlRegex;
  public kendoConsts: KendoConsts = new KendoConsts();
  @ViewChild(GridComponent)
  private grid: GridComponent;
  @ViewChild('apifile')
  private apifile;
  public zoneTypeList: string[] = [];
  public runningStrategyList: EnumModel[];
  public executeModeTypeList: EnumModel[];
  public reverseGroupConfigList: EnumModel[];
  passThroughEsbConnectionType = EsbConnectionTypeEnum.PassThrough;
  public selectableSettings: SelectableSettings;
  public selectableSettingsForApi: SelectableSettings;
  public selectedApisForImport: string[] = [];
  public selectedApiGridIds: string[] = [];
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;
  public HasUploadAccess = false;
  public HasDeleteWsdlAccess = false;
  public HasDownloadWsdlAccess = false;
  public HasSaveWsdlAccess = false;
  public HasImportWsdlFileAccess = false;
  public HasImportWsdlUrlAccess = false;
  public HasImportSwaggerUrlAccess = false;
  public HasImportSwaggerFileAccess = false;
  public HasCompareAccess = false;
  public HasBrDetailAccess = false;
  public menuItems: string[];
  public appSettingsAdded: string[];
  public hasNewAppSetting: boolean = false;
  public formGroupData: FormGroup;
  public sendAckBeforeProcessList: EnumModel[];
  public isCloneSelected: boolean = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private apiService: ApiService,
    private moduleService: ModuleService,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedDataService: SharedDataService,
    private sharedService: SharedDataService,
    private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
    this.setSelectableSettingsForApi();

  }

  ngOnInit() {

    this.zoneTypeEnum.init(() => {
      this.zoneTypeList = this.zoneTypeEnum.zoneList;
    });

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.apiRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiList = null;
        this.apiForImportList = null;
        this.displayDeleteConfirmationBox = false;
        this.moduleIdFromUrl = param['moduleid'];
        //this.zoneTypeList = this.zoneTypeEnum.zoneList;
        this.runningStrategyList = RunningStrategyEnum.getRunningStrategyList();
        this.reverseGroupConfigList = ReverseGroupConfigEnum.getReverseGroupConfigList();
        this.sendAckBeforeProcessList = SendAckBeforeProcessEnum.getSendAckBeforeProcessList();
        this.getModuleById(this.moduleIdFromUrl);
      });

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
        this.menuItems = this.getMenuItems();
        this.ManageAccesses();
      }
    } else {
      this.menuItems = this.getMenuItems();

      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasDownloadWsdlAccess = true;
      this.HasDownloadAccess = true;
      this.HasDeleteWsdlAccess = true;
      this.HasCompareAccess = true;
      this.HasImportSwaggerUrlAccess = true;
      this.HasImportWsdlFileAccess = true;
      this.HasImportWsdlUrlAccess = true;
      this.HasSaveWsdlAccess = true;
      this.HasUploadAccess = true;
      this.HasImportSwaggerFileAccess = true;
      this.HasBrDetailAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateModuleApis") > -1) {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
    if (actions.indexOf("DownloadFile") > -1)
      this.HasDownloadAccess = true;
    if (actions.indexOf("ImportApis") > -1 && actions.indexOf("GetApiListFromFile") > -1)
      this.HasUploadAccess = true;

    if (actions.indexOf("DownloadWsdl") > -1)
      this.HasDownloadWsdlAccess = true;
    if (actions.indexOf("DeleteWsdl") > -1)
      this.HasDeleteWsdlAccess = true;

    if (actions.indexOf("SaveWsdlUrl") > -1 || actions.indexOf("SaveWsdlFile") > -1)
      this.HasSaveWsdlAccess = true;

    if (actions.indexOf("ImportWsdlUrl") > -1)
      this.HasImportWsdlUrlAccess = true;

    if (actions.indexOf("ImportWsdlFile") > -1)
      this.HasImportWsdlFileAccess = true;

    if (actions.indexOf("ImportSwaggerFile") > -1)
      this.HasImportSwaggerFileAccess = true;

    if (actions.indexOf("ImportSwaggerUrl") > -1)
      this.HasImportSwaggerUrlAccess = true;

    if (actions.indexOf("ConfirmActionCompare") > -1)
      this.HasCompareAccess = true;

    if (actions.indexOf("GetBusinessRuleMapWithRule") > -1)
      this.HasBrDetailAccess = true;
  }

  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push('ApiConfiguration');
      menuItems.push('ModuleApiRegexes');
      menuItems.push('ApiInputOutputTypes');
      menuItems.push('ApiAppSettings');
      menuItems.push('ApiCacheItems');
      menuItems.push('StaticValue');
      menuItems.push('Input Header');
      menuItems.push('Output Header');
    }
    else {
      var actions = this.userAccessList.actions.map(a => a.id);
      if (actions.indexOf("GetModuleApiStep") > -1)
        menuItems.push('ApiConfiguration');
      if (actions.indexOf("GetmoduleApiRegexs") > -1)
        menuItems.push('ModuleApiRegexes');
      if (actions.indexOf("GetModuleApiInputOutputTypes") > -1)
        menuItems.push('ApiInputOutputTypes');
      if (actions.indexOf("GetModuleApiAppSettings") > -1)
        menuItems.push('ApiAppSettings');
      if (actions.indexOf("GetModuleApiCacheItem") > -1) 
        menuItems.push('ApiCacheItems');
      if (actions.indexOf("GetStaticValues") > -1) 
        menuItems.push('StaticValue');
      if (actions.indexOf("GetModuleHeaders") > -1) {
        menuItems.push('Input Header');
        menuItems.push('Output Header');
      }


    }


    return menuItems;
  }

  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "ModuleApiRegexes":
        {
          this.redirectToModuleApiRegexes(dataItem);
          break;
        }
      case "ApiConfiguration":
        {
          this.redirectToModuleApiConfiguration(dataItem);
          break;
        }
      case "ApiInputOutputTypes":
        {
          this.redirectToModuleApiInputOutputTypes(dataItem);
          break;
        }
      case "ApiAppSettings":
        {
          this.redirectToApiAppSettings(dataItem);
          break;
        }
      case "ApiCacheItems":
        {
          this.redirectToModuleApiCacheApiItems(dataItem);
          break;
        }
      case "StaticValue":
        {
          this.redirectToStaticValue(dataItem);
          break;
        }
      case "Input Header":
        {
          this.redirectToModuleHeader(dataItem, 1);
          break;
        }
      case "Output Header":
        {
          this.redirectToModuleHeader(dataItem, 2);
          break;
        }
      default:
        {
          break;
        }
    }
  }
  redirectToModuleApiConfiguration(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + this.moduleIdFromUrl + '/apis/' + moduleApi.id + '/apiSteps']);
  }
  redirectToModuleApiRegexes(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + moduleApi.id + '/apis/' + moduleApi.id + '/apiRegexes']);
  }

  redirectToModuleApiInputOutputTypes(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + moduleApi.id + '/apis/' + moduleApi.id + '/apiInputOutputTypes']);
  }

  redirectToModuleApiCacheApiItems(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + moduleApi.id + '/apis/' + moduleApi.id + '/apiCacheItems']);
  }


  redirectToBrDetail(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + this.moduleIdFromUrl + '/apis/' + moduleApi.id + '/businessRules']);
  }

  redirectToApiAppSettings(moduleApi: ApiWithState) {
    this.router.navigate(['/modules/' + moduleApi.id + '/apis/' + moduleApi.id + '/apiAppSettings']);
  }

  redirectToAppSettings() {

    sessionStorage.setItem("appSettingsAdded", this.appSettingsAdded.toString());
    this.router.navigate(['/appSettings']);
  }

  redirectToStaticValue(moduleApi: ApiWithState) {
    console.log("moduleApi", moduleApi);
    this.router.navigate(['/staticValues/moduleApi/' + moduleApi.id])

  }

  redirectToModuleHeader(moduleApi: ApiWithState, headerIOType: number) {
    if (headerIOType == 1)
      this.router.navigate(['/headers/moduleApi/' + moduleApi.id + '/' + headerIOType.toString() + '/' + '1']);
    else
      this.router.navigate(['/headers/moduleApi/' + moduleApi.id + '/' + headerIOType.toString() + '/' + '2']);
  }

  //////////////////////////////////////

  public onRedirectToCreate() {
    this.router.navigate(['/modules/' + this.moduleIdFromUrl + '/apis/0/apiSteps']);
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: true,
      mode: 'multiple'
    };
  }
  public setSelectableSettingsForApi(): void {
    this.selectableSettingsForApi = {
      checkboxOnly: false,
      mode: 'multiple'
    };
  }

  public onSelectedKeysChange(e) {
    if (this.selectedApisForImport.length > 0) {
      this.selectItemsForImport = true;
    }
    else {
      this.selectItemsForImport = false;
    }
  }

  public api(id: number): any {
    return this.apiList.find(x => x.id === id);
  }

  //CustomerViewModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'operationId': new FormControl(dataItem.operationId),
      //'registerDate': new FormControl(dataItem.registerDate),
      //'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: any[];
  public apiForImportData: any[];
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


  public stateImport: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };


  private loadItems(): void {
    this.grid.autoFitColumns;
    this.problemDetailApiList = null;
    this.problemDetailEdit = null;
    this.dataStateChange(this.state);

  }
  private loadApiForImportItems(): void {
    this.grid.autoFitColumns;
    this.problemDetailApiList = null;
    this.problemDetailEdit = null;
    this.apisForImportStateChange(this.stateImport);

  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      setTimeout(() => {
        var input = <HTMLScriptElement>document.querySelector(`#irreversibleMediator`);
        input.focus();
      }, 0);
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;

    }
  }


  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.operationId != "") && (dataItem.name != "") && (dataItem.path != ""); //&& (dataItem.publicKey != "");
    if (dataItem.enableCaching == true && (!dataItem.cacheValidResponse || !dataItem.cacheExpireTime || !dataItem.cacheId)) {
      super.getToastr().error("فیلدهای اعتبارسنجی پاسخ، زمان انقضاء کش و کلید کش نباید خالی باشند.");
      super.setIsLoading(false);
    } else if (dataItem.runningStrategy != 0 && dataItem.enableTransactionGroup && dataItem.countTransactionGroup == 0) {
      super.getToastr().error("در صورت فعال بودن دسته بندی، فیلد تعداد در هر دسته نباید صفر باشد.");
      super.setIsLoading(false);
    } else if (isFormValid) {
      this.editApiModel = dataItem;
      this.onSaveApi(null);
      this.closeCurrentRow(sender);
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.onDeleteApi(dataItem, rowIndex);
      this.loadItems();
    }
  }

  //private closeEditor(grid, rowIndex = this.editedRowIndex) {
  //  grid.closeRow(rowIndex);
  //  this.editedRowIndex = undefined;
  //  this.formGroup = undefined;
  //}

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public apiForImportPageChange(event: PageChangeEvent): void {
    this.stateImport.skip = event.skip;
    this.loadApiForImportItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    let filteredApiList = this.apiList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(filteredApiList), this.state) as any;
  }

  public apisForImportStateChange(state): void {
    this.stateImport = state;
    if (this.apiForImportList.length > 0)
      this.apiForImportData = process(cloneObject(this.apiForImportList), this.stateImport) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////


  onAddApi(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.addApiModel.EntityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.addApiModel);
      super.pushAndOrderInList(this.apiList, copy);
      this.loadItems();
      form.reset();
      this.addApiModel = new ApiWithState();
    }
  }

  importRest(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.CompareRest();
    }
  }

  importSoap(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.CompareSoap();
    }
  }

  getapiList(moduleId: number) {
    this.isCloneSelected = false;
    super.setIsLoading(true);
    this.apiService.getApiByModuleId(moduleId).subscribe(
      (response) => {
        this.apiList = null;
        if (response) {
          //this.cancelEditModel(response);
          this.apiList = response;
          this.apiList.forEach(item => {
            item.methodTypeText = this.getMethodTypeName(item.methodType);
            item.zoneTypeText = this.getZoneTypeName(item.zone);
            item.runningStrategyText = this.getRunningStrategyName(item.runningStrategy);
            item.reverseGroupConfigText = this.getReverseGroupConfigName(item.reverseGroupConfig);
            item.sendAckBeforeProcessText = this.getSendAckBeforeProcessName1(item.sendAckBeforeProcessUI);
          });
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
  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }

  public getSendAckBeforeProcessName1(id: number): string {
    return SendAckBeforeProcessEnum.getSendAckBeforeProcessNameById(id);
  }

  public getRunningStrategyName(id: number): string {
    return RunningStrategyEnum.getRunningStrategyNameById(id);
  }

  public getReverseGroupConfigName(id: number): string {
    return ReverseGroupConfigEnum.getReverseGroupConfigNameById(id);
  }

  getModuleById(moduleId: number) {
    super.setIsLoading(true);

    this.moduleNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.moduleModel = event.data;
        this.getapiList(moduleId);
        this.MethodTypeEnum = MethodTypeEnum.getMethodTypeListByModuleType(this.moduleModel.moduleType);
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  onDeleteApi(api: ApiWithState, index: number) {
    if (api.id)
      this.api(api.id).EntityStatus = EntityStatusEnum.Delete;
    else
      this.apiList.splice(index, 1);

    this.problemDetailApiList = null;
  }

  //gotoEditMode(api: ApiWithState) {
  //  super.resetEditModeForList(this.apiList);
  //  this.editApiModel = cloneObject(api);
  //  api.isEditMode = true;
  //}

  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  CompareRest() {
    if (this.isSelectedRestUrl) {
      this.urlModel.url = this.compareServiceModel.url;
      this.importRestUrl(this.moduleIdFromUrl, this.urlModel)
    }
    if (this.isSelectedRestFile) {
      if (this.compareServiceModel.fileContent != null) {
        super.setIsLoading(true);
        this.apiService.importSwagerFile(this.moduleIdFromUrl, this.compareServiceModel.fileContent)
          .subscribe((response) => {
            sessionStorage.setItem("ImportContent", JSON.stringify(response));
            super.setIsLoading(false);
            this.router.navigate(['/compare/', this.moduleIdFromUrl]);
          }, (error) => {
            this.problemDetailEdit = handleException(error, super.getToastr());
            super.setIsLoading(false);
          });
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  CompareSoap() {
    if (this.isSelectedSoapUrl) {
      this.urlModel.url = this.compareServiceModel.url;
      this.importSoapUrl(this.moduleIdFromUrl, this.urlModel)
    }
    if (this.isSelectedSoapFile) {
      if (this.compareServiceModel.fileContent != null) {
        super.setIsLoading(true);
        this.apiService.importWsdlFile(this.moduleIdFromUrl, this.compareServiceModel.fileContent)
          .subscribe((response) => {
            sessionStorage.setItem("ImportContent", JSON.stringify(response));
            super.setIsLoading(false);
            this.router.navigate(['/compare/', this.moduleIdFromUrl]);
          }, (error) => {
            this.problemDetailEdit = handleException(error, super.getToastr());
            super.setIsLoading(false);
          });
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  onSaveApi(form: NgForm) {
    if (this.editApiModel.id)
      this.editApiModel.EntityStatus = EntityStatusEnum.Update;
    updateListItem(this.apiList, this.editApiModel, this.editApiModel.uniqueRowId);
  }

  //cancelEditApi(api: ApiWithState) {
  //  api.isEditMode = false;
  //}

  //gotoAddMode() {
  //  this.router.navigate(['/api/create']);
  //}

  //onNoConfirmClicked() {
  //  this.ApiIdForDelete = 0;
  //  this.displayDeleteConfirmationBox = false;
  //}

  onApiUpdateChange(api: ApiWithState) {
    this.changeState(EntityStatusEnum.Update, api);
  }

  changeState(newState: EntityStatusEnum, api: ApiWithState) {
    if (api.EntityStatus != EntityStatusEnum.Add && newState == EntityStatusEnum.Update)
      api.EntityStatus = newState;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //this.cancelEditModel(this.apiList);
      if (this.grid)
        this.closeCurrentRow(this.grid);
      //this.onNoConfirmClicked();
    }
  }

  //cancelEditModel(apilist) {
  //  super.resetEditModeForList(apilist);
  //}

  submitAll() {
    //let isvalid: boolean = super.validateEditModeItemInList(this.apiList);
    //if (isvalid) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.problemDetailApiList = null;
      if (this.apiList)
        super.setIsLoading(true);
      this.apiService.updateApiList(this.moduleIdFromUrl, this.apiList)
        .subscribe((response) => {
          super.setIsLoading(false);
          this.getapiList(this.moduleIdFromUrl)
          super.getToastr().success(Messages.successMessage, "");
        }, (error) => {
          this.problemDetailApiList = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
  }

  onSaveWsdlClicked(form: NgForm) {
    if (this.checkValidation(form)) {
      if (this.isSelectedSoapUrl) {
        this.urlModel.url = this.compareServiceModel.url;
        this.saveWsdlUrl(this.moduleIdFromUrl, this.urlModel);
      }
      if (this.isSelectedSoapFile) {
        if (this.compareServiceModel.fileContent != null) {
          this.saveWsdlFile();
        }
        else {
          super.getToastr().error(Messages.notFoundFile, "");
        }
      }
    }
  }

  onDeleteWsdlClicked() {
    this.displayDeleteConfirmationBox = true;
    this.sharedService.putData('آیا از حذف wsdl اطمینان دارید؟');
  }

  onNoConfirmClicked() {
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteWsdl();
  }

  onDownloadWsdlClick() {
    this.downloadWsdl(this.moduleIdFromUrl, this.moduleModel.moduleSection);
  }

  checkValidation(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode)
      return true;
    else
      return false;
  }

  downloadWsdl(moduleId: number, moduleSection: string) {
    super.setIsLoading(true);
    this.moduleService.downloadWsdl(moduleId).subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        importedSaveAs(response, moduleSection + ".wsdl");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  saveWsdlUrl(moduleId: number, url: UrlModel) {
    super.setIsLoading(true);
    this.apiService.saveWsdlUrl(moduleId, url).subscribe(
      (response) => {
        super.getToastr().success(Messages.successMessage, "");
        super.setIsLoading(false);
        this.moduleModel.hasWsdl = true;
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  saveWsdlFile() {
    super.setIsLoading(true);
    this.apiService.saveWsdlFile(this.moduleIdFromUrl, this.compareServiceModel.fileContent)
      .subscribe((response) => {
        super.getToastr().success(Messages.successMessage, "");
        super.setIsLoading(false);
        this.moduleModel.hasWsdl = true;
      }, (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  deleteWsdl() {
    super.setIsLoading(true);
    this.apiService.deleteWsdl(this.moduleIdFromUrl).subscribe(
      (response) => {
        super.getToastr().success(Messages.successMessage, "");
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
        this.moduleModel.hasWsdl = false;
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      });
  }

  uploadRest(file) {
    this.compareServiceModel.name = file[0].name;
    this.compareServiceModel.fileContent = file;
  }

  uploadSoap(file) {
    this.compareServiceModel.name = file[0].name;
    this.compareServiceModel.fileContent = file;
  }

  uploadApi(file) {
    if (file[0] != null)
      this.hasApiFile = true;

    this.apiFileForImportServiceModel.name = file[0].name;
    this.apiFileForImportServiceModel.fileContent = file;
    this.apiForImportData = [];
    this.isSelectApiFileForImportClicked = false;
  }

  importRestUrl(moduleId: number, url: UrlModel) {
    super.setIsLoading(true);
    this.apiService.importSwaggerUrl(moduleId, url).subscribe(
      (response) => {
        sessionStorage.setItem("ImportContent", JSON.stringify(response));
        this.router.navigate(['/compare/', this.moduleIdFromUrl]);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  importSoapUrl(moduleId: number, url: UrlModel) {
    super.setIsLoading(true);
    this.apiService.importWsdlUrl(moduleId, url).subscribe(
      (response) => {
        sessionStorage.setItem("ImportContent", JSON.stringify(response));
        super.setIsLoading(false);
        this.router.navigate(['/compare/', this.moduleIdFromUrl]);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());

      }
    );
  }

  changeRadioRestFile() {

    this.isSelectedRestFile = true;
    this.isSelectedRestUrl = false;
  }

  changeRadioRestUrl() {
    this.isSelectedRestFile = false;
    this.isSelectedRestUrl = true;
  }

  changeRadioSoapFile() {
    this.isSelectedSoapFile = true;
    this.isSelectedSoapUrl = false;
  }

  changeRadioSoapUrl() {
    this.isSelectedSoapFile = false;
    this.isSelectedSoapUrl = true;
  }

  redirectTochange(api: ApiWithState) {
    if (api.EntityStatus != EntityStatusEnum.Add)
      this.router.navigate(['/changes', api.id]);
    else
      super.getToastr().error("امکان تغییر پارامتر تا ثبت نهایی وجود ندارد.")
  }

  unTouchForm(form: NgForm) {
    for (let i in form.controls) {
      form.controls[i].markAsUntouched();
    }
    return form.valid;
  }

  getMethodTypeName(id: number) {
    return EnumValues.getNameFromValue(MethodTypeEnum, Number(id));
  }

  onDownloadApisClick() {
    this.downloadFile();
  }

  downloadFile() {
    super.setIsLoading(true);
    this.moduleService.downloadApisFile(this.moduleIdFromUrl).subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        //change file to moduleName
        importedSaveAs(response, this.moduleModel.moduleSection + "Apis.txt");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  compareApiForImportFile(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.isSelectApiFileForImportClicked = true;
      this.getApiFromFileList();
    }
  }

  importSelectedApis(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.importApis(false);
    }
  }

  cloneSelectedApis(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.importApis(true);
    }
  }

  importApis(isClone: boolean = false) {
    if (this.hasApiFile) {
      if (this.apiFileForImportServiceModel.fileContent != null) {
        super.setIsLoading(true);

        let selectedApis = [];
        var importList = this.apiForImportList;
        this.selectedApisForImport.forEach(function (value) {
          var item = importList.filter(item => item.operationId == value)[0] as ApiCreateModel;
          selectedApis.push(item);
        });

        this.appSettingsAdded = [];
        this.moduleService.importApis(this.moduleIdFromUrl, this.apiFileForImportServiceModel.fileContent, selectedApis, isClone)
          .subscribe(
            (response) => {
              this.appSettingsAdded = response;
              this.hasNewAppSetting = this.appSettingsAdded.length > 0;
              if (this.hasNewAppSetting)
                super.getToastr().warning("تنظیمات جدیدی اضافه شده‌اند که باید اصلاح شوند", "");
              else
                super.getToastr().success("عملیات بارگذاری با موفقیت انجام شد.", "");
              this.getapiList(this.moduleIdFromUrl);
              super.setIsLoading(false);
            },
            (error) => {
              this.problemDetailEdit = handleException(error, super.getToastr());
              this.getapiList(this.moduleIdFromUrl);
              super.setIsLoading(false);
            }
          );
        this.isSelectApiFileForImportClicked = false;
        this.selectItemsForImport = false;
        this.selectedApisForImport = [];
        this.hasApiFile = false;
        this.apiFileForImportServiceModel.name = "";
        this.apiFileForImportServiceModel.fileContent = "";
        this.apifile.nativeElement.value = '';
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  importApisFromText(selectedApis, isClone: boolean = false) {
    if (this.apiFileForImportServiceModel.fileContent != null) {
      //this.apiFileForImportServiceModel.
      super.setIsLoading(true);

      // let selectedApis = [];
      // var importList = this.apiForImportList;
      // this.selectedApisForImport.forEach(function (value) {
      //   var item = importList.filter(item => item.operationId == value)[0] as ApiCreateModel;
      //   selectedApis.push(item);
      // });

      this.appSettingsAdded = [];
      this.moduleService.importApisFromText(this.moduleIdFromUrl, this.apiFileForImportServiceModel.fileContent, selectedApis, isClone)
        .subscribe(
          (response) => {
            this.appSettingsAdded = response;
            this.hasNewAppSetting = this.appSettingsAdded.length > 0;
            if (this.hasNewAppSetting)
              super.getToastr().warning("تنظیمات جدیدی اضافه شده‌اند که باید اصلاح شوند", "");
            else
              super.getToastr().success("عملیات بارگذاری با موفقیت انجام شد.", "");
            this.getapiList(this.moduleIdFromUrl);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEdit = handleException(error, super.getToastr());
            this.getapiList(this.moduleIdFromUrl);
            super.setIsLoading(false);
          }
        );
      this.isSelectApiFileForImportClicked = false;
      this.selectItemsForImport = false;
      this.selectedApisForImport = [];
      this.hasApiFile = false;
      this.apiFileForImportServiceModel.name = "";
      this.apiFileForImportServiceModel.fileContent = "";
      this.apifile.nativeElement.value = '';
    }
    else {
      super.getToastr().error(Messages.notFoundFile, "");
    }
  }

  getApiFromFileList() {
    if (this.hasApiFile) {
      if (this.apiFileForImportServiceModel.fileContent != null) {
        super.setIsLoading(true);
        this.moduleService.getApiListFromFile(this.apiFileForImportServiceModel.fileContent, this.moduleIdFromUrl)
          .subscribe(
            (response) => {
              this.apiForImportList = response;
              this.loadApiForImportItems();
              super.setIsLoading(false);
            },
            (error) => {
              this.problemDetailEdit = handleException(error, super.getToastr());
              super.setIsLoading(false);
            }
          );
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  onGenerateGuid(addApiModel: ApiWithState) {
    addApiModel.cacheId = getNewGuid();
  }

  onCopyCloneApis() {
    super.setIsLoading(true);

    var _apis: ApiWithState[] = this.apiList;
    if (this.selectedApiGridIds.length == 0) {
      super.getToastr().warning("آیتمی انتخاب نشده است", "");
      super.setIsLoading(false);
      return;
    }

    this.moduleService.textApisFile(this.moduleIdFromUrl).subscribe(
      (response: string) => {
        let selected: string[] = [];

        this.selectedApiGridIds.forEach(function (value) {
          let item = _apis.filter(item => item.id == Number.parseInt(value))[0];
          selected.push(item.operationId);
        });


        let apis = response;
        let data = {};
        data['selected'] = selected;
        data['apis'] = apis;

        sessionStorage.setItem("CloneApiIds", JSON.stringify(data));
        super.setIsLoading(false);
      },
      (error) => {
        this.problemDetailEdit = handleException(error, super.getToastr());
        this.getapiList(this.moduleIdFromUrl);
        super.setIsLoading(false);
      }
    );
  }

  onPasteCloneApis() {
    let cloneApiIds = sessionStorage.getItem("CloneApiIds");

    if (!cloneApiIds) {
      super.getToastr().warning("سرویسی کپی نشده است", "");
      super.setIsLoading(false);
      return;
    }

    let clone = JSON.parse(cloneApiIds);
    let selected = clone['selected'];
    let apis = clone['apis'];

    this.apiFileForImportServiceModel.fileContent = apis;

    this.moduleService.getApiListFromText(this.apiFileForImportServiceModel, this.moduleIdFromUrl)
      .subscribe(
        (response) => {
          this.apiForImportList = response;

          let selectedApis = [];
          var importList = this.apiForImportList;
          selected.forEach(function (value) {
            var item = importList.filter(item => item.operationId == value)[0] as ApiCreateModel;
            selectedApis.push(item);
          });

          this.importApisFromText(selectedApis, true);

          super.setIsLoading(false);
          sessionStorage.removeItem("CloneApiIds");
          this.getapiList(this.moduleIdFromUrl);
        },
        (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          sessionStorage.removeItem("CloneApiIds");
          super.setIsLoading(false);
        }
      );
  }


  onRestoreCloneApis() {
    if (this.selectedApiGridIds.length == 0) {
      super.getToastr().warning("آیتمی انتخاب نشده است", "");
      return;
    }

    super.setIsLoading(true);
    this.moduleService.restoreClones(this.moduleIdFromUrl, this.selectedApiGridIds).subscribe(
      (response: string) => {
        this.selectedApiGridIds = [];
        this.getapiList(this.moduleIdFromUrl);
        super.setIsLoading(false);
        super.getToastr().success("بازگردانی با موفقیت انجام شد", "");
      },
      (error) => {
        super.setIsLoading(false);
      }
    );
  }

  public onSelectedKeysChangeApi(e) {
    this.gridData
    let isOkCloneId: boolean = true;

    this.selectedApiGridIds.forEach(element => {
      let itemFinded = this.gridData['data'].find(m => m.id == element);
      if (!itemFinded || !itemFinded.cloneFromApiId)
        isOkCloneId = false;
    });

    if (this.selectedApiGridIds.length > 0 && isOkCloneId)
      this.isCloneSelected = true;
    else
      this.isCloneSelected = false;
  }

}

export class CompareServiceModel {
  public url: string;
  public fileContent: any;
  public name: string;
}

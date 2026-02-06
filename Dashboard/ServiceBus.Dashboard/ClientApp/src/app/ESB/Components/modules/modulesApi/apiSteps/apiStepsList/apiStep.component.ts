import { Component, OnInit } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { EndpointManagment } from "../../../../endpoints/endpoint.management";
import { EndpointViewModel } from "../../../../../../shared/models/endpoint/endpointView.model";
import { ModuleManagment } from "../../../module.management";
import { BaseComponent } from "../../../../../../shared/base.component";
import { LanguageManagerService } from "../../../../../../shared/services/languageManager.service";
import { ConstItem } from "../../../../../../shared/common/constItems";
import { NotifierModel } from "../../../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../../../shared/sharedData.service";
import { sortByStepAscending } from "../../../../../../shared/common/utility";
import { forEach } from "@angular/router/src/utils/collection";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../../../shared/common/kendoConsts";
import { MediatorViewModel } from "../../../../../../shared/models/mediator/mediatorView.model";
import { MediatorManagment } from "../../../../mediators/mediator.management";
import 'rxjs/add/operator/filter';
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { ApiStepService } from "../../apiSteps/apiStep.service";
import { ApiWithState } from "../../../../../../shared/models/module/api/apiwithstate";
import { ApiStepViewModel } from "../../../../../../shared/models/module/api/apiStep/apiStepView.model";
import { EnumModel } from "../../../../../../shared/models/enum.model";
import { ZoneTypeEnum } from "../../../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../../../shared/models/role/userAccess.model";
import { MediatorTypeEnum } from "../../../../../../shared/models/enum/mediatorType.enum";
import { CryptographyAlgorithmEnum } from "../../../../../../shared/models/enum/cryptographyAlgorithm.enum";
import { EnumValues } from "enum-values";
import { MediatorStepEnum, StepRunningEnum } from "../../../../../../shared/models/enum/apiStepTypes.enum";
import { MediatorModel } from "../../../../../../shared/models/mediator/mediator.model";
import { SendAckBeforeProcessEnum } from "../../../../../../shared/models/enum/sendAckBeforeProcess.enum";

@Component({
  selector: 'app-apiStep',
  templateUrl: './apiStep.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ApiStepComponent extends BaseComponent implements OnInit {

  public componentName: string = "apiStep";
  public apiStepList: ApiStepViewModel[];
  public mediatorList: MediatorViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public apiStepIdForDelete: string;
  public problemDetailapiStep: ProblemDetail;
  public addApiStepModel: ApiStepViewModel = new ApiStepViewModel();
  public apiStepModelForEdit: ApiStepViewModel;
  public moduleIdFromUrl: string = "";
  public apiIdFromUrl: string = "";
  public apiStepRouteSubscription: Subscription;
  public problemDetailEditApiStep: ProblemDetail;
  public selectedApiStepId: number;
  public apiStepId: string = "";
  public mediatorId: string = "";
  public zoneTypeList: string[];
  public cryptographyAlgorithmList: EnumModel[];
  public sendAckBeforeProcessList: EnumModel[];
  public endpointList: EndpointViewModel[];
  public endpointListFiltered: EndpointViewModel[];
  public endpointAddressSelected: EndpointViewModel = new EndpointViewModel();

  public menuItems: string[];

  public tempApiStepList: ApiStepViewModel[];
  public tempMediatorList: MediatorViewModel[];
  public selectedMediator: string[] = [];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  public stepKendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public apiModel: ApiWithState = new ApiWithState();
  public confirmationMessage: string;
  apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public checkboxOnly = false;
  public selectableSettings: SelectableSettings;
  private userAccessList: UserAccess = new UserAccess()
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public MediatorStepEnum: MediatorStepEnum[];
  public StepRunningEnum: StepRunningEnum[];
  public tabTypeBox: string = 'detail';// 'detail';//''
  public isUpdateMode: boolean = false;
  public selectableSettingsStep: SelectableSettings;
  public apiStepSelectedIds: string[] = [];
  eventsSubjectSelectedId: Subject<string> = new Subject<string>();

  public HasViewMediatorsAccess = false;
  public HasViewMediatorStandardAccess = false;
  public HasViewParamsAccess = false;
  public HasViewMappingParamsAccess = false;
  public HasViewMappingDataAccess = false;
  public HasViewDecisionAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private endpointManagment: EndpointManagment,
    private moduleManager: ModuleManagment,
    private mediatorManagment: MediatorManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, translateServiceParameter);
    this.stepKendoConsts.defaultTakeCount = 50;
    this.kendoConsts.defaultTakeCount = 50;

    this.setSelectableSettings();
  }
  ngOnInit() {

    this.selectableSettingsStep = {
      checkboxOnly: false,
      mode: 'single'
    };

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined) {
        this.menuItems = this.getMenuItems();
        this.CheckAccess();
      }
      else {
        this.menuItems = this.getMenuItems();
        this.GetUserAccessList();
      }
    });

    this.apiStepRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiStepList = null;
        this.mediatorList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid'];
        this.moduleIdFromUrl = param['moduleid'];
        if (this.apiIdFromUrl != "0")
          this.isUpdateMode = true;
        if (this.isUpdateMode) {
          this.getMediatorList();
          this.getEndpointList();
          this.getApiByApiId(this.apiIdFromUrl);
        }

        setState(this);
      });

    this.MediatorStepEnum = MediatorStepEnum.getMethodTypeList();
    this.StepRunningEnum = StepRunningEnum.getMethodTypeList();
  }

  public callbackChangeSelectedStep(stepId: string) {
    console.log('callbackChangeSelectedStep: ' + stepId);
    this.apiStepSelectedIds = [stepId];
    this.eventsSubjectSelectedId.next(this.apiStepSelectedIds[0]);
    this.getApiStepList(this.apiIdFromUrl);
  }

  public onSelectedKeysChange(e) {
    this.mediatorId = this.selectedMediator[0];
  }

  public tabSwitch(type, isReloadSelected: boolean = true) {
    this.tabTypeBox = type;
    if (isReloadSelected) {
      this.apiStepSelectedIds = [];
      setTimeout(() => { this.eventsSubjectSelectedId.next(); }, 350);
    }
    else
      setTimeout(() => { this.eventsSubjectSelectedId.next(this.apiStepSelectedIds[0]); }, 350);
  }

  public onSelectedStepKeysChange(e) {
    //console.table(this.apiStepSelectedIds);
    if (e[0]) {
      let step = this.gridData['data'].find(m => m.guid == e[0]);

      if (step.mediatorStepKind == 0)
        this.tabSwitch('mediator-standard', false);
      else if (step.mediatorStepKind == 2)
        this.tabSwitch('mapping-params', false);
      else if (step.mediatorStepKind == 3)
        this.tabSwitch('mapping-data', false);
      else if (step.mediatorStepKind == 4)
        this.tabSwitch('decision', false);
      else
        this.tabSwitch('detail', false);
    }
    else {
      this.apiStepSelectedIds = [];
      this.eventsSubjectSelectedId.next();
    }
    // let txt = this.gridData['data'].find(m => m.guid == e[0]);
    // this.selectedApiStepText = txt.stepName + '';
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: this.checkboxOnly,
      mode: 'single'
    };
  }


  public mediatorPageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadMediatorsDataItems();
  }



  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push('Input Header');
      menuItems.push('Output Header');
    }
    else {
      var actions = this.userAccessList.actions.map(a => a.id);
      //if (actions.indexOf("GetModuleApiStep") > -1)
      //  menuItems.push('ApiSteps');
      //if (actions.indexOf("GetmoduleApiRegexs") > -1)
      //  menuItems.push('ModuleApiRegexes');

    }

    return menuItems;
  }

  public onSelect({ dataItem, item }): void {

    switch (item) {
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

  redirectToModuleHeader(apiStep: ApiStepViewModel, headerIOType: number) {
    if (headerIOType == 1)
      this.router.navigate(['/headers/apiStep/' + apiStep.guid + '/' + headerIOType.toString() + '/' + '1']);
    else
      this.router.navigate(['/headers/apiStep/' + apiStep.guid + '/' + headerIOType.toString() + '/' + '2']);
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
    // if (this.userAccessList.actions.length > 0) {
    //   this.ManageAccesses();
    // }
    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        this.ManageAccesses();
      }
    }
    else {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasViewMediatorsAccess = true;
      this.HasViewMediatorStandardAccess = true;
      // this.HasViewParamsAccess = true;
      // this.HasViewMappingParamsAccess = true;
      // this.HasViewMappingDataAccess = true;
      // this.HasViewDecisionAccess = true;
      this.ManageAccesses();
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddModuleApiRegex") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModuleApiRegex") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModuleApiRegex") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("AutoService") > -1) {
      this.HasViewParamsAccess = true;
      this.HasViewMappingParamsAccess = true;
      this.HasViewMappingDataAccess = true;
      this.HasViewDecisionAccess = true;
    }

    this.HasViewMediatorsAccess = true;
    this.HasViewMediatorStandardAccess = true;


    // if (actions.indexOf("GetMediators") > -1)
    //   this.HasViewMediatorsAccess = true;
    // if (actions.indexOf("UpdateModuleApiStep") > -1)
    //   this.HasViewMediatorStandardAccess = true;
    // if (actions.indexOf("GetModuleApiProps") > -1)
    //   this.HasViewParamsAccess = true;
    // if (actions.indexOf("GetModuleApiPropMappings") > -1)
    //   this.HasViewMappingParamsAccess = true;
    // if (actions.indexOf("GetModuleApiDataMapping") > -1)
    //   this.HasViewMappingDataAccess = true;
    // if (actions.indexOf("GetModuleApiDecisionMappings") > -1)
    //   this.HasViewDecisionAccess = true;
  }

  public apiStep(id: string): any {
    return this.apiStepList.find(x => x.guid === id);
  }

  //apiStepViewModelModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: any[];
  public mediatorsData: any[];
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
  public stepState: State = {
    skip: 0,
    take: this.stepKendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.stepState);
  }

  private loadMediatorsDataItems(): void {
    this.resetProblemDetails();
    this.mediatorDataStateChange(this.state);
  }

  public editHandler({ sender, rowIndex, dataItem }) {
    console.log(dataItem);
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
    this.problemDetailEditApiStep = null;
    //dataItem.stepEndpointAddressId = this.endpointAddressSelected.guid;
    let isFormValid = (dataItem.apiStepInput != "") && (dataItem.replacePattern != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateApiStep(this.apiIdFromUrl, client)
        .subscribe(
          (response) => {
            this.getApiStepList(this.apiIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditApiStep = handleException(error, super.getToastr());
            if (this.problemDetailEditApiStep == null)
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
      this.sharedService.putData('آیا از حذف  ' + dataItem.stepName + ' اطمینان دارید؟ ');
      this.apiStepIdForDelete = dataItem.guid;
    }
  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public pageChange(event: PageChangeEvent): void {
    this.stepState.skip = event.skip;
    this.loadMediatorsDataItems();
  }

  //public dataStateChange(state: DataStateChangeEvent): void {
  public dataStateChange(state): void {
    this.stepState = state;
    saveState(this);
    sortByStepAscending(this.apiStepList);
    this.gridData = process(cloneObject(this.apiStepList), this.stepState) as any;
  }

  public mediatorDataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.mediatorsData = process(cloneObject(this.mediatorList), this.state) as any;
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
  getEndpointList() {
    super.setIsLoading(true);
    this.endpointManagment.getEndpointList().subscribe(
      (response) => {
        this.endpointList = null;
        if (response) {
          this.endpointList = response;
          this.endpointListFiltered = this.endpointList;
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getApiByApiId(apiId: string) {
    super.setIsLoading(true);

    this.apiNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.apiModel = event.data;
        this.getApiStepList(apiId);
        this.cryptographyAlgorithmList = CryptographyAlgorithmEnum.getCryptographyAlgorithmList();
        this.sendAckBeforeProcessList = SendAckBeforeProcessEnum.getSendAckBeforeProcessList();
        this.zoneTypeList = this.zoneTypeEnum.getZoneTypeList();
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  getStepRunningTypeName(id: number) {
    return EnumValues.getNameFromValue(StepRunningEnum, Number(id));
  }

  getMediatorStepTypeName(id: number) {
    return EnumValues.getNameFromValue(MediatorStepEnum, Number(id));
  }

  getApiStepList(apiId: string) {
    super.setIsLoading(true);
    this.moduleManager.getApiStepList(apiId).subscribe(
      (response) => {
        this.apiStepList = null;
        if (response) {
          this.apiStepList = response;
          this.apiStepList.forEach(item => {
            item.stepZoneTypeText = this.getZoneTypeName((item.stepZone));
            item.cryptographyAlgorithmText = this.getCryptographyAlgorithmName((item.cryptographyAlgorithm));
            item.sendAckBeforeProcessText = this.getSendAckBeforeProcessName_((item.sendAckBeforeProcessUI));
          });
          this.loadItems();
          this.tempApiStepList = cloneObject(this.apiStepList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getMediatorList() {
    super.setIsLoading(true);
    this.mediatorManagment.getMediatorWithMediatorTypeList(MediatorTypeEnum.Service).subscribe(
      (response) => {
        //this.apiStepList = null;
        this.mediatorList = null;
        if (response) {
          this.mediatorList = response;//.filter(item => item.mediatorType == 0);
          this.loadMediatorsDataItems();
          this.tempMediatorList = cloneObject(this.mediatorList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveapiStep(form: NgForm) {
    super.setIsLoading(true);
    if (this.mediatorId.length != 0)
      this.addApiStepModel.mediatorId = this.mediatorId;
    else {
      super.getToastr().error("انتخاب مدیاتور الزامی‌ست", "");
      super.setIsLoading(false);
      return;
    }

    this.moduleManager.insertApiStep(this.addApiStepModel, this.apiIdFromUrl)
      .subscribe(
        (response) => {
          this.getApiStepList(this.apiIdFromUrl);
          form.reset();
          this.addApiStepModel = new ApiStepViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailapiStep = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateApiStep(apiStep: ApiStepViewModel) {
    this.problemDetailEditApiStep = null;
    super.setIsLoading(true);
    this.moduleManager.updateApiStep(this.apiIdFromUrl, apiStep)
      .subscribe(
        (response) => {
          this.getApiStepList(this.apiIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditApiStep = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteApiStep(moduleId: string) {
    super.setIsLoading(true);
    this.moduleManager.deleteApiStep(this.apiIdFromUrl, moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getApiStepList(this.apiIdFromUrl);
        this.eventsSubjectSelectedId.next();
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
    this.apiStepIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteApiStep(this.apiStepIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onApiStepSubmit(form: NgForm) {
    this.resetProblemDetails();
    this.saveapiStep(form);

  }

  showSubMenu(apiStep: ApiStepViewModel) {
    this.selectedApiStepId = apiStep.id;
    this.apiStepId = "Menu_" + apiStep.id;
  }



  resetProblemDetails() {
    this.problemDetailapiStep = null;
    this.problemDetailEditApiStep = null;
  }

  onApiStepEditSubmit(form: NgForm) {
    this.selectedApiStepId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateApiStep(this.apiStepModelForEdit);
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

  handleFilter(value) {
    this.endpointListFiltered = this.endpointList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }

  public getCryptographyAlgorithmName(id: number): string {
    return CryptographyAlgorithmEnum.getCryptographyAlgorithmNameById(id);
  }

  public getSendAckBeforeProcessName_(id: number): string {
    return SendAckBeforeProcessEnum.getSendAckBeforeProcessNameById(id);
  }
}

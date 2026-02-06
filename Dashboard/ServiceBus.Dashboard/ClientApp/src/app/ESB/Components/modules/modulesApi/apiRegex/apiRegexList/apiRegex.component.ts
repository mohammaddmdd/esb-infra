import { Component, OnInit } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { ModuleManagment } from "../../../module.management";
import { BaseComponent } from "../../../../../../shared/base.component";
import { EnumModel } from "../../../../../../shared/models/enum.model";
import { LanguageManagerService } from "../../../../../../shared/services/languageManager.service";
import { ApiRegexViewModel } from "../../../../../../shared/models/module/api/apiRegex/apiRegexView.model";
import { RegexRollViewModel } from "../../../../../../shared/models/regexRoll/regexRollView.model";
import { RegexRollManagment } from "../../../../regexRolls/regexRoll.management";
import { ConstItem } from "../../../../../../shared/common/constItems";
import { NotifierModel } from "../../../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../../../shared/sharedData.service";
import { forEach } from "@angular/router/src/utils/collection";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../../../shared/common/kendoConsts";
import { ModuleApiLogPortType } from "../../../../../../shared/models/enum/moduleApiLogPortType.enum";
import { ApiWithState } from "../../../../../../shared/models/module/api/apiwithstate";
import 'rxjs/add/operator/filter';
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { ApiRegexService } from "../apiRegex.service";
import { ApiService } from "../../api.service";
import { ActionModel } from "../../../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-apiRegex',
  templateUrl: './apiRegex.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ApiRegexComponent extends BaseComponent implements OnInit {

  public componentName: string = "ApiRegex";
  public ApiRegexList: ApiRegexViewModel[];
  public RegexRollList: RegexRollViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public ApiRegexIdForDelete: string;
  public problemDetailApiRegex: ProblemDetail;
  public addApiRegexModel: ApiRegexViewModel = new ApiRegexViewModel();
  public ApiRegexModelForEdit: ApiRegexViewModel;
  public apiIdFromUrl: number = 0;
  public ApiRegexRouteSubscription: Subscription;
  public problemDetailEditApiRegex: ProblemDetail;
  public selectedApiRegexId: number;
  public ApiRegexId: string = "";
  public RegexRollId: string = "";
  public moduleApiLogPortTypeList: EnumModel[];
  public tempApiRegexList: ApiRegexViewModel[];
  public tempRegexRollList: RegexRollViewModel[];
  public selectedRoll: string[] = [];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  public regexRollKendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public apiModel: ApiWithState = new ApiWithState();
  public confirmationMessage: string;
  apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public urlRegex = ConstItem.UrlRegex;;
  public checkboxOnly = false;
  public selectableSettings: SelectableSettings;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private moduleManager: ModuleManagment,
    private regexRollManagment: RegexRollManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService) {
    super(toasterPara, translateServiceParameter);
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

    this.ApiRegexRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.ApiRegexList = null;
        this.RegexRollList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid']
        this.getRegexRollList()
        this.getApiByApiId(this.apiIdFromUrl);
        setState(this);
      });

  }


  public onSelectedKeysChange(e) {
    this.RegexRollId = this.selectedRoll[0];
  }


  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: this.checkboxOnly,
      mode: 'single'
    };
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
    if (actions.indexOf("AddModuleApiRegex") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModuleApiRegex") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModuleApiRegex") > -1)
      this.HasDeleteAccess = true;
  }

  public ApiRegex(id: string): any {
    return this.ApiRegexList.find(x => x.guid === id);
  }

  //ApiRegexViewModelModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
    });


  public gridData: any[];
  public RegexRollsData: any[];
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
  public regexRollState: State = {
    skip: 0,
    take: this.regexRollKendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }

  private loadRegexRollItems(): void {
    this.resetProblemDetails();
    this.regexRollDataStateChange(this.regexRollState);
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
    this.problemDetailEditApiRegex = null;
    let isFormValid = (dataItem.regexInput != "") && (dataItem.replacePattern != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateApiRegex(this.apiIdFromUrl, client)
        .subscribe(
          (response) => {
            this.getApiRegexList(this.apiIdFromUrl);
            super.getToastr().success("عملیات ویرایش عبارت با قاعده با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditApiRegex = handleException(error, super.getToastr());
            if (this.problemDetailEditApiRegex == null)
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
      this.sharedService.putData('آیا از حذف  ' + dataItem.regexRollName + ' اطمینان دارید؟ ');
      this.ApiRegexIdForDelete = dataItem.guid;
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

  public regexRollPageChange(event: PageChangeEvent): void {
    this.regexRollState.skip = event.skip;
    this.loadRegexRollItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.ApiRegexList), this.state) as any;
  }

  public regexRollDataStateChange(state): void {
    this.regexRollState = state;
    saveState(this);
    this.RegexRollsData = process(cloneObject(this.RegexRollList), this.regexRollState) as any;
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
  getApiByApiId(apiId: number) {
    super.setIsLoading(true);

    this.apiNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.apiModel = event.data;
        this.getApiRegexList(apiId);
        this.moduleApiLogPortTypeList = ModuleApiLogPortType.getModuleApiLogPortList();
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  getApiRegexList(apiId: number) {
    super.setIsLoading(true);
    this.moduleManager.getApiRegexList(apiId).subscribe(
      (response) => {
        this.ApiRegexList = null;
        if (response) {
          this.ApiRegexList = response;
          this.ApiRegexList.forEach(item => {
            item.moduleApiLogPortTypeText = this.getModuleApiLogPortName((item.moduleApiLogPort));
          });
          this.loadItems();
          this.tempApiRegexList = cloneObject(this.ApiRegexList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getRegexRollList() {
    super.setIsLoading(true);
    this.regexRollManagment.getRegexRollList().subscribe(
      (response) => {
        this.ApiRegexList = null;
        if (response) {
          this.RegexRollList = response;
          this.loadRegexRollItems();
          this.tempRegexRollList = cloneObject(this.RegexRollList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveApiRegex(form: NgForm) {
    super.setIsLoading(true);
    this.addApiRegexModel.regexRollId = this.RegexRollId;
    this.addApiRegexModel.apiId = this.apiIdFromUrl;
    this.moduleManager.insertApiRegex(this.addApiRegexModel, this.apiIdFromUrl)
      .subscribe(
        (response) => {
          this.getApiRegexList(this.apiIdFromUrl);
          form.reset();
          this.addApiRegexModel = new ApiRegexViewModel();
          super.getToastr().success("عملیات ثبت ApiRegex با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailApiRegex = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateApiRegex(ApiRegex: ApiRegexViewModel) {
    this.problemDetailEditApiRegex = null;
    super.setIsLoading(true);
    this.moduleManager.updateApiRegex(this.apiIdFromUrl, ApiRegex)
      .subscribe(
        (response) => {
          this.getApiRegexList(this.apiIdFromUrl);
          super.getToastr().success("عملیات ویرایش ApiRegex با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditApiRegex = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteApiRegex(apiRegexId: string) {
    super.setIsLoading(true);
    this.moduleManager.deleteApiRegex(this.apiIdFromUrl, apiRegexId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getApiRegexList(this.apiIdFromUrl);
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
    this.ApiRegexIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteApiRegex(this.ApiRegexIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onApiRegexSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveApiRegex(form);
    }
  }

  showSubMenu(ApiRegex: ApiRegexViewModel) {
    this.selectedApiRegexId = ApiRegex.id;
    this.ApiRegexId = "Menu_" + ApiRegex.id;
  }



  resetProblemDetails() {
    this.problemDetailApiRegex = null;
    this.problemDetailEditApiRegex = null;
  }

  onApiRegexEditSubmit(form: NgForm) {
    this.selectedApiRegexId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateApiRegex(this.ApiRegexModelForEdit);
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
    let elem: HTMLElement = document.getElementById(this.ApiRegexId);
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
  public getModuleApiLogPortName(id: number): string {
    return ModuleApiLogPortType.getModuleApiLogPortNameById(id);
  }

}

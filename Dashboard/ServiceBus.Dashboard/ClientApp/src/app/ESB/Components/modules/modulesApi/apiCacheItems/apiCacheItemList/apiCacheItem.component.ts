import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State, GroupResult, groupBy } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subject, Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../../../shared/base.component";
import { ConstItem } from "../../../../../../shared/common/constItems";
import { KendoConsts } from "../../../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../../../shared/common/utility";
import { ApiCacheItemModel } from "../../../../../../shared/models/module/api/apiCacheItem/apiCacheItemModel";
import { ApiCacheItemViewModel } from "../../../../../../shared/models/module/api/apiCacheItem/apiCacheItemView";
import { NotifierModel } from "../../../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../../../shared/sharedData.service";
import { ModuleManagment } from "../../../module.management";
import { ApiCacheItemService } from "../apiCacheItem.service";
import { ApiCacheItemInputAssembly } from "../../../../../../shared/models/module/api/apiCacheItem/apiCacheItemInputAssembly";


@Component({
  selector: 'app-apiCacheItem',
  templateUrl: './apiCacheItem.component.html',
  host: { '(window:keydown)': 'hotkeys($event)'}
})

export class ApiCacheItemComponent extends BaseComponent implements OnInit {

  public componentName: string = "apiCacheItem";
  public apiCacheItemList: ApiCacheItemViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public apiInputApiIdForDelete: string;
  public problemDetailapiCacheItem: ProblemDetail;
  public apiCacheItemModelForEdit: ApiCacheItemViewModel;
  public apiCacheItemModel: ApiCacheItemModel;
  public apiIdFromUrl: string = "";
  public apiCacheItemRouteSubscription: Subscription;
  public problemDetailEditApiCacheItem: ProblemDetail;
  public selectedApiCacheItemId: string;
  public apiStepId: string = "";
  public mediatorId: string = "";
  public kendoConsts: KendoConsts = new KendoConsts();
  public inputDataSelectValue: ApiCacheItemInputAssembly;
  private grid;
  apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  private userAccessList: UserAccess = new UserAccess()
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasSearchAccess = false;
  public loadData: Promise<boolean>;
  public inputsData: GroupResult[];

  public itemInputList = null;

  public CacheItem: string;
  public ApiCacheItemViewModel: ApiCacheItemViewModel = new ApiCacheItemViewModel();

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private moduleManager: ModuleManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private apiCacheItemService: ApiCacheItemService) {
    super(toasterPara, translateServiceParameter);
  }
  ngOnInit() {

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.apiCacheItemRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiCacheItemList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid'];
        this.getApiCacheItemList(this.apiIdFromUrl)
        this.geInputItemList();
        setState(this);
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
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddModuleApiCacheItem") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModuleApiCacheItem") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModuleApiCacheItem") > -1)
      this.HasDeleteAccess = true;
  }

  public apiStep(id: string): any {
    return this.apiCacheItemList.find(x => x.guid === id);
  }

 

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'inputSelectorString': new FormControl(dataItem.inputSelectorString, Validators.required)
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
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetailEditApiCacheItem = null;
    console.log("Save Test");
    let isFormValid = (dataItem.inputDataSelectValue != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateApiCacheItem(this.apiIdFromUrl, dataItem)
        .subscribe(
          (response) => {
            this.getApiCacheItemList(this.apiIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditApiCacheItem = handleException(error, super.getToastr());
            if (this.problemDetailEditApiCacheItem == null)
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
      this.sharedService.putData('آیا از حذف کد ورودی برای پارامتر  ' + dataItem.inputSelectorString + ' اطمینان دارید؟ ');
      this.apiInputApiIdForDelete = dataItem.guid;
    }
  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.apiCacheItemList), this.state) as any;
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
 
  getApiCacheItemList(apiId: string) {
    super.setIsLoading(true);
    this.moduleManager.getApiCacheItemList(apiId).subscribe(
      (response) => {
        this.apiCacheItemList = null;
        if (response) {
          this.apiCacheItemList = response;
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

  saveapiCacheItem(form: NgForm) {
    super.setIsLoading(true);
    console.log("Save Test", this.ApiCacheItemViewModel.inputSelectorString);
    if (this.ApiCacheItemViewModel.inputSelectorString == undefined) {
      super.getToastr().error("بدنه درخواست نمی تواند خالی باشد.");
      super.setIsLoading(false);
    } else {
      this.moduleManager.insertApiCacheItem(this.ApiCacheItemViewModel, this.apiIdFromUrl)
        .subscribe(
          (response) => {
            form.reset();
            this.ApiCacheItemViewModel = new ApiCacheItemViewModel();
            super.getToastr().success("عملیات ثبت ApiCacheItem با موفقیت انجام شد.", "");
            this.getApiCacheItemList(this.apiIdFromUrl);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailapiCacheItem = handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
    }
  }

  updateApiCacheItem(apiCacheItem: ApiCacheItemViewModel) {
    this.problemDetailEditApiCacheItem = null;
    super.setIsLoading(true);
    this.moduleManager.updateApiCacheItem(this.apiIdFromUrl, apiCacheItem)
      .subscribe(
        (response) => {
          this.getApiCacheItemList(this.apiIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditApiCacheItem = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteApiCacheItem(apiCacheItemId: string) {
    super.setIsLoading(true);
    this.moduleManager.deleteApiCacheItem(this.apiIdFromUrl, apiCacheItemId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getApiCacheItemList(this.apiIdFromUrl);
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
    this.apiInputApiIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteApiCacheItem(this.apiInputApiIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onApiCacheItemSubmit(form: NgForm) { 
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveapiCacheItem(form);
    }
  }

  resetProblemDetails() {
    this.problemDetailapiCacheItem = null;
    this.problemDetailEditApiCacheItem = null;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  ////////////////////////////////////BusinessRuleItem///////////////////////////

  RestFormStep() {
    let temp = this.inputDataSelectValue.path;
    this.ApiCacheItemViewModel = new ApiCacheItemViewModel();
    this.ApiCacheItemViewModel.inputSelectorString = temp;
    console.log(temp);

  }

  onBodyInputValueChange(dataItem) {
    console.log("body");

    this.RestFormStep();
  }

  handleFilterBodyInput(value) {
    console.log("handle");

    let filter = this.apiCacheItemModel.inputs.filter(f => f.fullName.toLowerCase().indexOf(value.toLowerCase()) !== -1)
    this.inputsData = groupBy<any>(filter, [{ field: 'parentName' }])
  }

  geInputItemList() {
    super.setIsLoading(true);
    this.loadData = Promise.resolve(false);
    this.moduleManager.getApiInputTypeForCacheItem(this.apiIdFromUrl)
      .subscribe(
        (response) => {
          this.apiCacheItemModel = null;
          if (response) {
            this.apiCacheItemModel = response;
            if (this.apiCacheItemModel.inputs != null) {
              this.inputsData = groupBy<any>(this.apiCacheItemModel.inputs, [{ field: 'parentName' }]);
              this.itemInputList = this.apiCacheItemModel.inputs;

            }

            this.loadData = Promise.resolve(true);
            super.setIsLoading(false);
          }

        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

}

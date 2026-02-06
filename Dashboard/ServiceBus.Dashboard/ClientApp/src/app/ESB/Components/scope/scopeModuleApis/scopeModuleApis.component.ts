import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, generateRowNumber, handleException, saveState, setState, sortByIdDescending, validateForm } from "../../../../shared/common/utility";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ModuleManagment } from "../../modules/module.management";
import { ApiService } from "../../modules/modulesApi/api.service";
import { ScopeManagement } from "../scope.management";
import { ScopeModuleApisViewModel } from "../../../../shared/models/scopeModuleApis/scopeModuleApisView.model";
import { ScopeModel } from "../../../../shared/models/scope/scope.model";
import { Subscription, Observable } from "rxjs";
import { AutoCompleteComponent } from "@progress/kendo-angular-dropdowns";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-scopeModuleApis',
  templateUrl: './scopeModuleApis.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ScopeModuleApisComponent extends BaseComponent implements OnInit {

  public componentName: string = "ScopeModuleApis";
  public scopeModuleApisList: ScopeModuleApisViewModel[];
  public confirmationMessage: string;
  public displayDeleteConfirmationBox: boolean;
  public scopeModuleApisIdForDelete: number;
  public problemDetailScopeModuleApis: ProblemDetail;
  public problemDetailEditScopeModuleApis: ProblemDetail;
  public addscopeModuleApisModel: ScopeModuleApisViewModel = new ScopeModuleApisViewModel();
  public scopeModuleApisModelForEdit: ScopeModuleApisViewModel;
  public scopeIdFromUrl: number = 0;
  public scopeRouteSubscription: Subscription;
  public scopeModel: ScopeModel = new ScopeModel();
  public kendoConsts: KendoConsts = new KendoConsts();

  public resultModuleApikendoConsts: KendoConsts = new KendoConsts();
  public getIsComponentDirty(): boolean {
    return false;
  }
  public resultModuleApiData: any[];
  public selectableSettings: SelectableSettings;
  public checkboxOnly = false;
  public moduleApiList: ApiWithState[];
  public selectedModuleApi: string[] = [];
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasDeleteAccess = false;


  private grid;

  constructor(
    private moduleManager: ModuleManagment,
    private route: ActivatedRoute,
    private apiService: ApiService,
    private scopeManager: ScopeManagement, private router: Router, private toasterPara: ToastrService,
    private sharedDataService: SharedDataService, private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
  }


  ////////////////////////////////////////////////////////////////////////////////

  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedDataService.getUserAccessList().subscribe(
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
      this.HasDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateScope") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateScopeAsync") > -1)
      this.HasDeleteAccess = true;
  }

  public scopeModuleApis(id: number): any {
    return this.scopeModuleApisList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'moduleName': new FormControl(dataItem.moduleName),
      'apiName': new FormControl(dataItem.apiName),
    });


  public gridData: any[];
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


  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف  ' + dataItem.operationId + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.scopeModuleApisIdForDelete = dataItem.id;
    }
  }


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.scopeModuleApisList), this.state) as any;
  }


  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////

  ngOnInit() {

    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.scopeRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.scopeModuleApisList = null;
        this.scopeIdFromUrl = param['id'];
        this.getScopeById(this.scopeIdFromUrl);
        this.getModuleApiList();
      });

  }



  deleteScopeModuleApis(scopeModuleApisId: number) {
    super.setIsLoading(true);
    this.scopeManager.deleteScopeModuleApi(scopeModuleApisId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getScopeModuleApisList(this.scopeIdFromUrl);

      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }


  saveScopeModuleApi(form: NgForm) {
    if (this.selectedModuleApi.length == 0) {
      super.getToastr().error("لیست انتخاب شده خالی میباشد.", "");
      return;
    }

    //First Method Start
    //super.setIsLoading(true);
    //for (var i = 1; i < this.selectedModuleApi.length; i++) {
    //  this.addscopeModuleApisModel.moduleApiId = this.selectedModuleApi[i];
    //  this.scopeManager.insertScopeModuleApi(this.addscopeModuleApisModel)
    //    .subscribe(
    //      (response) => {
    //      },
    //      (error) => {
    //      }
    //    );
    //};

    //this.addscopeModuleApisModel.moduleApiId = this.selectedModuleApi[0];
    //this.scopeManager.insertScopeModuleApi(this.addscopeModuleApisModel)
    //  .subscribe(
    //    (response) => {
    //      form.reset();
    //      this.selectedModuleApi = []; 
    //      this.getScopeModuleApisList(this.scopeIdFromUrl);
    //      super.setIsLoading(false);
    //    },
    //    (error) => {
    //      form.reset();
    //      this.selectedModuleApi = []; 
    //      this.getScopeModuleApisList(this.scopeIdFromUrl);
    //      super.setIsLoading(false);
    //    }
    //  );
    //First Method End


    //Second Method Start
    super.setIsLoading(true);
    let observables: Observable<any>[] = [];
    for (let i = 0; i < this.selectedModuleApi.length; i++) {
      this.addscopeModuleApisModel.moduleApiId = this.selectedModuleApi[i];
      observables.push(this.scopeManager.insertScopeModuleApi(cloneObject(this.addscopeModuleApisModel)));
    }
    
    Observable.forkJoin(observables)
      .subscribe(
        (response) => {
          this.selectedModuleApi = []; 
          this.getScopeModuleApisList(this.scopeIdFromUrl);
          super.setIsLoading(false);
        },
        (error) => {
          this.selectedModuleApi = [];
          this.getScopeModuleApisList(this.scopeIdFromUrl);
          super.setIsLoading(false);
        }
    );
    //Second Method End


    //this.scopeManager.insertScopeModuleApi(this.addscopeModuleApisModel)
    //  .subscribe(
    //    (response) => {
    //      super.getToastr().success("عملیات ثبت دسترسی با موفقیت انجام شد.", "");
    //      form.reset();
    //      this.selectedModuleApi = []; 
    //      this.addscopeModuleApisModel = new ScopeModuleApisViewModel();
    //      this.getScopeModuleApisList(this.scopeIdFromUrl);
    //    },
    //    (error) => {
    //      super.setIsLoading(false);
    //      this.problemDetailScopeModuleApis = handleException(error, super.getToastr());
    //    }
    //  );
  }

  onScopeModuleApisSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveScopeModuleApi(form);
    }
  }

  onNoConfirmClicked() {
    this.scopeModuleApisIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteScopeModuleApis(this.scopeModuleApisIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.subscriptionList);
      //this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailScopeModuleApis = null;
    this.problemDetailEditScopeModuleApis = null;
  }


  /////////
  public resultModuleApiState: State = {
    skip: 0,
    take: this.resultModuleApikendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: this.checkboxOnly,
      mode: 'multiple'
    };
  }

  public resultModuleApipageChange(event: PageChangeEvent): void {
    this.resultModuleApiState.skip = event.skip;
    this.resultModuleApiloadItems();
  }

  public resultModuleApiStateChange(state): void {
    this.resultModuleApiState = state;
    saveState(this);
    this.resultModuleApiData = process(cloneObject(this.moduleApiList), this.resultModuleApiState) as any;
  }

  private resultModuleApiloadItems(): void {
    this.resetProblemDetails();
    this.resultModuleApiStateChange(this.resultModuleApiState);
  }

  public onSelectedKeysChange(e) {
    this.addscopeModuleApisModel.scopeId = this.scopeIdFromUrl.toString();

  }

  getModuleApiList() {
    super.setIsLoading(true);
    this.apiService.getModuleApiList().subscribe(
      (response) => {
        this.moduleApiList = response;
        this.resultModuleApiloadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  getScopeById(scopeId: number) {
    super.setIsLoading(true);
    this.scopeManager.getScope(scopeId).subscribe(
      (response) => {
        this.scopeModel = response;
        this.getScopeModuleApisList(scopeId);
        //this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getScopeModuleApisList(scopeId: number) {
    super.setIsLoading(true);
    this.scopeManager.getScopeModuleApisList(scopeId).subscribe(
      (response) => {
        this.scopeModuleApisList = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  //////////////////////////////////////


}


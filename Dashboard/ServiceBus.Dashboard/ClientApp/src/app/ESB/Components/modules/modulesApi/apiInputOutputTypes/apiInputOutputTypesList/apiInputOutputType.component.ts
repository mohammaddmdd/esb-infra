import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subject, Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../../../shared/base.component";
import { ConstItem } from "../../../../../../shared/common/constItems";
import { KendoConsts } from "../../../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../../../shared/common/utility";
import { ApiInputOutputTypeModel } from "../../../../../../shared/models/module/api/apiInputOutputType/apiInputOutputTypeModel";
import { ApiInputOutputTypeViewModel } from "../../../../../../shared/models/module/api/apiInputOutputType/apiInputOutputTypeView.model";
import { NotifierModel } from "../../../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../../../shared/sharedData.service";
import { ModuleManagment } from "../../../module.management";
import { ApiInputOutputTypeService } from "../apiInputOutputType.service";

@Component({
  selector: 'app-apiInputOutputType',
  templateUrl: './apiInputOutputType.component.html',
  host: { '(window:keydown)': 'hotkeys($event)'}
})

export class ApiInputOutputTypeComponent extends BaseComponent implements OnInit {

  public componentName: string = "ApiInputOutputType";
  public apiInputOutputTypeList: ApiInputOutputTypeViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public apiInputApiIdForDelete: string;
  public problemDetailapiInputType: ProblemDetail;
  public apiInputOutputTypeModelForEdit: ApiInputOutputTypeViewModel;
  public apiIdFromUrl: string = "";
  public apiInputOutputTypeRouteSubscription: Subscription;
  public problemDetailEditApiInputType: ProblemDetail;
  public selectedApiInputTypeId: string;
  public apiStepId: string = "";
  public mediatorId: string = "";
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  private userAccessList: UserAccess = new UserAccess()
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasSearchAccess = false;

  public inputType: string;
  public apiInputOutputTypeViewModel: ApiInputOutputTypeViewModel = new ApiInputOutputTypeViewModel();
  public bankList = null;
  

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
    private apiInputOutputTypeService: ApiInputOutputTypeService) {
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

    this.apiInputOutputTypeRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiInputOutputTypeList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid'];
        this.getApiInputTypeList(this.apiIdFromUrl)
        this.getBankList();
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
    if (actions.indexOf("AddModuleApiInputOutputType") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModuleApiInputOutputType") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModuleApiInputOutputType") > -1)
      this.HasDeleteAccess = true;
  }

  public apiStep(id: string): any {
    return this.apiInputOutputTypeList.find(x => x.guid === id);
  }

  getBankList() {
    super.setIsLoading(true);
    this.apiInputOutputTypeService.getBankList().subscribe(
      (response) => {
        this.bankList = null;
        this.bankList = response;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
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
      sender.editRow(rowIndex, null);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetailEditApiInputType = null;
    let isFormValid = (dataItem.bankId != "") && (dataItem.cs != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateApiInputOutputType(this.apiIdFromUrl, dataItem)
        .subscribe(
          (response) => {
            this.getApiInputTypeList(this.apiIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditApiInputType = handleException(error, super.getToastr());
            if (this.problemDetailEditApiInputType == null)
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
      this.sharedService.putData('آیا از حذف کد ورودی برای بانک  ' + dataItem.bankName + ' اطمینان دارید؟ ');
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
    this.gridData = process(cloneObject(this.apiInputOutputTypeList), this.state) as any;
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
 
  getApiInputTypeList(apiId: string) {
    super.setIsLoading(true);
    this.moduleManager.getApiInputOutputTypeList(apiId).subscribe(
      (response) => {
        this.apiInputOutputTypeList = null;
        if (response) {
          this.apiInputOutputTypeList = response;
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

   saveapiInputType(form: NgForm) {
    super.setIsLoading(true);
     this.moduleManager.insertApiInputOutputType(this.apiInputOutputTypeViewModel, this.apiIdFromUrl)
       .subscribe(
         (response) => {
           form.reset();
           this.apiInputOutputTypeViewModel = new ApiInputOutputTypeViewModel();
           super.getToastr().success("عملیات ثبت ApiInputType با موفقیت انجام شد.", "");
           this.getApiInputTypeList(this.apiIdFromUrl);
           super.setIsLoading(false);
         },
         (error) => {
           this.problemDetailapiInputType = handleException(error, super.getToastr());
           super.setIsLoading(false);
         }
       );
  }

  updateApiInputType(apiInputType: ApiInputOutputTypeViewModel) {
    this.problemDetailEditApiInputType = null;
    super.setIsLoading(true);
    this.moduleManager.updateApiInputOutputType(this.apiIdFromUrl, apiInputType)
      .subscribe(
        (response) => {
          this.getApiInputTypeList(this.apiIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditApiInputType = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteApiInputType(apiInputTypeId: string) {
    super.setIsLoading(true);
    this.moduleManager.deleteApiInputOutputType(this.apiIdFromUrl, apiInputTypeId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getApiInputTypeList(this.apiIdFromUrl);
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
    this.deleteApiInputType(this.apiInputApiIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onApiInputTypeSubmit(form: NgForm) { 
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveapiInputType(form);
    }
  }

  resetProblemDetails() {
    this.problemDetailapiInputType = null;
    this.problemDetailEditApiInputType = null;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  outPutCs(apiInputTypeModel: ApiInputOutputTypeModel, value) {
    apiInputTypeModel.cs = value;
  }

  outUpdatePutFileCs(apiInputTypeModel: ApiInputOutputTypeModel, value) {
    apiInputTypeModel.cs = value;
  }

}

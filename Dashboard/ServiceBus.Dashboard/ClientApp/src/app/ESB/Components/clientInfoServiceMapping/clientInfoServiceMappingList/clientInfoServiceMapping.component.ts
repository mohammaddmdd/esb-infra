import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Router } from "@angular/router";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, generateRowNumber, handleException, saveState, setState, sortByIdDescending, validateForm } from "../../../../shared/common/utility";
import { ClientInfoServiceMappingViewModel } from "../../../../shared/models/clientInfoServiceMapping/clientInfoServiceMappingView.model";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ModuleManagment } from "../../modules/module.management";
import { ApiService } from "../../modules/modulesApi/api.service";
import { ClientInfoServiceMappingManagement } from "../clientInfoServiceMapping.management";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-clientInfoServiceMapping',
  templateUrl: './clientInfoServiceMapping.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ClientInfoServiceMappingComponent extends BaseComponent implements OnInit {

  public componentName: string = "ClientInfoServiceMapping";
  public clientInfoServiceMappingList: ClientInfoServiceMappingViewModel[];
  public confirmationMessage: string;
  public displayDeleteConfirmationBox: boolean;
  public clientInfoServiceMappingIdForDelete: number;
  public problemDetailClientInfoServiceMapping: ProblemDetail;
  public problemDetailEditClientInfoServiceMapping: ProblemDetail;
  public addclientInfoServiceMappingModel: ClientInfoServiceMappingViewModel = new ClientInfoServiceMappingViewModel();
  public clientInfoServiceMappingModelForEdit: ClientInfoServiceMappingViewModel;
  public kendoConsts: KendoConsts = new KendoConsts();

  public resultModuleApikendoConsts: KendoConsts = new KendoConsts();
  public getIsComponentDirty(): boolean {
    return false;
  }
  public resultModuleApiData: any[];
  public selectableSettings: SelectableSettings;
  public checkboxOnly = false;
  public moduleApiList: ApiWithState[];
  public selectedModuleApiId: string = "";
  public selectedModuleApi: string[] = [];
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;


  private grid;

  constructor(private moduleManager: ModuleManagment, private apiService: ApiService,
    private clientInfoServiceMappingManager: ClientInfoServiceMappingManagement, private router: Router, private toasterPara: ToastrService,
    private sharedDataService: SharedDataService, private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
  }

  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateClientInfoServiceMapping") > -1 && actions.indexOf("GetAllModuleApis") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateClientInfoServiceMapping") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteClientInfoServiceMapping") > -1)
      this.HasDeleteAccess = true;
  }

  public clientInfoServiceMapping(id: number): any {
    return this.clientInfoServiceMappingList.find(x => x.id === id);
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

  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = new FormGroup({
        'id': new FormControl(dataItem.id),
        'moduleName': new FormControl(dataItem.moduleName),
        'apiName': new FormControl(dataItem.apiName),
      });
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var subs = formGroup.value;

    let isValidClientInfoServiceId = this.getIsValidClientInfoServiceIdError(dataItem)
    if (isValidClientInfoServiceId != "") {
      super.getToastr().error(isValidClientInfoServiceId, "");
      return;
    }

    this.problemDetailEditClientInfoServiceMapping = null;
    super.setIsLoading(true);
    this.clientInfoServiceMappingManager.updateClientInfoServiceMapping(dataItem)
      .subscribe(
        (response) => {
          this.getClientInfoServiceMappingList();
          super.getToastr().success("عملیات ویرایش نگاشت با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditClientInfoServiceMapping = handleException(error, super.getToastr());
          if (this.problemDetailEditClientInfoServiceMapping == null)
            this.closeCurrentRow(sender);

          super.setIsLoading(false);
        }
      );
    this.closeCurrentRow(sender);
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف نگاشت دسترسی ' + dataItem.clientInfoServiceId + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.clientInfoServiceMappingIdForDelete = dataItem.id;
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

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.clientInfoServiceMappingList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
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
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }
  ngOnInit() {
    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.clientInfoServiceMappingList = null;
    this.displayDeleteConfirmationBox = false;
    this.getModuleApiList();
    this.getClientInfoServiceMappingList();
    setState(this);

  }



  deleteclientInfoServiceMapping(clientInfoServiceMappingId: number) {
    super.setIsLoading(true);
    this.clientInfoServiceMappingManager.deleteClientInfoServiceMapping(clientInfoServiceMappingId).subscribe(
      (response) => {

        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getClientInfoServiceMappingList();
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getClientInfoServiceMappingList() {
    super.setIsLoading(true);
    this.clientInfoServiceMappingManager.getClientInfoServiceMappingList().subscribe(
      (response) => {
        this.clientInfoServiceMappingList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.clientInfoServiceMappingList = response;
          this.loadItems();
          generateRowNumber(this.clientInfoServiceMappingList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateClientInfoServiceMapping(clientInfoServiceMappingViewModel: ClientInfoServiceMappingViewModel) {
    this.problemDetailEditClientInfoServiceMapping = null;
    super.setIsLoading(true);
    this.clientInfoServiceMappingManager.updateClientInfoServiceMapping(clientInfoServiceMappingViewModel)
      .subscribe(
        (response) => {
          this.getClientInfoServiceMappingList();
          super.getToastr().success("عملیات ویرایش دسترسی با موفقیت انجام شد.", "");
        },
        (error) => {
          this.problemDetailEditClientInfoServiceMapping = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  saveClientInfoServiceMapping(form: NgForm) {

    let isValidClientInfoServiceId = this.getIsValidClientInfoServiceIdError(this.addclientInfoServiceMappingModel)
    if (isValidClientInfoServiceId != "") {
      super.getToastr().error(isValidClientInfoServiceId, "");
      return;
    }

    super.setIsLoading(true);
    this.clientInfoServiceMappingManager.insertClientInfoServiceMapping(this.addclientInfoServiceMappingModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت دسترسی با موفقیت انجام شد.", "");
          form.reset();
          this.addclientInfoServiceMappingModel = new ClientInfoServiceMappingViewModel();
          this.getClientInfoServiceMappingList();
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailClientInfoServiceMapping = handleException(error, super.getToastr());
        }
      );
  }

  getIsValidClientInfoServiceIdError(clientInfoServiceMappingViewModel: ClientInfoServiceMappingViewModel) {
    if (clientInfoServiceMappingViewModel.clientInfoServiceId.length != 7 ||
      clientInfoServiceMappingViewModel.clientInfoServiceId.slice(0, 3) != "101" ||
      clientInfoServiceMappingViewModel.clientInfoServiceId > "1013999")
      return "کد نامعتبر است";
    return "";
  }

  onClientInfoServiceMappingSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveClientInfoServiceMapping(form);
    }
  }

  onNoConfirmClicked() {
    this.clientInfoServiceMappingIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteclientInfoServiceMapping(this.clientInfoServiceMappingIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.subscriptionList);
      this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailClientInfoServiceMapping = null;
    this.problemDetailEditClientInfoServiceMapping = null;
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
      mode: 'single'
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
    this.selectedModuleApiId = this.selectedModuleApi[0];
    this.addclientInfoServiceMappingModel.esbApiId = this.selectedModuleApiId;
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


  //////////////////////////////////////


}


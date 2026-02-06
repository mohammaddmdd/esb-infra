import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { Subject, Observable } from "rxjs";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State, GroupResult, groupBy } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { BusinessRuleTemplateViewModel } from "../../../../shared/models/businessRuleTemplate/businessRuleTemplateView.model";
import { HttpContentType } from "../../../../shared/models/enum/httpContentType";
import { EnumModel } from "../../../../shared/models/enum.model";
import { BusinessRuleTypeEnum } from "../../../../shared/models/enum/businessRuleType.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { BusinessRuleManagement } from "../businessRule.management";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { BusinessRuleBaseModel } from "../../../../shared/models/businessRule/br/businessRuleBaseModel";
import { BusinessRuleBaseViewModel } from "../../../../shared/models/businessRule/br/businessRuleBaseView.model";
import { SubscriptionManagement } from "../../subscription/subscription.management";
import { BusinessRuleMapModel } from "../../../../shared/models/businessRule/brMap/businessRuleMapModel";
import { ModuleManagment } from "../../modules/module.management";
import { BusinessRuleInputOutputAssembly } from "../../../../shared/models/businessRule/br/businessRuleInputOutputAssembly";
import { BusinessRuleOutputModel } from "../../../../shared/models/businessRule/br/businessRuleOutputModel";
import { saveAs as importedSaveAs } from "file-saver";
import { BusinessRuleMapExportModel } from "../../../../shared/models/businessRule/brMap/businessRuleMapExportModel";
import { Messages } from "../../../../shared/common/constItems";

@Component({
  selector: 'app-businessRuleList',
  templateUrl: './businessRuleList.component.html',
  styleUrls: ['./modal.component.css']
})

export class BusinessRuleListComponent extends BaseComponent implements OnInit {
  public componentName: string = "BusinessRuleList";

  constructor(
    private moduleManager: ModuleManagment,
    private sharedData: SharedDataService,
    private businessRuleManager: BusinessRuleManagement,
    private subscriptionManager: SubscriptionManagement,
    private router: Router,
    private toasterPara: ToastrService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
    this.setSelectableSettings();
  }

  //#region Props

  public userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasBrDetailAccess = false;
  public HasDownloadAccess = false;
  public HasUploadAccess = false;
  public apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public fromUrlModuleId: string = "";
  public fromUrlModuleApiId: string = "";
  public fromUrlSubscriptionApiId: string = "";
  public businessRuleId: string = "";
  public apiModel: ApiWithState = new ApiWithState();
  public moduleModel: ModuleViewModel = new ModuleViewModel();
  public businessRuleTemplateList: BusinessRuleTemplateViewModel[];
  public businessRuleTemplateListOriginal: BusinessRuleTemplateViewModel[];
  public businessRuleTemplateSelected: BusinessRuleTemplateViewModel;
  public businessRuleOutputTemplateSelected: BusinessRuleTemplateViewModel;
  public problemDetailBusinessRule: ProblemDetail;
  public problemDetailEditBusinessRule: ProblemDetail;
  public businessRuleInsertModel: BusinessRuleMapModel = new BusinessRuleMapModel();
  public businessRuleOutputInsertUpdateModel: BusinessRuleMapModel = new BusinessRuleMapModel();
  public businessRuleViewModels: BusinessRuleBaseViewModel[];
  public businessRuleEditModel: BusinessRuleBaseViewModel;
  public httpContentTypeList: EnumModel[];
  public showEditDialog: boolean = false;
  public kendoConsts: KendoConsts = new KendoConsts();
  public displayDeleteConfirmationBox: boolean;
  public businessRuleIdForDelete: string;
  public gridData: any[];
  public categories: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;
  private moduleApiId: string;
  public loadData: Promise<boolean>;
  private grid;
  public EnterType: string;
  public apiOutputAssemblyInfos: BusinessRuleInputOutputAssembly[];
  public apiOutputAssemblyInfoData: BusinessRuleInputOutputAssembly[];
  public apiOutputAssemblyInfoSelectValue: BusinessRuleInputOutputAssembly;
  public outputsData: GroupResult[];
  public bRuleOutput: BusinessRuleOutputModel = new BusinessRuleOutputModel();
  public showEditOutputDialog: boolean = false;
  public loadOutputData: Promise<boolean>;
  public bRuleIdOutput: string;
  public specialErrorIsShow: boolean;
  public ruleMapFileForImportServiceModel: CompareServiceModel = new CompareServiceModel();
  public selectableSettings: SelectableSettings;
  public selectedBrtsForExport: string[] = [];
  //#endregion

  //#region Init
  ngOnInit() {
    this.loadData = Promise.resolve(false);
    this.loadOutputData = Promise.resolve(false);
    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.route.params.subscribe((param: Params) => {
      this.fromUrlModuleId = param['moduleId'] == undefined ? "0" : param['moduleId'];
      this.fromUrlModuleApiId = param['apiId'] == undefined ? "0" : param['apiId'];
      this.fromUrlSubscriptionApiId = param['subApiId'] == undefined ? "0" : param['subApiId'];

    });

    this.httpContentTypeList = HttpContentType.getHttpContentTypeList();
    this.getBusinessRuleList();
    this.getBusinessRuleTemplateList();

    if (this.fromUrlModuleApiId != "0") {
      this.EnterType = "ماژول"
      this.moduleApiId = this.fromUrlModuleApiId;
      this.getApiByApiId(this.moduleApiId);
      this.getApiOutputAssembly(+this.moduleApiId);
    }
    else {
      this.EnterType = "دسترسی"
      this.getsubApiModuleApiId(+this.fromUrlSubscriptionApiId);
    }
    setState(this);
  }

  getApiOutputAssembly(apiId: number) {
    this.moduleManager.getApiOutputTypeList(apiId).subscribe(
      (response) => {
        this.apiOutputAssemblyInfos = response;
        if (response != null) {
          this.outputsData = groupBy<any>(this.apiOutputAssemblyInfos, [{ field: 'parentName' }]);
          this.apiOutputAssemblyInfoData = response;
        }
        this.loadData = Promise.resolve(true);
      },
      (error) => {
        handleException(error, super.getToastr());
      }
    );

  }

  handleFilterOutputTypes(value) {
    this.apiOutputAssemblyInfoData = this.apiOutputAssemblyInfos.filter((s) => s.fullName.toLowerCase().indexOf(value.toLowerCase()) !== -1);
    this.outputsData = groupBy<any>(this.apiOutputAssemblyInfoData, [{ field: 'parentName' }]);
  }

  onApiOutputValueChange(dataItem) {

    if (this.bRuleOutput.items == undefined)
      this.bRuleOutput.items = "";

    if (dataItem != undefined && this.bRuleOutput.items.toLowerCase().indexOf(dataItem.path) < 0)
      this.bRuleOutput.items += dataItem.path + ",";

  }

  onBusinessTemplateValueChange(dataItem) {
    this.businessRuleInsertModel.specialError = null;
    if (dataItem != undefined && this.businessRuleTemplateSelected.ruleType == 1)
      this.specialErrorIsShow = true;
    else
      this.specialErrorIsShow = false;
  }


  getsubApiModuleApiId(subApiId: number){
    this.subscriptionManager.getSubscriptionApiModuleApiId(subApiId).subscribe(
      (response) => {
        this.moduleApiId = response.toString();
        this.getApiByApiId(this.moduleApiId);
        this.getApiOutputAssembly(+ this.moduleApiId);
      },
      (error) => {
        handleException(error, super.getToastr());
      }
    );
  }

  getBusinessRuleTemplateList() {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleTemplateListIsActive(true).subscribe(
      (response) => {
        this.businessRuleTemplateList = null;
        if (response) {
          this.businessRuleTemplateList = response;
          this.businessRuleTemplateListOriginal = response;
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  getBusinessRuleList() {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleMapsWithRule((+this.fromUrlModuleApiId), (+this.fromUrlSubscriptionApiId)).subscribe(
      (response) => {
        this.businessRuleViewModels = null;
        if (response) {
          this.businessRuleViewModels = response;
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

  public getIsComponentDirty(): boolean {
    return false;
  }

  redirectToBrItem(model: BusinessRuleBaseViewModel) {
    if (model.brtRuleTypeText.toLocaleLowerCase() != "output")
      this.router.navigate(['/businessRules/' + model.id]);
    else {
      if (!this.apiOutputAssemblyInfos) {
        super.getToastr().error(Messages.notFoundType, "");
        return;
      }

      this.loadOutputData = Promise.resolve(false);
      this.bRuleOutput = new BusinessRuleOutputModel();
      if (this.apiOutputAssemblyInfos != null || this.apiOutputAssemblyInfos != undefined) {
      this.outputsData = groupBy<any>(this.apiOutputAssemblyInfos, [{ field: 'parentName' }]);
        this.apiOutputAssemblyInfoSelectValue = null;
        this.bRuleIdOutput = model.id.toString();
        this.getOutputByBrId(this.bRuleIdOutput);
      }
      this.showEditOutputDialog = true;
    }
  }

  getApiByApiId(apiId: string) {
    super.setIsLoading(true);

    this.apiNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.apiModel = event.data;
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  getOutputByBrId(brId: string) {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleOutputByBrId(brId).subscribe(
      (response) => {
        this.bRuleOutput = new BusinessRuleOutputModel();
        if (response != null && response.brId != undefined) {
          this.bRuleOutput = response;
        }
        this.loadOutputData = Promise.resolve(true);
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  insertOrUpdateOutputBy() {
    super.setIsLoading(true);
    this.bRuleOutput.brId = this.bRuleIdOutput;
    this.bRuleOutput.moduleApiId = +this.fromUrlModuleApiId;
    this.bRuleOutput.subscriptionApiId = +this.fromUrlSubscriptionApiId;

    this.businessRuleManager.insertOrUpdateBusinessRuleOutput(this.bRuleOutput).subscribe(
      (response) => {
        if (response) {
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
          this.bRuleIdOutput = null;
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  //#endregion

  //#region Check Access

  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedData.getUserAccessList().subscribe(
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
      this.HasUpdateAccess = true;
      this.HasBrDetailAccess = true;
      this.HasDownloadAccess = true;
      this.HasUploadAccess = true;

    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("InsertBusinessRule") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateBusinessRule") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteBusinessRule") > -1)
      this.HasDeleteAccess = true;

   if (actions.indexOf("GetBusinessRuleItems") > -1)
      this.HasBrDetailAccess = true;

    if (actions.indexOf("ExportRuleMap") > -1)
      this.HasDownloadAccess = true;
    if (actions.indexOf("ImportRuleMap") > -1)
      this.HasUploadAccess = true;


  }
  //#endregion

  //#region Grid

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'title': new FormControl(dataItem.title, Validators.required),
      'isActive': new FormControl(dataItem.isEnabled),
    });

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

  resetProblemDetails() {
    this.problemDetailBusinessRule = null;
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.businessRuleViewModels), this.state) as any;
  }

  public closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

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

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetailEditBusinessRule = null;
    let isFormValid = (dataItem.title != "");
    if (isFormValid) {
      super.setIsLoading(true);
      dataItem.apiId = +this.fromUrlModuleApiId;
      dataItem.subApiId = +this.fromUrlSubscriptionApiId;
      this.businessRuleManager.updateBusinessRuleMapWithRule(dataItem)
        .subscribe(
          (response) => {
            this.getBusinessRuleList();
            super.getToastr().success("عملیات ویرایش قانون با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditBusinessRule = handleException(error, super.getToastr());
            if (this.problemDetailEditBusinessRule == null)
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
      this.sharedService.putData('آیا از حذف قانون ' + dataItem.title + ' اطمینان دارید؟ ');
      this.businessRuleIdForDelete = dataItem.brmId;
    }
  }

  deleteBusinessRule(businessRuleId: string) {
    super.setIsLoading(true);
    this.businessRuleManager.deleteBusinessRuleMap(businessRuleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBusinessRuleList();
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
    this.businessRuleIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteBusinessRule(this.businessRuleIdForDelete);
  }

  public getRuleTypeName(id: number): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameById(id);
  }

  onEditGeneralError() {
    if (this.editedRowIndex != undefined) {
      this.businessRuleEditModel = this.businessRuleViewModels[this.editedRowIndex];
      this.showEditDialog = true;
    }
  }

  onConfirmEditClicked() {
    this.businessRuleViewModels[this.editedRowIndex].generalError = this.businessRuleEditModel.generalError;
    this.dataStateChange(this.state);
    this.businessRuleEditModel = undefined;
    this.showEditDialog = false;
  }
  onNoConfirmEditClicked() {
    this.businessRuleEditModel = undefined;
    this.showEditDialog = false;
  }
  onConfirmEditOutputClicked() {
    if (this.bRuleOutput.items != undefined) {
      this.insertOrUpdateOutputBy()
      this.showEditOutputDialog = false;
    }
    else {
      super.getToastr().error("فیلد های خروجی تعیین نشده است", "");
    }
  }
  onNoConfirmEditOutputClicked() {
    this.bRuleOutput = new BusinessRuleOutputModel();
    this.showEditOutputDialog = false;
  }
  //#endregion

  //#region AddBusinesssRule

  onBusinessRuleSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (this.businessRuleTemplateSelected.ruleType == 2 && this.businessRuleViewModels.filter(f => f.brtRuleTypeText.toLowerCase() == "output").length > 0) {
      super.getToastr().error("قانون خروجی قبلا اضافه شده است", "");
      return;
    }
    if (isFormValid && !isEditMode && this.businessRuleTemplateSelected != null) {
      this.saveBusinessRule(form);
    }
    else {
      super.getToastr().error("فیلد های ستاره دار را تکمیل نمایید", "");
    }
  }

  saveBusinessRule(form: NgForm) {
    super.setIsLoading(true);
    this.businessRuleInsertModel.apiId = this.fromUrlModuleApiId == "0" ? null : +this.fromUrlModuleApiId;
    this.businessRuleInsertModel.subApiId = this.fromUrlSubscriptionApiId == "0" ? null : +this.fromUrlSubscriptionApiId;
    this.businessRuleInsertModel.brtId = this.businessRuleTemplateSelected.id.toString();
    this.businessRuleInsertModel.isOriginal = true;

    this.businessRuleManager.insertBusinessRuleMapWithRule(this.businessRuleInsertModel)
      .subscribe(
        (response) => {
          this.getBusinessRuleList();
          form.reset();
          this.businessRuleInsertModel = new BusinessRuleMapModel();
          this.businessRuleTemplateSelected = undefined;
          super.getToastr().success("عملیات ثبت قانون با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailBusinessRule = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  handleFilterRuleTemplate(value) {
    this.businessRuleTemplateList = this.businessRuleTemplateListOriginal.filter((s) => s.title.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  //#endregion

  public getBusinessRuleTypeNameByEnum(enumString: string): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameByEnum(enumString);
  }

  onDownloadRuleMapClick() {
    if (this.selectedBrtsForExport.length == 0) {
      this.toasterPara.error("قانونی انتخاب نشده است.", "");
      return;
    }

    super.setIsLoading(true);
    var model = new BusinessRuleMapExportModel();

    model.businessRuleMapIds = this.selectedBrtsForExport;
    model.moduleApiId = this.fromUrlModuleApiId;
    model.subscriptionApiId = this.fromUrlSubscriptionApiId;

    this.businessRuleManager.exportRuleMapFile(model).subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        console.log("this.moduleModel", this.moduleModel);
        importedSaveAs(response, this.apiModel.name + "_RuleMaps.txt");
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  onCopyRuleMapClick() {
    if (this.selectedBrtsForExport.length == 0) {
      this.toasterPara.error("قانونی انتخاب نشده است.", "");
      return;
    }

    super.setIsLoading(true);
    var model = new BusinessRuleMapExportModel();
    
    model.businessRuleMapIds = this.selectedBrtsForExport;
    model.moduleApiId = this.fromUrlModuleApiId;
    model.subscriptionApiId = this.fromUrlSubscriptionApiId;

    this.businessRuleManager.exportRuleMapString(model).subscribe(
      (response: string) => {
        sessionStorage.setItem("RuleMapString", response);
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  uploadRuleMap(file) {
    if (file[0] != null)
      this.ruleMapFileForImportServiceModel.name = file[0].name;
    this.ruleMapFileForImportServiceModel.fileContent = file;
  }



  importSelectedRuleMapFile(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.importRuleMapFile();
    }
  }

  importSelectedRuleMapString(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.importRuleMapString();
    }
  }


  importRuleMapFile() {
    if (this.ruleMapFileForImportServiceModel.fileContent != null && this.ruleMapFileForImportServiceModel.fileContent != "") {
      super.setIsLoading(true);
      this.businessRuleManager.importRuleMapFromFile(this.ruleMapFileForImportServiceModel.fileContent, this.fromUrlModuleApiId, this.fromUrlSubscriptionApiId)
        .subscribe(
          (response) => {
            this.getBusinessRuleList();
            super.setIsLoading(false);
          },
          (error) => {
            handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
      this.ruleMapFileForImportServiceModel.name = "";
      this.ruleMapFileForImportServiceModel.fileContent = "";
    }
    else {
      super.getToastr().error("فایلی برای بارگزاری انتخاب نشده است.", "");
    }

  }

  importRuleMapString() {
    var ruleMapString = sessionStorage.getItem("RuleMapString");
    if (ruleMapString) {
      super.setIsLoading(true);
      this.businessRuleManager.importRuleMapFromString(ruleMapString, this.fromUrlModuleApiId, this.fromUrlSubscriptionApiId)
        .subscribe(
          (response) => {
            sessionStorage.removeItem("RuleMapString");
            this.getBusinessRuleList();
            super.setIsLoading(false);
          },
          (error) => {
            handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
      this.ruleMapFileForImportServiceModel.name = "";
      this.ruleMapFileForImportServiceModel.fileContent = "";
    }
    else {
      super.getToastr().error("قانونی کپی نشده است.", "");
    }
  }


  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: true,
      mode: 'multiple'
    };
  }


}


export class CompareServiceModel {
  public url: string;
  public fileContent: any;
  public name: string;
  public moduleApiId: string;
  public subscriptionApiId: string;
}




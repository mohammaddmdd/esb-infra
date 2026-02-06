import { Component, OnInit, ViewChild } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem, Messages } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { BusinessRuleTemplateViewModel } from "../../../../shared/models/businessRuleTemplate/businessRuleTemplateView.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { BusinessRuleTypeEnum } from "../../../../shared/models/enum/businessRuleType.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { BusinessRuleService } from "../businessRule.service";
import { BusinessRuleManagement } from "../businessRule.management";
import { saveAs as importedSaveAs } from "file-saver";

@Component({
  selector: 'app-businessRuleTemplate',
  templateUrl: './businessRuleTemplate.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class BusinessRuleTemplateComponent extends BaseComponent implements OnInit {

  public componentName: string = "BusinessRuleTemplate";
  public businessRuleTemplateList: BusinessRuleTemplateViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public displayDuplicateConfirmationBox: boolean;
  public businessRuleTemplateIdForDelete: string;
  public problemDetailBusinessRuleTemplate: ProblemDetail;
  public addBusinessRuleTemplateModel: BusinessRuleTemplateViewModel = new BusinessRuleTemplateViewModel();
  public businessRuleTemplateModelForEdit: BusinessRuleTemplateViewModel;
  public problemDetailEditBusinessRuleTemplate: ProblemDetail;
  public selectedBusinessRuleTemplateId: number;
  public businessRuleTemplateId: string = "";

  public businessRuleTypeList: EnumModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  @ViewChild('brtfile')
  private brtfile;
  public userAccessList: UserAccess = new UserAccess();
  public menuItems: string[];
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasBrtDetailAccess = false;
  public HasExportAccess = false;
  public HasImportAccess = false;
  public HasBusinessRuleMapAccess = false

  public brtFileForImportServiceModel: CompareServiceModel = new CompareServiceModel();
  public hasBrtFile: boolean = false;
  public brtForImportData: any[];
  public selectableSettings: SelectableSettings;
  public selectedBrtsForExport: string[] = [];

  public isSelectBrtFileForImportClicked = true;
  public selectItemsForExport = false;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private businessRuleService: BusinessRuleService, private businessRuleManager: BusinessRuleManagement, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
    this.setSelectableSettings();
  }

  ngOnInit() {
    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.businessRuleTemplateList = null;
    this.displayDeleteConfirmationBox = false;
    this.businessRuleTypeList = BusinessRuleTypeEnum.getBusinessRuleTypeList();
    this.getBusinessRuleTemplateList();
    setState(this);

  }


  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: true,
      mode: 'single'
    };
  }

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
      this.HasBrtDetailAccess = true
      this.HasExportAccess = true;
      this.HasImportAccess = true;
      this.HasBusinessRuleMapAccess = true;

    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddBusinessRuleTemplate") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateBusinessRuleTemplate") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteBusinessRuleTemplate") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("GetBrtMediators") > -1)
      this.HasBrtDetailAccess = true;

    if (actions.indexOf("ExportBrtFile") > -1)
      this.HasExportAccess = true;

    if (actions.indexOf("ImportBrtFromFile") > -1)
      this.HasImportAccess = true;

    if (actions.indexOf("GetBusinessRuleMap") > -1)
      this.HasBusinessRuleMapAccess = true;

  }

  public businessRuleTemplate(id: number): any {
    return this.businessRuleTemplateList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'title': new FormControl(dataItem.title, Validators.required),
      'isActive': new FormControl(dataItem.isEnabled),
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
    this.problemDetailEditBusinessRuleTemplate = null;
    let isFormValid = (dataItem.title != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManager.updateBusinessRuleTemplate(dataItem)
        .subscribe(
          (response) => {
            this.getBusinessRuleTemplateList();
            super.getToastr().success("عملیات ویرایش قانون با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditBusinessRuleTemplate = handleException(error, super.getToastr());
            if (this.problemDetailEditBusinessRuleTemplate == null)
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
      this.businessRuleTemplateIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.businessRuleTemplateList), state) as any;
  }



  redirectToBrtDetail(businessRuleTemplate: BusinessRuleTemplateViewModel) {
    this.router.navigate(['/businessRuleTemplates/' + businessRuleTemplate.id + '/detail']);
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


  getBusinessRuleTemplateList() {
    super.setIsLoading(true);
    this.businessRuleManager.getBusinessRuleTemplateList().subscribe(
      (response) => {
        this.businessRuleTemplateList = null;
        if (response) {
          this.businessRuleTemplateList = response;
          this.businessRuleTemplateList.forEach(item => {
            item.ruleTypeText = this.getRuleTypeName(item.ruleType);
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

  saveBusinessRuleTemplate(form: NgForm) {
    super.setIsLoading(true);
    this.businessRuleManager.insertBusinessRuleTemplate(this.addBusinessRuleTemplateModel)
      .subscribe(
        (response) => {
          this.getBusinessRuleTemplateList();
          form.reset();
          this.addBusinessRuleTemplateModel = new BusinessRuleTemplateViewModel();
          super.getToastr().success("عملیات ثبت قانون با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailBusinessRuleTemplate = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateBusinessRuleTemplate(businessRuleTemplate: BusinessRuleTemplateViewModel) {
    this.problemDetailEditBusinessRuleTemplate = null;
    super.setIsLoading(true);
    this.businessRuleManager.updateBusinessRuleTemplate(businessRuleTemplate)
      .subscribe(
        (response) => {
          this.getBusinessRuleTemplateList();
          super.getToastr().success("عملیات ویرایش قانون با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditBusinessRuleTemplate = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteBusinessRuleTemplate(businessRuleTemplateId: string) {
    super.setIsLoading(true);
    this.businessRuleManager.deleteBusinessRuleTemplate(businessRuleTemplateId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBusinessRuleTemplateList();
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
    this.businessRuleTemplateIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteBusinessRuleTemplate(this.businessRuleTemplateIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onBusinessRuleTemplateSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveBusinessRuleTemplate(form);
    }
  }

  showSubMenu(businessRuleTemplate: BusinessRuleTemplateViewModel) {
    this.selectedBusinessRuleTemplateId = businessRuleTemplate.id;
    this.businessRuleTemplateId = "Menu_" + businessRuleTemplate.id;
  }



  resetProblemDetails() {
    this.problemDetailBusinessRuleTemplate = null;
    this.problemDetailEditBusinessRuleTemplate = null;
  }

  onBusinessRuleTemplateEditSubmit(form: NgForm) {
    this.selectedBusinessRuleTemplateId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateBusinessRuleTemplate(this.businessRuleTemplateModelForEdit);
    }
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.businessRuleTemplateId);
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

  checkValidation(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode)
      return true;
    else
      return false;
  }

  public getRuleTypeName(id: number): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameById(id);
  }


  onExportClick() {
    this.exportBrtFile();
  }

  onImportClick(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.isSelectBrtFileForImportClicked = true;
      this.importBrtFile()
    }
  }


  exportBrtFile() {
    super.setIsLoading(true);
    let brtId = this.selectedBrtsForExport[0];
    this.businessRuleService.exportBrtFile(brtId).subscribe(
      (response: Blob) => {
        importedSaveAs(response, "Brt_" + brtId + ".txt");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }


  importBrtFile() {
    if (this.hasBrtFile) {
      if (this.brtFileForImportServiceModel.fileContent != null) {
        this.businessRuleService.importBrtFile(this.brtFileForImportServiceModel.fileContent, true).subscribe(
          (response) => {
            if (response) {
              this.displayDuplicateConfirmationBox = true;
              this.sharedService.putData('آیا میخواهید اطلاعات قالب قوانین بروزرسانی شود؟');
            } else {
              this.importFile();
            }
          });

      } else {
        super.getToastr().error(Messages.notFoundFile, "");
      }

    }
  }

  importFile() {
    super.setIsLoading(true);
    this.businessRuleService.importBrtFile(this.brtFileForImportServiceModel.fileContent, false)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات بارگذاری با موفقیت انجام شد.", "");
          this.getBusinessRuleTemplateList();
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailBusinessRuleTemplate = handleException(error, super.getToastr());
          this.getBusinessRuleTemplateList();
          super.setIsLoading(false);
        }
      );
    this.displayDuplicateConfirmationBox = false;
    this.isSelectBrtFileForImportClicked = false;
    this.selectItemsForExport = false;
    this.hasBrtFile = false;
    this.brtFileForImportServiceModel.name = "";
    this.brtFileForImportServiceModel.fileContent = "";
    this.brtfile.nativeElement.value = '';

  }


  onNoConfirmDuplicateClicked() {
    this.displayDuplicateConfirmationBox = false;
  }

  onYesConfirmDuplicateClicked() {
    this.importFile();
  }

  uploadBrt(file) {
    if (file[0] != null)
      this.hasBrtFile = true;
    this.brtFileForImportServiceModel.name = file[0].name;
    this.brtFileForImportServiceModel.fileContent = file;
    this.brtForImportData = [];
    this.isSelectBrtFileForImportClicked = false;
  }

  public onSelectedKeysChange(e) {
    if (this.selectedBrtsForExport.length > 0) {
      this.selectItemsForExport = true;
    }
    else {
      this.selectItemsForExport = false;
    }
  }

  redirectToBusinessRuleApiSubscription(data: BusinessRuleTemplateViewModel) {

    this.router.navigate(['/businessRuleApiSubscription/' + data.id]);
  }
}



export class CompareServiceModel {
  public url: string;
  public fileContent: any;
  public name: string;
}



import { OnInit, Component, Output, Input } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { EndpointManagment } from "../../endpoints/endpoint.management";
import { MediatorManagment } from "../mediator.management";
import { MediatorService } from "../mediator.service";
import { BaseComponent } from "../../../../shared/base.component";
import { EnumModel } from "../../../../shared/models/enum.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { MediatorViewModel } from "../../../../shared/models/mediator/mediatorView.model";
import { EndpointViewModel } from "../../../../shared/models/endpoint/endpointView.model";
import { ConstItem, Messages } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { saveAs as importedSaveAs } from "file-saver";
import { MenuModel } from "../../../../shared/models/menu.model";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { MediatorTypeEnum } from "../../../../shared/models/enum/mediatorType.enum";

@Component({
  selector: 'app-mediator',
  templateUrl: './mediator.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class MediatorComponent extends BaseComponent implements OnInit {

  public componentName: string = "Mediator";
  public mediatorList: MediatorViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public mediatorIdForDelete: string;
  public problemDetailMediator: ProblemDetail;
  public fileServiceModel: FileServiceModel = new FileServiceModel();
  public dllFileServiceModel: FileServiceModel = new FileServiceModel();
  public addMediatorModel: MediatorViewModel = new MediatorViewModel();
  public mediatorModelForEdit: MediatorViewModel;
  public problemDetailEditMediator: ProblemDetail;
  public selectedMediatorId: number;
  public mediatorId: string = "";
  public canChangeZoneType: boolean = true;
  public hasFile: boolean = false;
  public hasDllFile: boolean = false;
  public canChangeReverseStatus: boolean = false;
  public canChangeTimeoutStatus: boolean = false;
  public zoneTypeList: string[];
  public endpointList: EndpointViewModel[];
  public endpointListFiltered: EndpointViewModel[];
  public endpointAddressSelected: EndpointViewModel = new EndpointViewModel();
  public endpointViewModel: EndpointViewModel = new EndpointViewModel();
  public tempMediatorList: MediatorViewModel[];
  public mediatorTypeList: EnumModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public userAccessList: UserAccess = new UserAccess();
  public menuItems: string[];
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public hasTransferDllAccess = false;
  public hasUploadAccess = false;
  public hasDownloadAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private endpointManagment: EndpointManagment, private mediatorService: MediatorService, private mediatorManager: MediatorManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit() {
    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.mediatorList = null;
    this.displayDeleteConfirmationBox = false;
    this.zoneTypeList = this.zoneTypeEnum.getZoneTypeList();
    this.mediatorTypeList = MediatorTypeEnum.getMediatorTypeList();
    this.getEndpointList();
    this.getMediatorList();
    setState(this);

  }


  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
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
        this.menuItems = this.getMenuItems();
        this.ManageAccesses();
      }
    } else {
      this.menuItems = this.getMenuItems();

      this.HasCreateAccess = true;
      this.HasDeleteAccess = true;
      this.hasDownloadAccess = true;
      this.hasTransferDllAccess = true;
      this.HasUpdateAccess = true;
      this.hasUploadAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddMediator") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateMediator") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteMediator") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("TransferFile") > -1)
      this.hasTransferDllAccess = true;

    if (actions.indexOf("DownloadMediatorsFile") > -1)
      this.hasDownloadAccess = true;

    if (actions.indexOf("ImportMediatorFile") > -1)
      this.hasUploadAccess = true;
  }
  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push('Regex');
      menuItems.push('MediatorApis');

    }
    else {
      var actions = this.userAccessList.actions.map(a => a.id);

      if (actions.indexOf("GetMediatorRegexs") > -1)
        menuItems.push('Regex');
      if (actions.indexOf("GetModuleApisMediator") > -1)
        menuItems.push('MediatorApis');
    }

    return menuItems;
  }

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
  public mediator(id: number): any {
    return this.mediatorList.find(x => x.id === id);
  }

  //mediatorViewModel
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
    this.problemDetailEditMediator = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.mediatorManager.updateMediator(client)
        .subscribe(
          (response) => {
            this.getMediatorList();
            super.getToastr().success("عملیات ویرایش مدیاتور با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditMediator = handleException(error, super.getToastr());
            if (this.problemDetailEditMediator == null)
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
      this.sharedService.putData('آیا از حذف مدیاتور ' + dataItem.name + ' اطمینان دارید؟ ');
      this.mediatorIdForDelete = dataItem.guid;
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
    this.gridData = process(cloneObject(this.mediatorList), this.state) as any;
  }


  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "Regex":
        {
          this.redirectToMediatorRegex(dataItem);
          break;
        }
      case "MediatorApis":
        {
          this.redirectToMediatorApis(dataItem);
          break;
        }

      default:
        {
          break;
        }
    }
  }

  redirectToMediatorRegex(mediator: MediatorViewModel) {
    this.mediatorId = mediator.guid;
    this.router.navigate(['/mediators/' + this.mediatorId + '/regexs']);
  }

  redirectToMediatorApis(mediator: MediatorViewModel) {
    this.router.navigate(['/mediatorApis/' + mediator.nameSpace]);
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


  getMediatorList() {
    super.setIsLoading(true);
    this.mediatorManager.getMediatorList().subscribe(
      (response) => {
        this.mediatorList = null;
        if (response) {
          this.mediatorList = response;
          this.mediatorList.forEach(item => {
            item.zoneTypeText = this.getZoneTypeName((item.zone));
            item.mediatorTypeText = this.getMediatorTypeName(item.mediatorType);
          });
          this.loadItems();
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

  saveMediator(form: NgForm) {
    this.addMediatorModel.endpointAddressId = this.endpointAddressSelected.guid;
    super.setIsLoading(true);
    this.mediatorManager.insertMediator(this.addMediatorModel)
      .subscribe(
        (response) => {
          this.getMediatorList();
          form.reset();
          this.addMediatorModel = new MediatorViewModel();
          super.getToastr().success("عملیات ثبت مدیتور با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailMediator = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateMediator(mediator: MediatorViewModel) {
    this.problemDetailEditMediator = null;
    super.setIsLoading(true);
    this.mediatorManager.updateMediator(mediator)
      .subscribe(
        (response) => {
          this.getMediatorList();
          super.getToastr().success("عملیات ویرایش مدیتور با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditMediator = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteMediator(moduleId: string) {
    super.setIsLoading(true);
    this.mediatorManager.deleteMediator(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getMediatorList();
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
    this.mediatorIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteMediator(this.mediatorIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onMediatorSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveMediator(form);
    }
  }

  showSubMenu(mediator: MediatorViewModel) {
    this.selectedMediatorId = mediator.id;
    this.mediatorId = "Menu_" + mediator.id;
  }



  resetProblemDetails() {
    this.problemDetailMediator = null;
    this.problemDetailEditMediator = null;
  }

  onMediatorEditSubmit(form: NgForm) {
    this.selectedMediatorId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateMediator(this.mediatorModelForEdit);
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
    let elem: HTMLElement = document.getElementById(this.mediatorId);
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
  public getMediatorTypeName(id: number): string {
    return MediatorTypeEnum.getMediatorTypeNameById(id);
  }

  public getAddressName(id: string): string {
    this.endpointManagment.getEndpoint(id).subscribe(
      (response) => {
        this.endpointViewModel = null;
        if (response) {
          this.endpointViewModel = response;
          return this.endpointViewModel.name;
        }
        return this.endpointViewModel.name;
      },
      (error) => {
        handleException(error, super.getToastr());
      }
    );
    return "";
  }
  uploadFile(file) {
    this.hasFile = true;
    this.fileServiceModel.name = file[0].name;
    this.fileServiceModel.fileContent = file;
  }
  uploadDllFile(file) {
    this.hasDllFile = true;
    this.dllFileServiceModel.name = file[0].name;
    this.dllFileServiceModel.fileContent = file;
  }

  //onSaveFileClicked(form: NgForm) {
  //  if (this.checkValidation(form)) {
  //      if (this.fileServiceModel.fileContent != null) {
  //        this.saveFile();
  //      }
  //      else {
  //        super.getToastr().error(Messages.notFoundFile, "");
  //      }

  //  }
  //}

  onDeleteFileClicked() {
    this.displayDeleteConfirmationBox = true;
    this.sharedService.putData('آیا از حذف فایل اطمینان دارید؟');
  }

  checkValidation(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode)
      return true;
    else
      return false;
  }
  //saveFile() {
  //  super.setIsLoading(true);
  //  this.mediatorService.saveFile(this.fileServiceModel.fileContent)
  //    .subscribe((response) => {
  //      super.getToastr().success(Messages.successMessage, "");
  //      super.setIsLoading(false);
  //      this.hasFile = true;
  //    }, (error) => {
  //      super.setIsLoading(false);
  //      handleException(error, super.getToastr());
  //    });
  //}

  onDownloadClick() {
    this.downloadFile();
  }

  downloadFile() {
    super.setIsLoading(true);
    this.mediatorService.downloadFile().subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        importedSaveAs(response, "Mediators.txt");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }

  importMediatorFile(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.importFile();
    }
  }
  importFile() {
    if (this.hasFile) {
      if (this.fileServiceModel.fileContent != null) {
        super.setIsLoading(true);
        this.mediatorService.importFile(this.fileServiceModel.fileContent)
          .subscribe(
            (response) => {
              this.getMediatorList();
              super.getToastr().success("عملیات بارگذاری با موفقیت انجام شد.", "");
              super.setIsLoading(false);
            },
            (error) => {
              this.problemDetailEditMediator = handleException(error, super.getToastr());
              super.setIsLoading(false);
            }
          );
        this.hasFile = false;
        this.fileServiceModel.name = "";
        this.fileServiceModel.fileContent = "";
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  transferMediatorDllFile(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.transferFile();
    }
  }
  transferFile() {
    if (this.hasDllFile) {
      if (this.dllFileServiceModel.fileContent != null) {
        super.setIsLoading(true);
        this.mediatorService.transferFile(this.dllFileServiceModel.fileContent)
          .subscribe(
            (response) => {
              super.getToastr().success("عملیات انتقال فایل با موفقیت انجام شد.", "");
              super.setIsLoading(false);
            },
            (error) => {
              this.problemDetailEditMediator = handleException(error, super.getToastr());
              super.setIsLoading(false);
            }
          );
      }
      else {
        super.getToastr().error(Messages.notFoundFile, "");
      }
    }
  }

  handleFilter(value) {
    this.endpointListFiltered = this.endpointList.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }


}
export class FileServiceModel {
  public url: string;
  public fileContent: any;
  public name: string;
}




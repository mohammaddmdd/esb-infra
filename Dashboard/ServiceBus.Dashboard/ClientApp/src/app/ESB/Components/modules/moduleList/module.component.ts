import { OnInit, Component } from "@angular/core";
import { ModuleService } from "../module.service";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { error } from "util";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { forEach } from "@angular/router/src/utils/collection";
import { ModuleManagment } from "../module.management";
import { BaseComponent } from "../../../../shared/base.component";
import { EnumModel } from "../../../../shared/models/enum.model";
import { ModuleStatusEnum } from "../../../../shared/models/enum/modulestatus.enum";
import { AuthenticationSchemeStateEnum } from "../../../../shared/models/enum/authenticationSchemaState.enum";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import 'rxjs/add/operator/filter';
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { EsbConnectionTypeEnum } from "../../../../shared/models/enum/esbConnectionType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { MediatorService } from "../../mediators/mediator.service";
import { MediatorManagment } from "../../mediators/mediator.management";
import { MediatorViewModel } from "../../../../shared/models/mediator/mediatorView.model";
import { saveAs as importedSaveAs } from "file-saver";

@Component({
  selector: 'app-modele',
  templateUrl: './module.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ModuleComponent extends BaseComponent implements OnInit {
  public componentName: string = "Module";
  public moduleList: ModuleViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public moduleIdForDelete: number;
  public problemDetailModule: ProblemDetail;
  public addModuleModel: ModuleViewModel = new ModuleViewModel();
  public moduleModelForEdit: ModuleViewModel;
  public problemDetailEditModule: ProblemDetail;
  public selectedModuleId: number;
  public canChangeEsbConnectionType: boolean = false;
  public canChangeSoapTargetNamespace: boolean = false;
  public moduleId: string = "";
  public authenticationSchemeStateist: EnumModel[];
  public esbConnectionTypeList: EnumModel[];
  public moduleTypeList: EnumModel[];
  public restModuleType = ModuleStatusEnum.Restful;
  public soapModuleType = ModuleStatusEnum.Soap;
  public passThrough = EsbConnectionTypeEnum.PassThrough;
  public tempModuleList: ModuleViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public selectableSettings: SelectableSettings;
  private userAccessList: UserAccess = new UserAccess();
  private authenticationMediators: MediatorViewModel[];
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;

  public menuItems: string[];


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private moduleManager: ModuleManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private mediatorManagment: MediatorManagment) {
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
      this.getAuthenticationMediatorList();

    });

    this.moduleList = null;
    this.displayDeleteConfirmationBox = false;

    this.esbConnectionTypeList = EsbConnectionTypeEnum.getEsbConnectionTypeList();
    this.moduleTypeList = ModuleStatusEnum.getModuleTypeList();
    setState(this);

  }

  ////////////////////////////////////////////////////////////////////////////////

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
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasDownloadAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddModule") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModule") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModule") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("ImportSwaggerFile") > -1)
      this.HasDownloadAccess = true;

  }
  getMenuItems(): any {
    var menuItems = new Array();
    if (this.userAccessList.isAdmin) {
      menuItems.push('Api');
      menuItems.push('End Point');
      menuItems.push('MsgMapping');
      menuItems.push('Input Header');
      menuItems.push('Output Header');
      menuItems.push('StaticValue');

    }
    else {
      var actions = this.userAccessList.actions.map(a => a.id);

      if (actions.indexOf("GetModuleApis") > -1)
        menuItems.push('Api');
      if (actions.indexOf("GetModuleEndpoints") > -1)
        menuItems.push('End Point');
      if (actions.indexOf("GetMsgMapping") > -1)
        menuItems.push('MsgMapping');
      if (actions.indexOf("GetModuleHeaders") > -1)
        menuItems.push('Input Header');
      if (actions.indexOf("GetModuleHeaders") > -1)
        menuItems.push('Output Header');
      if (actions.indexOf("GetStaticValues") > -1)
        menuItems.push('StaticValue');

    }


    return menuItems;
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: false,
      mode: 'single'
    };
  }

  public module(id: number): any {
    return this.moduleList.find(x => x.id === id);
  }

  //CustomerViewModel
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

  // public distinctAuthenticationSchema: any[] =
  //   AuthenticationSchemeStateEnum.getAuthenticationSchemeStateList();

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }



  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    dataItem.authenticationSchema = this.authenticationMediators.findIndex(x => x.name == dataItem.authenticationSchemaText);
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
    this.problemDetailEditModule = null;
    let isFormValid = (dataItem.name != "") && (dataItem.moduleSection != "");
    client.authenticationSchemaText = this.authenticationSchemeStateist[parseInt(dataItem.authenticationSchema)].name;
    client.authenticationSchema = this.getMediatorNamespaceFromName(this.authenticationSchemeStateist[parseInt(dataItem.authenticationSchema)].name);
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateModule(client)
        .subscribe(
          (response) => {
            this.getModuleList();
            super.getToastr().success("عملیات ویرایش ماژول با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditModule = handleException(error, super.getToastr());
            if (this.problemDetailEditModule == null)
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
      this.sharedService.putData('آیا از حذف ماژول ' + dataItem.name + ' اطمینان دارید؟ ');
      this.moduleIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.moduleList), this.state) as any;
  }


  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "Api":
        {
          this.redirectToModuleApi(dataItem);
          break;
        }
      case "End Point":
        {
          this.redirectToModuleEndPoint(dataItem);
          break;
        }
      case "MsgMapping":
        {
          this.redirectToModuleMsgMapping(dataItem);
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
      case "StaticValue":
        {
          this.redirectToStaticValue(dataItem);
          break;
        }

      default:
        {
          break;
        }
    }
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  ///////////////////////////////////////////////////

  onDownloadApisClick() {
    this.downloadFile();
  }

  downloadFile() {
    super.setIsLoading(true);
    this.moduleManager.downloadSwaggerFiles().subscribe(
      (response) => {
        super.getToastr().success("عملیات بروزرسانی فایل Swagger با موفقیت انجام شد.", "");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      });
  }


  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////


  getModuleList() {
    super.setIsLoading(true);
    this.moduleManager.getModuleList().subscribe(
      (response) => {
        this.moduleList = null;
        if (response) {
          this.moduleList = response;
          this.moduleList.forEach(item => {
            item.moduleTypeText = this.getModuleTypeName(item.moduleType);
            item.authenticationSchemaText = this.getAuthenticationSchemaName(item.authenticationSchema);
            item.esbConnectionTypeText = this.getEsbConnectionTypeName(<number>item.esbConnectionType);
          });
          this.loadItems();
          this.tempModuleList = cloneObject(this.moduleList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveModule(form: NgForm) {
    super.setIsLoading(true);
    let authName = this.authenticationSchemeStateist[parseInt(this.addModuleModel.authenticationSchema)].name;
    this.addModuleModel.authenticationSchema = this.getMediatorNamespaceFromName(authName);

    this.moduleManager.insertModule(this.addModuleModel)
      .subscribe(
        (response) => {
          this.getModuleList();
          form.reset();
          this.addModuleModel = new ModuleViewModel();
          super.getToastr().success("عملیات ثبت ماژول با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailModule = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  updateModule(module: ModuleViewModel) {
    this.problemDetailEditModule = null;
    super.setIsLoading(true);
    module.authenticationSchema = this.getMediatorNamespaceFromName(this.addModuleModel.authenticationSchemaText);
    module.authenticationSchemaText = this.getMediatorNamespaceFromName(this.addModuleModel.authenticationSchemaText);
    this.moduleManager.updateModule(module)
      .subscribe(
        (response) => {
          this.getModuleList();
          super.getToastr().success("عملیات ویرایش مشتری با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditModule = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteModule(moduleId: number) {
    super.setIsLoading(true);
    this.moduleManager.deleteModule(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getModuleList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  //gotoEditMode(module: ModuleViewModel) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.moduleList);
  //  this.moduleModelForEdit = cloneObject(module);
  //  module.isEditMode = true;
  //}

  //cancelEdit(module: ModuleViewModel) {
  //  this.resetProblemDetails();
  //  module.isEditMode = false;
  //}

  //onDeleteModule(module: ModuleViewModel) {
  //  this.resetProblemDetails();
  //  this.displayDeleteConfirmationBox = true;
  //  this.sharedService.putData('آیا از حذف ماژول ' + module.name + ' اطمینان دارید؟ ');
  //  this.moduleIdForDelete = module.id;
  //}

  onNoConfirmClicked() {
    this.moduleIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteModule(this.moduleIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onModuleSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveModule(form);
    }
  }

  showSubMenu(module: ModuleViewModel) {
    this.selectedModuleId = module.id;
    this.moduleId = "Menu_" + module.id;
  }

  redirectToModuleApi(module: ModuleViewModel) {
    this.router.navigate(['/modules/' + module.id + '/apis']);
  }

  redirectToModuleEndPoint(module: ModuleViewModel) {
    this.router.navigate(['/modules/' + module.id + '/endpoints']);
  }

  redirectToModuleMsgMapping(module: ModuleViewModel) {
    this.router.navigate(['/modules/' + module.id + '/msgMapping']);
  }


  redirectToModuleHeader(module: ModuleViewModel, headerIOType: number) {
    if (headerIOType == 1)
      this.router.navigate(['/headers/module/' + module.id + '/' + headerIOType.toString() + '/' + '1']);
    else
      this.router.navigate(['/headers/module/' + module.id + '/' + headerIOType.toString() + '/' + '2']);
  }

  redirectToStaticValue(module: ModuleViewModel) {
    this.router.navigate(['/staticValues/module/' + module.id])

  }

  resetProblemDetails() {
    this.problemDetailModule = null;
    this.problemDetailEditModule = null;
  }

  onModuleEditSubmit(form: NgForm) {
    this.selectedModuleId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateModule(this.moduleModelForEdit);
    }
  }

  changeModuleType() {
    if (this.addModuleModel.moduleType == ModuleStatusEnum.Soap) {
      this.canChangeEsbConnectionType = true;
    }
    else {
      this.canChangeSoapTargetNamespace = false;
      this.canChangeEsbConnectionType = false;
      this.addModuleModel.soapTargetNamespace = '';
      this.addModuleModel.esbConnectionType = EsbConnectionTypeEnum.PassThrough;
    }
  }
  changeEsbConnectionType() {
    if (this.addModuleModel.esbConnectionType == EsbConnectionTypeEnum.GenerateRestApi) {
      this.canChangeSoapTargetNamespace = true;
    }
    else {
      this.canChangeSoapTargetNamespace = false;
      this.addModuleModel.soapTargetNamespace = '';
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
    let elem: HTMLElement = document.getElementById(this.moduleId);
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

  changeEditModuleType(moduleModelForEdit: ModuleViewModel) {
    if (moduleModelForEdit.moduleType == ModuleStatusEnum.Restful) {
      moduleModelForEdit.soapTargetNamespace = '';
      moduleModelForEdit.esbConnectionType = EsbConnectionTypeEnum.PassThrough;
    }
  }

  downloadWsdl(moduleId: number, moduleSection: string) {
    super.setIsLoading(true);
    this.moduleManager.downloadWsdl(moduleId).subscribe(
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

  public getModuleTypeName(id: number): string {
    return ModuleStatusEnum.getModuleTypeNameById(id);
  }

  public getAuthenticationSchemaName(name: string): string {

    var authenticationName = this.authenticationMediators.find(x => x.nameSpace == name);
    return authenticationName.name;
  }
  public getAuthenticationSchemaByIndex(index: number): string {
    return this.authenticationSchemeStateist[index].name;
  }


  private getAuthenticationMediatorList() {
    super.setIsLoading(true);
    this.mediatorManagment.getMediatorWithMediatorTypeList(2).subscribe(
      (response) => {
        var enumlist = null;
        if (response) {
          this.authenticationMediators = response;
          for (let index = 0; index < this.authenticationMediators.length; index++) {
            if (index == 0)
              enumlist = [new EnumModel(index, this.authenticationMediators[index].name)];
            else
              enumlist.push(new EnumModel(index, this.authenticationMediators[index].name));
          }
          this.authenticationSchemeStateist = enumlist;
          this.getModuleList();
          super.setIsLoading(false);
        }
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );

  }

  private getMediatorNamespaceFromName(name: string): string {
    var authenticationModel = this.authenticationMediators.find(x => x.name == name);
    return authenticationModel.nameSpace;
  }

  public getEsbConnectionTypeName(id: number): string {
    return EsbConnectionTypeEnum.getEsbConnectionTypeNameById(id);
  }

  //public searchOnTable() {
  //  this.moduleList = [];
  //  for (let i = 0; i < this.tempModuleList.length; i++) {
  //    let isFound: boolean = false;
  //    if (this.tempModuleList[i].name.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.getModuleTypeName(this.tempModuleList[i].moduleType).toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempModuleList[i].moduleSection.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempModuleList[i].authenticationSchema.toString().toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if ((this.tempModuleList[i].soapTargetNamespace != undefined) && (this.tempModuleList[i].soapTargetNamespace.toLowerCase().includes(this.searchInput.toLowerCase())))
  //      isFound = true;
  //    if (isFound) {
  //      this.moduleList.push(this.tempModuleList[i]);
  //    }
  //  }
  //}
}




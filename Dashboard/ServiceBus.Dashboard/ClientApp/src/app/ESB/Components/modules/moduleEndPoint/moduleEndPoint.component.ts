import { Component, OnInit, OnDestroy } from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject } from "rxjs";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { ModuleManagment } from "../module.management";
import { saveAs as importedSaveAs } from "file-saver";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { BaseComponent } from "../../../../shared/base.component";
import { EndpointViewModel } from "../../../../shared/models/module/endpoint/endpointView.model";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { ModuleEndpointSSLPolicyEnum } from "../../../../shared/models/enum/moduleEndpointSSLPolicy.enum";
import { EnumModel } from "../../../../shared/models/enum.model";
import { handleException, cloneObject, validateForm } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { forEach } from "@angular/router/src/utils/collection";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-moduleEndPoint',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './moduleEndPoint.component.html',

})

export class ModuleEndPointComponent extends BaseComponent implements OnInit, OnDestroy {
  public componentName: string = "ModuleEndPoint";

  public subscription: Subscription;
  public moduleId: number;
  public certificateTypes: EnumModel[];
  public addEndpointModel: EndpointViewModel = new EndpointViewModel();
  public editEndpointModel: EndpointViewModel = new EndpointViewModel();
  public endpointList: EndpointViewModel[];
  public deletedEndpointList: EndpointViewModel[] = [];
  moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public problemDetailEndPoint: ProblemDetail;
  public problemDetailEdit: ProblemDetail;
  public problemDetailAddEndPoint: ProblemDetail;
  public selectedEndpointId: number;
  public endPointId: string = "";
  public endPointIdForDelete: number;
  public displayDeleteConfirmationBox: boolean;
  public fileExt: string = "cer,cert,crt";
  public uploadDisabled = true;
  public urlRegex = ConstItem.UrlRegex;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;
  public HasUploadAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private sharedService: SharedDataService, private moduleManager: ModuleManagment, private router: Router, private toasterPara: ToastrService, private translateServiceParameter: LanguageManagerService, private route: ActivatedRoute) {
    super(toasterPara, translateServiceParameter);
  }

  ngOnInit(): void {

    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.subscription = this.route.params
      .subscribe((param: Params) => {
        this.displayDeleteConfirmationBox = false;
        this.moduleId = param['id'];
        this.certificateTypes = ModuleEndpointSSLPolicyEnum.getList();
        this.getModuleAndEndpointList(this.moduleId);

      });

  }


  //////////////////////////////////////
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
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasDownloadAccess = true;
      this.HasUploadAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddModuleEndpoint") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateModuleEndpoints") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteModuleEndpoint") > -1)
      this.HasDeleteAccess = true;
    if (actions.indexOf("DownloadCertificate") > -1)
      this.HasDownloadAccess = true;
    if (actions.indexOf("UploadCertificate") > -1)
      this.HasUploadAccess = true;
  }

  public moduleEndpoint(id: number): any {
    return this.endpointList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'url': new FormControl(dataItem.url),//, Validators.required),
      'sSLPolicy': new FormControl(dataItem.sSLPolicy),
      //'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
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
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      //dataItem.isEditMode = true;
      //this.moduleEndpoint(dataItem.id).isEditMode = true;
      //this.loadItems();
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {

    var endPointModel = dataItem;
    let isFormValid: boolean = validateForm(null);
    isFormValid = isFormValid && (dataItem.url != "");
    if (isFormValid) {
      this.problemDetailAddEndPoint = null;
      super.setIsLoading(true);
      this.moduleManager.updateModuleEndpoint(endPointModel.id, endPointModel)
        .subscribe(
          (response) => {
            this.getEndpointList(this.moduleId);
            //this.getModuleAndEndpointList(this.moduleId);
            super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
            this.moduleEndpoint(dataItem.id).isEditItem = false;
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEndPoint = handleException(error, super.getToastr());
            if (this.problemDetailEndPoint == null)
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
      let message = "آیا از حذف آدرس " + " <p class='direction'> " + dataItem.url + " </p> " + " اطمینان دارید؟ ";
      this.sharedService.putData(message);
      this.endPointIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.endpointList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;

      this.endpointList.forEach(item => {
        item.isEditMode = false;
      });

      this.loadItems();
    }
  }

  //////////////////////////////////////


  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.endPointId);
    if (elem != null) {
      if (!(<HTMLElement>event.srcElement).classList.contains("popUp")) {
        elem.style.visibility = "hidden";
      }
      else {
        elem.style.visibility = "";
      }
    }
  }

  getModuleAndEndpointList(moduleId: number) {

    super.setIsLoading(true);

    this.moduleNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.getEndpointList(moduleId);
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  getEndpointList(moduleId: number) {
    super.setIsLoading(true);
    this.moduleManager.getModuleEndpointList(moduleId).subscribe(
      (response) => {
        this.endpointList = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  //onDeleteModuleEndPoint(endpointViewModel: EndpointViewModel) {
  //  this.resetProblemDetails();
  //  this.displayDeleteConfirmationBox = true;
  //  this.sharedService.putData('آیا از حذف آدرس   ' + endpointViewModel.url + ' اطمینان دارید؟ ');
  //  this.endPointIdForDelete = endpointViewModel.id;
  //}

  onNoConfirmClicked() {
    this.endPointIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.onDelete(this.endPointIdForDelete);
  }

  onDelete(moduleEndPointid) {
    super.setIsLoading(true);
    this.moduleManager.deleteModuleEndPoint(moduleEndPointid).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        this.displayDeleteConfirmationBox = false;
        this.getEndpointList(this.moduleId);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  //onCancelEdit(endpoint: EndpointViewModel) {
  //  endpoint.isEditMode = false;
  //}

  //gotoEditMode(endpoint: EndpointViewModel) {
  //  let foundRow = null;
  //  this.problemDetailEndPoint = null;
  //  super.resetEditModeForList(this.endpointList);
  //  for (let i = 0; i < this.endpointList.length; i++)
  //    if (endpoint.uniqueRowId === this.endpointList[i].uniqueRowId)
  //      foundRow = this.endpointList[i];

  //  this.editEndpointModel = cloneObject(foundRow);
  //  endpoint.isEditMode = true;
  //}

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.endpointList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
      this.cancelShowFileUpload();
    }
  }

  cancelShowFileUpload() {
    this.selectedEndpointId = 0;

  }

  //cancelEditModel(endpointList) {
  //  endpointList.forEach(obj => obj.isEditMode = false);
  //}

  onAddSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveEndPoint(form);
    }
  }

  DownloadCertificate(moduleEndpointId: number) {
    super.setIsLoading(true);
    this.moduleManager.downloadCertificate(moduleEndpointId).subscribe(
      (response: Blob) => {
        let thefile = new Blob([response], { type: response.type })
        importedSaveAs(response, "certificate.cer");
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        this.problemDetailEndPoint = handleException(error, super.getToastr());
      });
  }

  saveEndPoint(form: NgForm) {
    super.setIsLoading(true);
    this.moduleManager.insertModuleEndPoint(this.moduleId, this.addEndpointModel)
      .subscribe(
        (response) => {
          this.getEndpointList(this.moduleId);
          super.getToastr().success("عملیات ثبت دسترسی با موفقیت انجام شد.", "");
          form.reset();
          this.addEndpointModel = new EndpointViewModel();
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailAddEndPoint = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  resetProblemDetails() {
    this.problemDetailEdit = null;
    this.problemDetailEndPoint = null;
  }

  onEditSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateModuleEndPoint(this.editEndpointModel);
    }
  }

  updateModuleEndPoint(endpointViewModel: EndpointViewModel) {
    this.problemDetailEdit = null;
    super.setIsLoading(true);
    this.moduleManager.updateModuleEndpoint(endpointViewModel.id, endpointViewModel)
      .subscribe(
        (response) => {
          this.getEndpointList(this.moduleId);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEndPoint = handleException(error, super.getToastr());
          super.setIsLoading(false)
        }
      );
  }


  getCertificateName(certificateCode: number) {
    return ModuleEndpointSSLPolicyEnum.getItemNameById(certificateCode);
  }

  showFileUpload(endpointViewModel: EndpointViewModel) {
    this.selectedEndpointId = endpointViewModel.id;
    this.endPointId = "Menu_" + endpointViewModel.id;
  }

  uploadFile(moduleEndPointid) {
    if (this.addEndpointModel.certificate != null) {
      super.setIsLoading(true);
      this.moduleManager.UploadEndpointFile(moduleEndPointid, this.addEndpointModel.certificate)
        .subscribe((response) => {
          this.getEndpointList(this.moduleId);
          this.selectedEndpointId = 0;
          this.addEndpointModel.certificate = null;
          super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        }, (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
    else {
      super.getToastr().error("فایلی یافت نشد.", "");

    }
  }

  onDeleteFileUpload(endpointViewModel: EndpointViewModel) {
    super.setIsLoading(true);
    endpointViewModel.isCertificateDeleted = true;
    this.moduleManager.updateModuleEndpoint(endpointViewModel.id, endpointViewModel).subscribe(
      (response) => {
        this.displayDeleteConfirmationBox = false;
        this.getEndpointList(this.moduleId);
        endpointViewModel.isCertificateDeleted = false;
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  uploadFileSelected(endPointViewModel: EndpointViewModel, file) {
    if (file != null) {
      if (this.isValidFileExtension(file)) {
        this.addEndpointModel.certificate = file;
        this.uploadDisabled = false;
      }
      else {
        this.uploadDisabled = true;
        super.getToastr().error("فرمت فایل صحیح نمیباشد.");
      }
    }
    else {
      super.getToastr().error("فایلی یافت نشد.")
    }

  }
  private isValidFileExtension(files) {
    var extensions = (this.fileExt.split(','))
      .map(function (x) { return x.toLocaleUpperCase().trim() });

    for (var i = 0; i < files.length; i++) {
      var ext = files[i].name.toUpperCase().split('.').pop() || files[i].name;
      var exists = extensions.indexOf(ext) > -1;
      if (!exists) {
        return false;
      }
    }
    return true;
  }

  cancelFile() {
    this.selectedEndpointId = 0;
  }
}

import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { EndpointManagment } from "../endpoint.management";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { EndpointViewModel } from "../../../../shared/models/endpoint/endpointView.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-endpoint',
  templateUrl: './endpoint.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class EndpointComponent extends BaseComponent implements OnInit {

  public componentName: string = "endpoint";
  public endpointList: EndpointViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public endpointIdForDelete: string;
  public problemDetailEndpoint: ProblemDetail;
  public addEndpointModel: EndpointViewModel = new EndpointViewModel();
  public endpointModelForEdit: EndpointViewModel;
  public problemDetailEditEndpoint: ProblemDetail;
  public selectedEndpointId: number;
  public endpointId: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempEndpointList: EndpointViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private endpointManager: EndpointManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.endpointList = null;
    this.displayDeleteConfirmationBox = false;
    this.getEndpointList();
    setState(this);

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
    if (actions.indexOf("AddEndpoint") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateEndpoint") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteEndpoint") > -1)
      this.HasDeleteAccess = true;
  }

  public endpoint(id: number): any {
    return this.endpointList.find(x => x.id === id);
  }

  //EndpointViewModel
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
    this.problemDetailEditEndpoint = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.endpointManager.updateEndpoint(client)
        .subscribe(
          (response) => {
            this.getEndpointList();
            super.getToastr().success("عملیات ویرایش سرویس‌دهنده با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditEndpoint = handleException(error, super.getToastr());
            if (this.problemDetailEditEndpoint == null)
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
      this.sharedService.putData('آیا از حذف عبارت با قاعده ' + dataItem.name + ' اطمینان دارید؟ ');
      this.endpointIdForDelete = dataItem.guid;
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
    this.gridData = process(cloneObject(this.endpointList), this.state) as any;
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


  getEndpointList() {
    super.setIsLoading(true);
    this.endpointManager.getEndpointList().subscribe(
      (response) => {
        this.endpointList = null;
        if (response) {
          this.endpointList = response;
          this.loadItems();
          this.tempEndpointList = cloneObject(this.endpointList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveEndpoint(form: NgForm) {
    super.setIsLoading(true);
    this.endpointManager.insertEndpoint(this.addEndpointModel)
      .subscribe(
        (response) => {
          this.getEndpointList();
          form.reset();
          this.addEndpointModel = new EndpointViewModel();
          super.getToastr().success("عملیات ثبت سرویس‌دهنده با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEndpoint = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateEndpoint(Endpoint: EndpointViewModel) {
    this.problemDetailEditEndpoint = null;
    super.setIsLoading(true);
    this.endpointManager.updateEndpoint(Endpoint)
      .subscribe(
        (response) => {
          this.getEndpointList();
          super.getToastr().success("عملیات ویرایش عبارت با قاعده با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditEndpoint = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteEndpoint(moduleId: string) {
    super.setIsLoading(true);
    this.endpointManager.deleteEndpoint(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getEndpointList();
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
    this.endpointIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteEndpoint(this.endpointIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onEndpointSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveEndpoint(form);
    }
  }

  showSubMenu(Endpoint: EndpointViewModel) {
    this.selectedEndpointId = Endpoint.id;
    this.endpointId = "Menu_" + Endpoint.id;
  }



  resetProblemDetails() {
    this.problemDetailEndpoint = null;
    this.problemDetailEditEndpoint = null;
  }

  onEndpointEditSubmit(form: NgForm) {
    this.selectedEndpointId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateEndpoint(this.endpointModelForEdit);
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
    let elem: HTMLElement = document.getElementById(this.endpointId);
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

}




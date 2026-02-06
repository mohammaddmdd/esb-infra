import { OnInit, Component, Output } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { ClientManagment } from "../client.management";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ClientIpViewModel } from "../../../../shared/models/client/clientIpView.model";
import { ClientIpModel, ClientIpAddModel } from "../../../../shared/models/client/clientIp.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState, ipRangeCalculation } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { Subscription, Subject } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { SelectableSettings } from '@progress/kendo-angular-grid';

@Component({
  selector: 'app-clientIp',
  templateUrl: './clientIp.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ClientIpComponent extends BaseComponent implements OnInit {

  public componentName: string = "clientIps";
  public clientIpList: ClientIpModel[];
  public displayDeleteConfirmationBox: boolean;
  public clientIpDeleteModel: ClientIpModel[] = [];
  public problemDetailClientIp: ProblemDetail;
  public clientIpModel: ClientIpModel = new ClientIpModel();
  public clientIpInsertModel: ClientIpAddModel = new ClientIpAddModel();
  public clientIpModelForEdit: ClientIpModel;
  public problemDetailEditClientIp: ProblemDetail;
  public selectedClientIpId: number;
  public clientIpId: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempClientIpList: ClientIpModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private clientId: number;
  public clientIpRouteSubscription: Subscription;
  public gridData: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public selectableSettings: SelectableSettings;
  public selectedGridIds: number[] = [];


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private clientManager: ClientManagment, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, languageManagerParameter);
    this.setSelectableSettings();
  }

  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.clientIpList = null;
    this.displayDeleteConfirmationBox = false;

    this.clientIpRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.clientId = param['clientId'];
      });

    this.getClientIpList();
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
    if (actions.indexOf("AddClientIp") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateClientIp") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteClientIp") > -1)
      this.HasDeleteAccess = true;
  }

  public clientIp(id: number): any {
    return this.clientIpList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'rowNumber': new FormControl(dataItem.rowNumber),
      'id': new FormControl(dataItem.id),
      'clientId': new FormControl(dataItem.clientId),
      'ipAddress': new FormControl(dataItem.ipAddress),
      'isEnabled': new FormControl(dataItem.isEnabled)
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
    this.problemDetailClientIp = null;
    let isFormValid = (dataItem.ipAddress != "") && (dataItem.clientId != 0);
    if (isFormValid) {
      super.setIsLoading(true);
      this.clientManager.UpdateClientIp(dataItem)
        .subscribe(
          (response) => {
            this.getClientIpList();
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditClientIp = handleException(error, super.getToastr());
            if (this.problemDetailClientIp == null)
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
      this.sharedService.putData('آیا از حذف آی پی ' + dataItem.ipAddress + ' اطمینان دارید؟ ');
      this.clientIpDeleteModel = [];
      this.clientIpDeleteModel.push(dataItem);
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
    this.gridData = process(cloneObject(this.clientIpList), this.state) as any;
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

  getClientIpList() {
    super.setIsLoading(true);
    this.clientManager.getClientIpList(this.clientId).subscribe(
      (response) => {
        this.clientIpList = null;
        if (response) {
          this.clientIpList = response;
          this.loadItems();
          this.tempClientIpList = cloneObject(this.clientIpList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveClientIp(form: NgForm) {
    if (this.clientIpInsertModel.ipRangeStart) {
      super.getToastr().error("ip وارد شده به لیست اضافه نشده است (دکمه + را بزنید).", "");
      return;
    }

    if (this.clientIpInsertModel.ipAddresses.length == 0) {
      super.getToastr().error("حداقل یک ip به لیست اضافه کنید.", "");
      return;
    }

    super.setIsLoading(true);
    this.clientIpInsertModel.clientId = this.clientId;
    this.clientManager.addClientIp(this.clientIpInsertModel)
      .subscribe(
        (response) => {
          this.getClientIpList();
          form.reset();
          this.clientIpInsertModel = new ClientIpAddModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailClientIp = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  updateClientIp(model: ClientIpViewModel) {
    this.problemDetailClientIp = null;
    super.setIsLoading(true);
    this.clientManager.UpdateClientIp(this.clientIpModel)
      .subscribe(
        (response) => {
          this.getClientIpList();
          this.clientIpModel = new ClientIpViewModel();
          super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailClientIp = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteClientIp() {
    super.setIsLoading(true);
    this.clientManager.deleteClientIp(this.clientIpDeleteModel).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.clientIpDeleteModel = [];
        this.selectedGridIds = [];
        this.clientIpModel = new ClientIpViewModel();
        this.getClientIpList();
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
    this.clientIpId = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteClientIp();
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onClientIpSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.saveClientIp(form);
    }
  }

  showSubMenu(clientIpModel: ClientIpViewModel) {
    this.selectedClientIpId = clientIpModel.id;
    this.clientIpId = "Menu_" + clientIpModel.id;
  }

  resetProblemDetails() {
    this.problemDetailClientIp = null;
    this.problemDetailEditClientIp = null;
  }

  onClientIpEditSubmit(form: NgForm) {
    this.selectedClientIpId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateClientIp(this.clientIpModel);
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
    let elem: HTMLElement = document.getElementById(this.clientIpId);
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

  isValidIPaddress(ipAddress) {

    var CheckIP = /^\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}$/;
    if (ipAddress = "::1" || CheckIP.test(ipAddress))
      if (ipAddress == "::1" || CheckIP.test(ipAddress))
        return true;
      else
        return false;

  }

  onValidIpAdd(ipStart: string, ipEnd: string) {
    if (!this.isValidIPaddress(ipStart)) {
      super.getToastr().error("فرمت Ip (از) نادرست میباشد.", "");
      return;
    }

    if (ipEnd && !this.isValidIPaddress(ipEnd)) {
      super.getToastr().error("فرمت Ip (تا) نادرست میباشد.", "");
      return;
    }

    let rangeIpList: string[] = [];
    if (!ipEnd)
      rangeIpList.push(ipStart);
    else {
      ipRangeCalculation(ipEnd, ipStart, rangeIpList);
    }

    rangeIpList.forEach((item) => {
      let index = this.clientIpInsertModel.ipAddresses.indexOf(item);
      if (index > -1) {
        super.getToastr().warning(`این ip (${item}) در لیست وجود دارد.`, "");
        return;
      }
      else {
        this.clientIpInsertModel.ipAddresses.push(item);
      }
    });

    this.clientIpInsertModel.ipRangeStart = "";
    this.clientIpInsertModel.ipRangeEnd = "";
    rangeIpList = [];
  }

  onValidIpDelete(ip: string) {
    let index = this.clientIpInsertModel.ipAddresses.indexOf(ip);
    if (index > -1)
      this.clientIpInsertModel.ipAddresses.splice(index, 1);
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: false,
      mode: 'multiple'
    };
  }

  public onSelectedKeysChange(e) {
    this.clientIpDeleteModel = [];
    this.selectedGridIds.forEach((val) => {
      let item = this.clientIpList.find(m => m.id == val);
      if (item != null)
        this.clientIpDeleteModel.push(item);
    });
  }

  public onDeleteGridIps() {
    this.resetProblemDetails();

    if (this.selectedGridIds.length > 0) {
      let textIps = this.clientIpDeleteModel.map(m => m.ipAddress).join(', ');
      this.sharedService.putData('آیا از حذف آیپی(های) ' + textIps + ' اطمینان دارید؟ ');
      this.displayDeleteConfirmationBox = true;
    }
    else
      super.getToastr().warning("هیچ آیپی جهت حذف انتخاب نشده است", "");

  }

}




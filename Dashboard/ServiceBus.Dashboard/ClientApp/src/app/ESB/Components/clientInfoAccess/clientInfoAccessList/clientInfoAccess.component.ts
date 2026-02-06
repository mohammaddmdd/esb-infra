import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, generateRowNumber, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { ClientInfoAccessViewModel } from "../../../../shared/models/clientInfoAccess/clientInfoAccessView.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ClientInfoAccessManagement } from "../clientInfoAccess.management";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import {ipRangeCalculation} from '../../../../shared/common/utility'
import { SelectableSettings } from '@progress/kendo-angular-grid';

@Component({
  selector: 'app-clientInfoAccess',
  templateUrl: './clientInfoAccess.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ClientInfoAccessComponent extends BaseComponent implements OnInit {

  public componentName: string = "ClientInfoAccess";
  public clientInfoAccessList: ClientInfoAccessViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public clientInfoAccessIdForDelete: number[]=[];
  public problemDetailClientInfoAccess: ProblemDetail;
  public problemDetailEditClientInfoAccess: ProblemDetail;
  public addclientInfoAccessModel: ClientInfoAccessViewModel = new ClientInfoAccessViewModel();
  public kendoConsts: KendoConsts = new KendoConsts();
  public userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasClienInfoDetailAccess = false;
  public ipValidList:string[] = [];
  public selectableSettings: SelectableSettings;

  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor(
    private clientInfoAccessManager: ClientInfoAccessManagement,
    private router: Router,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();
  }

  //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateClientInfoAccess") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateClientInfoAccess") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteClientInfoAccess") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("GetClients") > -1 && actions.indexOf("GetClientInfoAccesses") > -1)
      this.HasClienInfoDetailAccess = true;
  }

  public clientInfoAccess(id: number): any {
    return this.clientInfoAccessList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'userName': new FormControl(dataItem.userName),
      'gateType': new FormControl(dataItem.gateType),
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
        'userName': new FormControl(dataItem.userName),
        'gateType': new FormControl(dataItem.gateType),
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
    if (!this.isValidIPaddress(dataItem.ip)) {
      super.getToastr().error("فرمت Ip نادرست میباشد.", "");
      return;
    }

    this.problemDetailEditClientInfoAccess = null;
    super.setIsLoading(true);
    this.clientInfoAccessManager.updateClientInfoAccess(dataItem)
      .subscribe(
        (response) => {
          this.getClientInfoAccessList();
          super.getToastr().success("عملیات ویرایش دسترسی با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditClientInfoAccess = handleException(error, super.getToastr());
          if (this.problemDetailEditClientInfoAccess == null)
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
      let message = 'آیا از حذف دسترسی ' + dataItem.userName + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.clientInfoAccessIdForDelete=[];
      this.clientInfoAccessIdForDelete.push(dataItem.id);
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
    this.gridData = process(cloneObject(this.clientInfoAccessList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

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
      this.HasClienInfoDetailAccess = true;
    }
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

    this.clientInfoAccessList = null;
    this.displayDeleteConfirmationBox = false;
    this.getClientInfoAccessList();
    setState(this);

  }

  deleteclientInfoAccess(clientInfoAccessId: number[]) {
    super.setIsLoading(true);
    this.clientInfoAccessManager.deleteClientInfoAccess(clientInfoAccessId).subscribe(
      (response) => {

        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.clientInfoAccessIdForDelete=[];
        this.displayDeleteConfirmationBox = false;
        this.getClientInfoAccessList();
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getClientInfoAccessList() {
    super.setIsLoading(true);
    this.clientInfoAccessManager.getClientInfoAccessList().subscribe(
      (response) => {
        this.clientInfoAccessList = null;
        if (response) {
          super.resetEditModeForList(response);
          this.clientInfoAccessList = response;
          this.loadItems();
          generateRowNumber(this.clientInfoAccessList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateClientInfoAccess(clientInfoAccessViewModel: ClientInfoAccessViewModel) {
    this.problemDetailEditClientInfoAccess = null;
    super.setIsLoading(true);
    this.clientInfoAccessManager.updateClientInfoAccess(clientInfoAccessViewModel)
      .subscribe(
        (response) => {
          this.getClientInfoAccessList();
          super.getToastr().success("عملیات ویرایش دسترسی با موفقیت انجام شد.", "");
        },
        (error) => {
          this.problemDetailEditClientInfoAccess = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  saveClientInfoAccess(form: NgForm) {
    if(this.addclientInfoAccessModel.ip){
      super.getToastr().error("ip وارد شده به لیست اضافه نشده است (دکمه + را بزنید).", "");
      return;
    }

    if (this.ipValidList.length==0) {
      super.getToastr().error("حداقل یک ip به لیست اضافه کنید.", "");
      return;
    }

    let clientInfoModel:ClientInfoAccessViewModel[]=this.ipValidList.map((x)=>{
      let item=new ClientInfoAccessViewModel();
      item.userName=this.addclientInfoAccessModel.userName;
      item.gateType=this.addclientInfoAccessModel.gateType;
      item.ip=x;
      return item;
    });

    super.setIsLoading(true);
    this.clientInfoAccessManager.insertClientInfoAccess(clientInfoModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت دسترسی با موفقیت انجام شد.", "");
          form.reset();
          this.addclientInfoAccessModel = new ClientInfoAccessViewModel();
          this.ipValidList=[];
          this.getClientInfoAccessList();
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailClientInfoAccess = handleException(error, super.getToastr());
        }
      );
  }

  isValidIPaddress(ipAddress) {
    //if (/^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$/.test(ipAddress)) {
    //  return true;
    //}
    //return false

    var CheckIP = /^\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}$/;
    if (ipAddress == "::1" || CheckIP.test(ipAddress))
      return true;
    else
      return false;

  }

  onClientInfoAccessSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveClientInfoAccess(form);
    }
  }

  onNoConfirmClicked() {
    this.clientInfoAccessIdForDelete=[];
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteclientInfoAccess(this.clientInfoAccessIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailClientInfoAccess = null;
    this.problemDetailEditClientInfoAccess = null;
  }

  redirectToClientInfoAccessDetail(clientInfoAccessViewModel: ClientInfoAccessViewModel) {
    this.router.navigate(['/clientInfoAccesses/' + clientInfoAccessViewModel.id + '/detail']);
  }

  onValidIpAdd(ip: string, ipTill: string){
    if (!this.isValidIPaddress(ip)) {
      super.getToastr().error("فرمت Ip (از) نادرست میباشد.", "");
      return;
    }

    if (ipTill && !this.isValidIPaddress(ipTill)) {
      super.getToastr().error("فرمت Ip (تا) نادرست میباشد.", "");
      return;
    }

    let rangeIpList:string[]=[];
    if(!ipTill)
      rangeIpList.push(ip);
    else{
      ipRangeCalculation(ipTill,ip,rangeIpList);
    }

    rangeIpList.forEach((item)=>{
      let index=this.ipValidList.indexOf(item);
      if(index>-1)
      {
        super.getToastr().warning(`این ip (${item}) در لیست وجود دارد.`, "");
        return;
      }
      else{
        this.ipValidList.push(item);
      }
    });

    this.addclientInfoAccessModel.ip="";
    this.addclientInfoAccessModel.ipTill="";
    rangeIpList=[];
  }

  onValidIpDelete(ip: string){
    let index=this.ipValidList.indexOf(ip);
    if(index>-1)
      this.ipValidList.splice(index,1);
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: false,
      mode: 'multiple'
    };
  }

  public onDeleteGridIps(){
    this.resetProblemDetails();

    if(this.clientInfoAccessIdForDelete.length>0){
      this.sharedDataService.putData('آیا از حذف آیتم(های) انتخابی اطمینان دارید؟ ');
      this.displayDeleteConfirmationBox = true;
    }
    else
      super.getToastr().warning("هیچ آیتمی جهت حذف انتخاب نشده است", "");
  }
  
}


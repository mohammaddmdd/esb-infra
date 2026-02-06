import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewInit } from "@angular/core";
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
import { handleException, cloneObject, validateForm, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { forEach } from "@angular/router/src/utils/collection";
import { MsgMappingViewModel } from "../../../../shared/models/module/msgMapping/msgMappingView.model";
import { MsgMappingModel } from "../../../../shared/models/module/msgMapping/msgMapping.model";
import { AutoCompleteComponent } from "@progress/kendo-angular-dropdowns";
import { ResultMessageModel } from "../../../../shared/models/resultMessage/resultMessage.model";
import { ResultMessageManagement } from "../../resultMessage/resultMessage.management";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-moduleMsgMapping',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './moduleMsgMapping.component.html',

})

export class ModuleMsgMappingComponent extends BaseComponent implements AfterViewInit, OnInit, OnDestroy {
  public componentName: string = "ModuleMsgMapping";

  public subscription: Subscription;
  public moduleId: number;
  public moduleName: string;
  public problemDetailEditModule: ProblemDetail;
  public resultMessageList: ResultMessageModel[];
  public msgMappingList: MsgMappingViewModel[];
  public addMsgMappingModel: MsgMappingModel = new MsgMappingModel();
  public deletedEndpointList: EndpointViewModel[] = [];
  moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public problemDetailMsgMapping: ProblemDetail;
  public problemDetailEdit: ProblemDetail;
  public problemDetailAddMsgMapping: ProblemDetail;
  public sourceRsCodeForDelete: string;
  public displayDeleteConfirmationBox: boolean;
  public resultMessageListFilter: ResultMessageModel[];
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public esbRsCodeFilterList: Array<string> = [];
  @ViewChild('filterName') filterName: AutoCompleteComponent;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;



  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedService: SharedDataService, private moduleManager: ModuleManagment, private resultMessageManagement: ResultMessageManagement, private router: Router, private toasterPara: ToastrService, private translateServiceParameter: LanguageManagerService, private route: ActivatedRoute) {
    super(toasterPara, translateServiceParameter);
  }


  ngOnInit(): void {

    this.sharedService.currentUserAccessData.subscribe(data => {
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
        this.getResultMessageList();
        this.getModuleMsgMappingList(this.moduleId);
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
    if (actions.indexOf("InsertMsgMapping") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("DeleteMsgMapping") > -1) {
      this.HasDeleteAccess = true;
      this.HasUpdateAccess = true;
    }
  }

  ngAfterViewInit() {
    var element = document.querySelector('.k-input');
  }

  //////////////////////////////////////

  public moduleEndpoint(id: string): any {
    return this.msgMappingList.find(x => x.ipgRsCode === id);
  }

  //createFormGroup = dataItem =>
  //  new FormGroup({
  //    'id': new FormControl(dataItem.id),
  //    'rowNumber': new FormControl(dataItem.rowNumber),
  //    'url': new FormControl(dataItem.url),//, Validators.required),
  //    'sSLPolicy': new FormControl(dataItem.sSLPolicy),
  //    //'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
  //  });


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
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var msgMappingModel = dataItem;
    this.problemDetailEditModule = null;
    let isFormValid = (dataItem.ipgRsCode != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.moduleManager.updateModuleMsgMapping(msgMappingModel)
        .subscribe(
          (response) => {
            this.getMsgMappingListById(this.moduleId);
            if (response.isSuccess)
              super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            else {
              if (response.message == "Input field are null or empty." || response.message == "ESBRsCode must be numeric.")
                super.getToastr().error("ESBRsCode معتبر نمیباشد.", "خطای فرمت داده");
              else
                super.getToastr().error(response.message, "");
            }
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
      let message = "آیا از حذف SourceRsCode " + " <p class='direction'> " + dataItem.sourceRsCode + " </p> " + " اطمینان دارید؟ ";
      this.sharedService.putData(message);
      this.sourceRsCodeForDelete = dataItem.sourceRsCode;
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
    this.gridData = process(cloneObject(this.msgMappingList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;

      this.msgMappingList.forEach(item => {
        item.isEditMode = false;
      });

      this.loadItems();
    }
  }

  //////////////////////////////////////

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }


  getModuleMsgMappingList(moduleId: number) {
    super.setIsLoading(true);
    this.moduleNotifier.subscribe((event) => {
      if (event.isSuccess) {
        this.getMsgMappingListById(moduleId);
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  getResultMessageList() {
    super.setIsLoading(true);
    this.resultMessageManagement.getResultMessageList().subscribe(
      (response) => {
        this.resultMessageList = response;
        this.resultMessageListFilter = response;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }


  getMsgMappingListById(moduleId: number) {
    super.setIsLoading(true);
    this.moduleManager.getModule(moduleId).subscribe(
      (response) => {
        this.moduleName = response.name;
        this.getMsgMappingListByName(this.moduleName);
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  getMsgMappingListByName(moduleName: string) {
    super.setIsLoading(true);
    this.moduleManager.getModuleMsgMappingList(moduleName).subscribe(
      (response) => {
        this.msgMappingList = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }


  onNoConfirmClicked() {
    this.sourceRsCodeForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.onDelete();
  }

  onDelete() {
    super.setIsLoading(true);
    var msgMappingViewModel = new MsgMappingViewModel();
    msgMappingViewModel.sourceRsCode = this.sourceRsCodeForDelete,
      msgMappingViewModel.sourceName = this.moduleName;
    this.moduleManager.deleteModuleMsgMapping(msgMappingViewModel).subscribe(
      (response) => {
        if (response.isSuccess)
          super.getToastr().success("عملیات حذف با موفقیت انجام شد.", "");
        else
          super.getToastr().error(response.message, "");
        this.displayDeleteConfirmationBox = false;
        this.getMsgMappingListById(this.moduleId);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.endpointList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  onAddSubmit(form: NgForm) {
    this.resetProblemDetails();
    if (isNullOrWhiteSpace(this.addMsgMappingModel.sourceRsCode)) {
      super.getToastr().error("SourecRSCode معتبر نمیباشد.", "خطای فرمت داده");
      return;
    }
    if ((this.addMsgMappingModel.ipgRsCode == "") || (this.addMsgMappingModel.ipgRsCode == "0" || this.addMsgMappingModel.ipgRsCode == undefined)) {
      super.getToastr().error("ESbRsCode معتبر نمیباشد.", "خطای فرمت داده");
      return;
    }
    let isFormValid: boolean = validateForm(form) && (this.addMsgMappingModel.ipgRsCode != "") && (this.addMsgMappingModel.ipgRsCode != "0") && (this.addMsgMappingModel.ipgRsCode != undefined);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      let alreadyExist = false;
      this.msgMappingList.forEach(item => {
        if ((item.ipgRsCode == this.addMsgMappingModel.ipgRsCode) || (item.sourceRsCode == this.addMsgMappingModel.sourceRsCode)) {
          alreadyExist = true;
        }
      });
      if (alreadyExist) {
        super.getToastr().error(" برای این کدها قبلا رکورد ثبت شده است.", "");
      }
      else {
        this.saveMsgMapping(form);
      }
    }
  }


  saveMsgMapping(form: NgForm) {
    super.setIsLoading(true);
    this.addMsgMappingModel.sourceName = this.moduleName;
    this.moduleManager.insertModuleMsgMapping(this.addMsgMappingModel)
      .subscribe(
        (response) => {
          this.getMsgMappingListById(this.moduleId);
          if (response.isSuccess)
            super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          else {
            if (response.message == "Input field are null or empty." || response.message == "ESBRsCode must be numeric.")
              super.getToastr().error("ESBRsCode معتبر نمیباشد.", "خطای فرمت داده");
            else
              super.getToastr().error(response.message, "");
          }

          this.filterName.reset();
          form.reset();
          this.addMsgMappingModel = new MsgMappingModel();
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailAddMsgMapping = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  resetProblemDetails() {
    this.problemDetailEdit = null;
    this.problemDetailMsgMapping = null;
  }

  public searchOnTable(value: string) {
    this.esbRsCodeFilterList = [];
    if (value != "") {
      for (let i = 0; i < this.resultMessageList.length; i++) {
        let isFound: boolean = false;
        if (this.resultMessageList[i].rsCode.toString() === value)
          isFound = true;
        if (this.resultMessageList[i].title.toLowerCase().indexOf(value.toLowerCase()) > -1)
          isFound = true;
        if (this.resultMessageList[i].enMessage.toLowerCase().indexOf(value.toLowerCase()) > -1)
          isFound = true;
        if (this.resultMessageList[i].faMessage.indexOf(value) > -1) {
          isFound = true;
        }
        if (isFound) {
          this.esbRsCodeFilterList.push(this.itemTrim(this.resultMessageList[i]));
        }
      }
    }

    if (this.esbRsCodeFilterList.length == 0) {
      for (let i = 0; i < this.resultMessageList.length; i++) {
        this.esbRsCodeFilterList.push(this.itemTrim(this.resultMessageList[i]));
      }
    }
    this.addMsgMappingModel.ipgRsCode = "";
    if (this.esbRsCodeFilterList.length > 0) {
      let item = this.esbRsCodeFilterList[0].split(',');
      this.addMsgMappingModel.ipgRsCode = item[0].trim();
    }
  }

  handleFilter(value) {
    this.searchOnTable(value);
    //this.esbRsCodedata = this.source.filter((s) => s.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  public itemTrim(item: ResultMessageModel) {
    let result = item.rsCode + ', ' + item.title.trim() + ', ' + item.enMessage.trim() + item.faMessage.trim();
    return result;

  }


}

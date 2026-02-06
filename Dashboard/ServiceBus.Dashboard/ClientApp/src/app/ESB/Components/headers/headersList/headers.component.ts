import { Component, OnInit, OnDestroy, ViewChild, Input } from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject } from "rxjs";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { ModuleService } from "../../modules/module.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { BaseComponent } from "../../../../shared/base.component";
import { HeaderModel } from "../../../../shared/models/module/header/header.model";
import { StaticHeaderModel } from "../../../../shared/models/module/header/staticHeader.model";
import { TransformHeaderModel } from "../../../../shared/models/module/header/transformHeader.model";
import { SystemHeaderModel } from "../../../../shared/models/module/header/systemHeader.model";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { BaseHeaderModel } from "../../../../shared/models/module/header/baseHeader.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { SystemHeaderEnum } from "../../../../shared/models/enum/systemHeaders.enum";
import { ConstItem } from "../../../../shared/common/constItems";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { HeaderTypeEnum } from "../../../../shared/models/enum/headerType.enum";
import { handleException, validateForm, updateListItem, cloneObject } from "../../../../shared/common/utility";
import { State, process } from "@progress/kendo-data-query";
import { transform } from "@progress/kendo-drawing/dist/npm/geometry";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ModuleManagment } from "../../modules/module.management";
import { HeaderIds } from "../../../../shared/models/module/header/HeaderId.model";

@Component({
  selector: 'app-Headers',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './headers.component.html'
})
export class HeadersComponent extends BaseComponent implements OnInit, OnDestroy {
  public componentName: string = "Headers";

  public customerRouteSubscription: Subscription;
  //public moduleId: number;
  public headerType: number;
  public headerIOType: number;
  public headerTypeInstance: HeaderTypeEnum = new HeaderTypeEnum();
  public headerListModel: HeaderModel;
  public moduleTitle: string;

  public staticHeaderAddModel: StaticHeaderModel = new StaticHeaderModel();
  public staticHeaderEditModel: StaticHeaderModel;

  public transformHeaderEditModel: TransformHeaderModel;
  public transformHeaderAddModel: TransformHeaderModel = new TransformHeaderModel();

  public systemHeaderEditModel: SystemHeaderModel;
  public systemHeaderAddModel: SystemHeaderModel = new SystemHeaderModel();

  public problemDetailEdit: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();

  private staticGridData: any[];
  private systemGridData: any[];
  private transformGridData: any[];
  private staticFormGroup: FormGroup;
  private transformFormGroup: FormGroup;
  private systemFormGroup: FormGroup;
  private staticEditedRowIndex: number;
  private transformEditedRowIndex: number;
  private systemEditedRowIndex: number;
  private staticGrid;
  private transformGrid;
  private systemGrid;
  private staticHeaderlist: StaticHeaderModel[] = [];
  private transformHeaderlist: TransformHeaderModel[] = [];
  private systemHeaderlist: SystemHeaderModel[] = [];
  private userAccessList: UserAccess = new UserAccess();
  public HasAccess = false;

  public tableNameFromUrl: string = "";
  public tableName: string = "";
  public idFromUrl: any;
  public ids: HeaderIds = new HeaderIds();

  public systemHeadersList: EnumModel[];
  public moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public stepNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedData: SharedDataService, private moduleManager: ModuleManagment, private router: Router,
    private route: ActivatedRoute, private toasterPara: ToastrService, languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit(): void {

    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.customerRouteSubscription = this.route.params
      .subscribe((param: Params) => {

        this.tableNameFromUrl = param['tableName'];
        this.idFromUrl = param['id'];
        this.headerType = param['type'];
        this.headerIOType = param['headerIOType'];

        if (this.tableNameFromUrl == 'module')
          this.tableName = "ماژول"
        else if (this.tableNameFromUrl == 'moduleApi')
          this.tableName = "سرویس"
        else if (this.tableNameFromUrl == 'apiStep')
          this.tableName = "مدیاتور"

        if (this.headerIOType == 1)
          this.moduleTitle = "هدرهای ورودی " + this.tableName
        else
          this.moduleTitle = "هدرهای خروجی " + this.tableName

        if (this.tableNameFromUrl)


        this.systemHeadersList = SystemHeaderEnum.getSystemHeaderList();

        this.getHeaderList();

      });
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
        this.ManageAccesses();
      }
    } else {
      this.HasAccess = true;

    }
  }

  ngOnDestroy(): void {
    this.customerRouteSubscription.unsubscribe();
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateModuleHeaders") > -1) {
      this.HasAccess = true;

    }
  }

  getHeaderList() {

    switch (this.tableNameFromUrl) {
      case "module":
        this.ids.moduleId = this.idFromUrl;
        break;
      case "moduleApi":
        this.ids.moduleApiId = this.idFromUrl;
        break;
      case "apiStep":
        this.ids.moduleApiStepId = this.idFromUrl;
        break;
      default:
    }

    super.setIsLoading(true);
    this.moduleManager.getModuleHeaderList(this.ids, this.headerIOType).subscribe(
      (response) => {
        this.headerListModel = response;
        this.staticHeaderlist = this.headerListModel.static;
        this.transformHeaderlist = this.headerListModel.transform;
        this.systemHeaderlist = this.headerListModel.system;

        if (this.headerIOType == 1) {
          this.systemHeaderlist.forEach(item => {
            item.systemHeaderTypeText = this.getSystemHeaderName(item.systemHeaderType);
          });
        }
        this.loadSystemItems();
        this.loadTransformItems();
        this.loadStaticItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //this.resetEditModeList();
      if (this.staticGrid)
        this.closeStaticCurrentRow(this.staticGrid);
      if (this.systemGrid)
        this.closeSystemCurrentRow(this.systemGrid);
      if (this.transformGrid)
        this.closeTransformCurrentRow(this.transformGrid);

    }
  }

  changeHeaderType(headerType: number) {
    this.headerType = headerType;
    //this.resetEditModeList();
  }

  //onUpdateStaticHeaderSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    if (this.staticHeaderEditModel.id)
  //      this.staticHeaderEditModel.entityStatus = EntityStatusEnum.Update;
  //      this.staticHeaderEditModel.entityStatus = EntityStatusEnum.Update;

  //    updateListItem(this.headerListModel.static, this.staticHeaderEditModel, this.staticHeaderEditModel.uniqueRowId);
  //    this.resetEditModeList();
  //  }
  //}

  //onUpdateTranformHeaderSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    if (this.transformHeaderEditModel.id)
  //      this.transformHeaderEditModel.entityStatus = EntityStatusEnum.Update;

  //    updateListItem(this.headerListModel.transform, this.transformHeaderEditModel, this.transformHeaderEditModel.uniqueRowId);
  //    this.resetEditModeList();
  //  }
  //}

  //onUpdateSystemHeaderSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    if (this.systemHeaderEditModel.id)
  //      this.systemHeaderEditModel.entityStatus = EntityStatusEnum.Update;

  //    updateListItem(this.headerListModel.system, this.systemHeaderEditModel, this.systemHeaderEditModel.uniqueRowId);
  //    this.resetEditModeList();
  //  }
  //}

  onStaticHeaderSubmit(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.staticEditedRowIndex);
    if (isFormValid && !isEditMode) {
      if (this.staticHeaderlist.find(x => x.outgoingName == this.staticHeaderAddModel.outgoingName && x.value == this.staticHeaderAddModel.value &&
        (x.entityStatus == EntityStatusEnum.Add || x.entityStatus == EntityStatusEnum.Unchange))) {
        this.getToastr().error("هدر تکراری است.");
        return;
      }
      this.staticHeaderAddModel.entityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.staticHeaderAddModel);
      super.pushAndOrderInList(this.staticHeaderlist, copy);
      this.loadStaticItems();
      form.reset();
      this.staticHeaderAddModel = new StaticHeaderModel();
    }
  }

  onTransformHeaderSubmit(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.transformEditedRowIndex);
    if (isFormValid && !isEditMode) {
      if (this.transformHeaderlist.find(x => x.outgoingName == this.transformHeaderAddModel.outgoingName && x.incomingName == this.transformHeaderAddModel.incomingName &&
        (x.entityStatus == EntityStatusEnum.Add || x.entityStatus == EntityStatusEnum.Unchange))) {
        this.getToastr().error("هدر تکراری است.");
        return;
      }

      this.transformHeaderAddModel.entityStatus = EntityStatusEnum.Add;
      this.transformHeaderAddModel.headerType = this.headerIOType;
      let copy = cloneObject(this.transformHeaderAddModel);
      super.pushAndOrderInList(this.transformHeaderlist, copy);
      this.loadTransformItems();
      form.reset();
      this.transformHeaderAddModel = new TransformHeaderModel();
    }
  }

  onSystemHeaderSubmit(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.systemEditedRowIndex);
    if (isFormValid && !isEditMode) {
      if (this.systemHeaderlist.find(x => x.outgoingName == this.systemHeaderAddModel.outgoingName && x.systemHeaderType == this.systemHeaderAddModel.systemHeaderType &&
        (x.entityStatus == EntityStatusEnum.Add || x.entityStatus == EntityStatusEnum.Unchange))) {
        this.getToastr().error("هدر تکراری است.");
        return;
      }

      this.systemHeaderAddModel.entityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.systemHeaderAddModel);
      super.pushAndOrderInList(this.systemHeaderlist, copy);
      this.loadSystemItems();
      form.reset();
      this.systemHeaderAddModel = new SystemHeaderModel();
    }
  }

  //onDelete(header: BaseHeaderModel, list, index) {
  //  if (header.id)
  //    header.entityStatus = EntityStatusEnum.Delete;
  //  else
  //    list.splice(index, 1);
  //}

  //onCancelEdit(header: BaseHeaderModel) {
  //  header.isEditMode = false;
  //}

  submitAll() {

    if (this.headerListModel.ids == null)
      this.headerListModel.ids = new HeaderIds();

    switch (this.tableNameFromUrl) {
      case "module":
        this.headerListModel.ids.moduleId = this.idFromUrl;
        break;
      case "moduleApi":
        this.headerListModel.ids.moduleApiId = this.idFromUrl;
        break;
      case "apiStep":
        this.headerListModel.ids.moduleApiStepId = this.idFromUrl;
        break;
      default:
    }

    let isStaticEditMode = super.checkEditMode(this.staticEditedRowIndex);
    let isTransformEditMode = super.checkEditMode(this.transformEditedRowIndex);
    let isSystemEditMode = super.checkEditMode(this.systemEditedRowIndex);

    if (isStaticEditMode || isTransformEditMode || isSystemEditMode) {
      super.getToastr().error(super.getLanguageManager().getError_ThereIsARecordInEditMode());
      return;
    }
    else {
      super.setIsLoading(true);
      this.problemDetailEdit = null;
      if (this.headerListModel.static == null)
        this.headerListModel.static = [];
      if (this.headerListModel.system == null)
        this.headerListModel.system = [];

      this.moduleManager.updateModuleHeaderList(this.headerListModel)
        .subscribe((response) => {
          super.setIsLoading(false);
          this.getHeaderList();
          super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        }, (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
  }

  //gotoEditMode(header: BaseHeaderModel) {
  //  let foundRow = null;
  //  this.resetEditModeList();
  //  if (this.headerType == this.headerTypeInstance.staticHeader) {
  //    foundRow = this.findRow(header.uniqueRowId);
  //    this.staticHeaderEditModel = cloneObject(foundRow);
  //    header.isEditMode = true;
  //  }
  //  if (this.headerType == this.headerTypeInstance.systemHeader) {
  //    foundRow = this.findRow(header.uniqueRowId);
  //    this.systemHeaderEditModel = cloneObject(foundRow);
  //    header.isEditMode = true;
  //  }
  //  if (this.headerType == this.headerTypeInstance.transformHeader) {
  //    foundRow = this.findRow(header.uniqueRowId);
  //    this.transformHeaderEditModel = cloneObject(foundRow);
  //    header.isEditMode = true;
  //  }
  //}

  //findRow(rowId: string) {

  //  if (this.headerType == this.headerTypeInstance.staticHeader) {

  //    for (let i = 0; i < this.headerListModel.static.length; i++)
  //      if (rowId === this.headerListModel.static[i].uniqueRowId)
  //        return this.headerListModel.static[i];
  //  }

  //  else if (this.headerType == this.headerTypeInstance.systemHeader) {

  //    for (let i = 0; i < this.headerListModel.system.length; i++)
  //      if (rowId === this.headerListModel.system[i].uniqueRowId)
  //        return this.headerListModel.system[i];
  //  }

  //  else if (this.headerType == this.headerTypeInstance.transformHeader) {

  //    for (let i = 0; i < this.headerListModel.transform.length; i++)
  //      if (rowId === this.headerListModel.transform[i].uniqueRowId)
  //        return this.headerListModel.transform[i];
  //  }
  //}

  //public resetEditModeList() {
  //  super.resetEditModeForList(this.headerListModel.static);
  //  super.resetEditModeForList(this.headerListModel.system);
  //  super.resetEditModeForList(this.headerListModel.transform);
  //}

  public getSystemHeaderName(systemHeaderId): string {
    return SystemHeaderEnum.getSystemHeaderNameById(systemHeaderId);
  }

  //KendoGridHandlers

  createFormGroup = staticDataItem =>
    new FormGroup({
      'Id': new FormControl(staticDataItem.id),
      //'rowNumber': new FormControl(staticDataItem.rowNumber),
      'outgoingName': new FormControl(staticDataItem.outgoingName, Validators.required),
      'value': new FormControl(staticDataItem.value, Validators.required)
    });

  private staticState: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private transformState: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private systemState: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  //StaticGrid
  private loadStaticItems(): void {
    this.problemDetailEdit = null;
    this.staticDataStateChange(this.staticState);
  }
  private staticEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.staticEditedRowIndex);
    if (!isEditMode) {
      this.closeStaticCurrentRow(sender);
      this.staticFormGroup = this.createFormGroup(dataItem);
      this.staticEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.staticFormGroup);
      this.staticGrid = sender;
    }
  }
  private staticCancelHandler({ sender, rowIndex }) {
    this.closeStaticCurrentRow(sender);
  }
  private staticSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.outgoingName != "") && (dataItem.value != "");
    if (isFormValid) {
      if (dataItem.id)
        dataItem.entityStatus = EntityStatusEnum.Update;
      updateListItem(this.staticHeaderlist, dataItem, dataItem.uniqueRowId);
      this.closeStaticCurrentRow(sender);
    }
  }
  private staticRemoveHandler({ dataItem, rowIndex }): void {
    if (dataItem.id)
      this.staticHeaderlist.find(x => x.id === dataItem.id).entityStatus = EntityStatusEnum.Delete;
    //dataItem.entityStatus = EntityStatusEnum.Delete;
    else
      this.staticHeaderlist.splice(rowIndex, 1);
    this.loadStaticItems();
  }
  private closeStaticCurrentRow(sender) {
    if (this.staticEditedRowIndex >= 0) {
      sender.closeRow(this.staticEditedRowIndex);
      this.staticEditedRowIndex = undefined;
      this.staticFormGroup = undefined;
      this.loadStaticItems();
    }
  }


  //TransformGrid
  private closeTransformCurrentRow(sender) {
    if (this.transformEditedRowIndex >= 0) {
      sender.closeRow(this.transformEditedRowIndex);
      this.transformEditedRowIndex = undefined;
      this.transformFormGroup = undefined;
      this.loadTransformItems();
    }
  }
  private loadTransformItems(): void {
    this.problemDetailEdit = null;
    this.transformDataStateChange(this.transformState);
  }
  private transformEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.transformEditedRowIndex);
    if (!isEditMode) {
      this.closeTransformCurrentRow(sender);
      this.transformFormGroup = this.createFormGroup(dataItem);
      this.transformEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.staticFormGroup);
      this.transformGrid = sender;
    }
  }
  private transformCancelHandler({ sender, rowIndex }) {
    this.closeTransformCurrentRow(sender);
  }
  private transformSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.outgoingName != "") && (dataItem.incomingName != "");
    if (isFormValid) {
      if (dataItem.id)
        dataItem.entityStatus = EntityStatusEnum.Update;
      updateListItem(this.transformHeaderlist, dataItem, dataItem.uniqueRowId);

      this.closeTransformCurrentRow(sender);
    }
  }
  private transformRemoveHandler({ dataItem, rowIndex }): void {
    if (dataItem.id)
      this.transformHeaderlist.find(x => x.id === dataItem.id).entityStatus = EntityStatusEnum.Delete;
    //dataItem.entityStatus = EntityStatusEnum.Delete;
    else
      this.transformHeaderlist.splice(rowIndex, 1);
    this.loadTransformItems();
  }


  private closeSystemCurrentRow(sender) {
    if (this.systemEditedRowIndex >= 0) {
      sender.closeRow(this.systemEditedRowIndex);
      this.systemEditedRowIndex = undefined;
      this.systemFormGroup = undefined;
      this.loadSystemItems();
    }
  }
  //SystemGrid
  private loadSystemItems(): void {
    this.problemDetailEdit = null;
    this.systemDataStateChange(this.systemState);
  }
  private systemEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.systemEditedRowIndex);
    if (!isEditMode) {
      this.closeSystemCurrentRow(sender);
      this.systemFormGroup = this.createFormGroup(dataItem);
      this.systemEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.staticFormGroup);
      this.systemGrid = sender;
    }
  }
  private systemCancelHandler({ sender, rowIndex }) {
    this.closeSystemCurrentRow(sender);
  }
  private systemSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.outgoingName != "");
    if (isFormValid) {
      if (dataItem.id)
        dataItem.entityStatus = EntityStatusEnum.Update;
      updateListItem(this.systemHeaderlist, dataItem, dataItem.uniqueRowId);
      this.closeSystemCurrentRow(sender);
    }
  }
  private systemRemoveHandler({ dataItem, rowIndex }): void {
    if (dataItem.id)
      this.systemHeaderlist.find(x => x.id === dataItem.id).entityStatus = EntityStatusEnum.Delete;
    //dataItem.entityStatus = EntityStatusEnum.Delete;
    else
      this.systemHeaderlist.splice(rowIndex, 1);
    this.loadSystemItems();
  }

  private staticDataStateChange(state): void {

    this.staticState = state;
    let filterList = [];
    if (this.headerIOType == 1) {
      filterList = this.staticHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
      this.staticGridData = process(cloneObject(filterList), this.staticState) as any;
    }
  }

  private systemDataStateChange(state): void {
    this.systemState = state;
    let filterList = [];
    if (this.headerIOType == 1) {
      filterList = this.systemHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
      this.systemGridData = process(cloneObject(filterList), this.systemState) as any;
    }
  }

  private transformDataStateChange(state): void {
    this.transformState = state;
    let filterList = [];
    filterList = this.transformHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
    this.transformGridData = process(cloneObject(filterList), this.transformState) as any;
  }


  //private dataStateChange(state): void {//, type): void {
  //  this.state = state;
  //  let filterList = [];
  //  let type1 = this.headerType;
  //  if (type1 == 0) {//this.headerTypeInstance.staticHeader) {// 'static') {
  //    filterList = this.staticHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
  //    this.staticGridData = process(filterList, this.state) as any;
  //  }

  //  else if (type1 == 1) {//this.headerTypeInstance.systemHeader){// 'system') {
  //    filterList = this.systemHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
  //    this.systemGridData = process(filterList, this.state) as any;
  //  }
  //  else {
  //    filterList = this.transformHeaderlist.filter(item => item.entityStatus != EntityStatusEnum.Delete);
  //    this.transformGridData = process(filterList, this.state) as any;
  //  }
  //}

  /////////////////////
}

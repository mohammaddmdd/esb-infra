import { Component, OnInit, OnDestroy } from "@angular/core";
import { Subscription } from "rxjs";
import { Params, ActivatedRoute } from "@angular/router";
import { SubscriptionManagement } from "../subscription.management";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { TranslateService } from "@ngx-translate/core";
import { EnumModel } from "../../../../shared/models/enum.model";
import { BaseComponent } from "../../../../shared/base.component";
import { SubscriptionApiRuleViewModel } from "../../../../shared/models/subscription/apiRule/subscriptionApiRuleView.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SubscriptionApiMasterInfoModel } from "../../../../shared/models/subscription/apiRule/subscriptionApiMasterInfo.model";
import { PeriodTypeEnum } from "../../../../shared/models/enum/periodType.enum";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { handleException, validateForm, updateListItem, cloneObject, isListEmpty, isNullOrUndefined, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { ConstItem } from "../../../../shared/common/constItems";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SubscriptionAndModuleApiViewModel } from "../../../../shared/models/subscription/api/subscriptionAndModuleApiView.model";
import { forEach } from "@angular/router/src/utils/collection";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-subscriptionGroupRules',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './subscriptionGroupRules.component.html'
})
export class SubscriptionGroupRulesComponent extends BaseComponent implements OnInit, OnDestroy {

  public componentName: string = "SubscriptionGroupRules";

  public subscription: Subscription;
  public subscriptionIdFromUrl: number;
  public list: SubscriptionApiRuleViewModel[] = [];
  public apiList: SubscriptionAndModuleApiViewModel[];
  public periodTypeList: EnumModel[];
  public itemForEdit: SubscriptionApiRuleViewModel;
  public itemForAdd: SubscriptionApiRuleViewModel = new SubscriptionApiRuleViewModel(false);
  public isOverride: boolean = false;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;

  public problemDetail: ProblemDetail;
  public subscriptionApiMasterInfoModel: SubscriptionApiMasterInfoModel;
  private grid;
  public kendoConsts: KendoConsts = new KendoConsts();

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedService: SharedDataService, private subscriptionManager: SubscriptionManagement, private route: ActivatedRoute,
    private toasterPara: ToastrService, private translateServiceParameter: LanguageManagerService) {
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
        this.subscriptionIdFromUrl = param['id'];
        this.periodTypeList = PeriodTypeEnum.getList();
        this.getApiIds();
        //this.getViewDataAndSubscriptionRules(this.subscriptionIdFromUrl);
      });

  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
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
    if (actions.indexOf("UpdateSubscriptionGroupRules") > -1) {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  public subscriptionApiRules(id: number): any {
    return this.list.find(x => x.id === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'callsCount': new FormControl(dataItem.callsCount, Validators.required),
      'periodType': new FormControl(dataItem.periodType),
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
    this.problemDetail = null;
    this.dataStateChange(this.state);
  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }

  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid: boolean = validateForm(null); //form
    if (isFormValid) {
      if (dataItem.id)
        dataItem.entityStatus = EntityStatusEnum.Update;
      dataItem.callsCountText = this.getCallsCountName(dataItem.callsCount);
      dataItem.periodTypeText = this.getPeriodTypeName(dataItem.periodType);
      updateListItem(this.list, dataItem, dataItem.uniqueRowId);
      this.closeCurrentRow(sender);
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      let subscriptionApiRules = this.subscriptionApiRules(dataItem.id)
      this.onDelete(subscriptionApiRules, rowIndex);
      this.loadItems();
    }
  }

  private closeEditor(grid, rowIndex = this.editedRowIndex) {
    grid.closeRow(rowIndex);
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.state.take = event.take;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    let filterlist = this.list.filter(item => item.entityStatus != EntityStatusEnum.Delete);
    //this.gridData = process(this.clientList, this.state) as any;
    this.gridData = process(cloneObject(filterlist), this.state) as any;

  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      this.loadItems();
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////


  //public getViewDataAndSubscriptionRules(subscriptionApiId: number) {
  //  super.setIsLoading(true);
  //  this.subscriptionManager.getSubscriptionApiMasterInfo(subscriptionApiId).subscribe(
  //    (response) => {
  //      this.subscriptionApiMasterInfoModel = response;
  //      this.getSubscriptionRules(subscriptionApiId);
  //      super.setIsLoading(false);
  //    },
  //    (error) => {
  //      handleException(error, super.getToastr());
  //      super.setIsLoading(false);
  //    }
  //  );
  //}

  //getSubscriptionRules(apiId: number) {
  //  super.setIsLoading(true);
  //  this.subscriptionManager.getSubscriptionApiRuleList(this.subscriptionIdFromUrl).subscribe(
  //    (response) => {
  //      this.list = response;
  //      this.loadItems();
  //      super.setIsLoading(false);
  //    },
  //    (error) => {
  //      handleException(error, super.getToastr());
  //      super.setIsLoading(false);
  //    }
  //  );
  //}

  getApiIds() {
    this.setIsLoading(true);
    this.subscriptionManager.getSubscriptionApiList(this.subscriptionIdFromUrl)
      .subscribe((response) => {
        this.apiList = response;
        this.setIsLoading(false);
      },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          this.setIsLoading(false);
        });
  }

  saveAll() {
    if (this.list.length == 0) {
      super.getToastr().error("هیچ محدودیت دسترسی تعریف نشده است.", "");
      return
    }

    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.setIsLoading(true);
      this.subscriptionManager.updateSubscriptionGroupRules(this.subscriptionIdFromUrl, this.list, this.isOverride)
        .subscribe((response) => {
          super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
          this.setIsLoading(false);
        },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            this.setIsLoading(false);
          });
    }
  }


  //onEditSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    if (this.itemForEdit.id)
  //      this.itemForEdit.entityStatus = EntityStatusEnum.Update;
  //    updateListItem(this.list, this.itemForEdit, this.itemForEdit.uniqueRowId);
  //  }
  //}

  onAddSubmit(form: NgForm) {
    let isValidList = this.validateList(this.itemForAdd);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      if (!isValidList) {
        super.getToastr().error("امکان اضافه کردن محدوده زمانی تکراری وجود ندارد.");
        return;
      }
      else {
        let isFormValid: boolean = validateForm(form);
        if (isFormValid) {
          this.itemForAdd.entityStatus = EntityStatusEnum.Add;
          let copy = cloneObject(this.itemForAdd);
          copy.callsCountText = this.getCallsCountName(copy.callsCount);
          copy.periodTypeText = this.getPeriodTypeName(copy.periodType);
          super.pushAndOrderInList(this.list, copy);
          this.loadItems();
          form.reset();
          this.itemForAdd = new SubscriptionApiRuleViewModel(false);
        }
      }
    }
  }

  public validateList(addModel: SubscriptionApiRuleViewModel): boolean {
    if (!isListEmpty(this.list)) {
      for (let i = 0; i < this.list.length; i++) {
        if (this.list[i].periodType == addModel.periodType && this.list[i].entityStatus != EntityStatusEnum.Delete)
          return false;
      }
      return true;
    }
    return true;
  }

  //gotoEditMode(model) {
  //  this.resetProblemDetails();
  //  super.resetEditModeForList(this.list);
  //  this.itemForEdit = cloneObject(model);
  //  model.isEditMode = true;
  //}

  //onCancelEdit(model) {
  //  this.resetProblemDetails();
  //  model.isEditMode = false;
  //}

  onDelete(model, index: number) {
    if (model.id)
      model.entityStatus = EntityStatusEnum.Delete;
    else
      this.list.splice(index, 1);
  }

  resetProblemDetails() {
    this.problemDetail = null;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.list);
      if (this.grid) {
        this.closeCurrentRow(this.grid);
      }
    }
  }

  getPeriodTypeName(periodTypeId: number) {
    return PeriodTypeEnum.getItemNameById(periodTypeId);
  }

  onUnlimitedChanged(itemForAdd: SubscriptionApiRuleViewModel) {
    if (itemForAdd.isUnlimited)
      itemForAdd.callsCount = null;
  }

  getCallsCountName(callsCount?: number) {
    if (isNullOrUndefined(callsCount))
      return 'نامحدود';
    else
      return callsCount;
  }
}

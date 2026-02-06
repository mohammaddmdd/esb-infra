import { Component, OnInit, OnDestroy } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { SubscriptionManagement } from "../subscription.management";
import { Subscription, Subject } from "rxjs";
import { Params, ActivatedRoute } from "@angular/router";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { TranslateService } from "@ngx-translate/core";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { ConstItem } from "../../../../shared/common/constItems";
import { SubscriptionModel } from "../../../../shared/models/subscription/subscription.model";
import { BaseComponent } from "../../../../shared/base.component";
import { SubscriptionIpLimitatinViewModel } from "../../../../shared/models/subscription/ipLimitation/subscriptionIpLimitatinView.model";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { handleException, validateForm, cloneObject, updateListItem, isNullOrWhiteSpace, saveState, setState } from "../../../../shared/common/utility";
import { State, process } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-subscriptionIpLimitation',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: 'subscriptionIpLimitation.component.html'
})
export class SubscriptionIpLimitationComponent extends BaseComponent implements OnInit, OnDestroy {

  public componentName: string = "SubscriptionIpLimitation"; 
  public subscriptionIdFromUrl: number;
  public subscription: Subscription;
  public subscriptionModel: SubscriptionModel = new SubscriptionModel();
  public notifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public list: SubscriptionIpLimitatinViewModel[] = [];
  public addModel: SubscriptionIpLimitatinViewModel = new SubscriptionIpLimitatinViewModel();
  public editModel: SubscriptionIpLimitatinViewModel = new SubscriptionIpLimitatinViewModel();
  public problemDetailEdit: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();
  public gridData: any[];
  private formGroup: FormGroup;
  private editedRowIndex: number;
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  //private ipPattern = '^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$|^(([a-zA-Z]|[a-zA-Z][a-zA-Z0-9\-]*[a-zA-Z0-9])\.)*([A-Za-z]|[A-Za-z][A-Za-z0-9\-]*[A-Za-z0-9])$|^\s*((([0-9A-Fa-f]{1,4}:){7}([0-9A-Fa-f]{1,4}|:))|(([0-9A-Fa-f]{1,4}:){6}(:[0-9A-Fa-f]{1,4}|((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){5}(((:[0-9A-Fa-f]{1,4}){1,2})|:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3})|:))|(([0-9A-Fa-f]{1,4}:){4}(((:[0-9A-Fa-f]{1,4}){1,3})|((:[0-9A-Fa-f]{1,4})?:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){3}(((:[0-9A-Fa-f]{1,4}){1,4})|((:[0-9A-Fa-f]{1,4}){0,2}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){2}(((:[0-9A-Fa-f]{1,4}){1,5})|((:[0-9A-Fa-f]{1,4}){0,3}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(([0-9A-Fa-f]{1,4}:){1}(((:[0-9A-Fa-f]{1,4}){1,6})|((:[0-9A-Fa-f]{1,4}){0,4}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:))|(:(((:[0-9A-Fa-f]{1,4}){1,7})|((:[0-9A-Fa-f]{1,4}){0,5}:((25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)(\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)){3}))|:)))(%.+)?\s*$'
  private ipPattern = '^(([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])\.){3}([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])$';
  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedService: SharedDataService,private subscriptionManager: SubscriptionManagement, private route: ActivatedRoute,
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
        this.getSubscriptionAndIpLimitationList(this.subscriptionIdFromUrl);
      });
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
    if (actions.indexOf("UpdateIpLimitations") > -1) {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public getSubscriptionAndIpLimitationList(subscriptionId: number) {
    super.setIsLoading(true);
    this.notifier.subscribe((event) => {
      if (event.isSuccess) {
        this.subscriptionModel = event.data;
        this.getIpLimitationList(subscriptionId);
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, this.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  public getIpLimitationList(subscriptionId: number) {
    super.setIsLoading(true);
    this.subscriptionManager.getSubscriptionIpLimitationList(subscriptionId).subscribe(
      (response) => {
        this.list = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  public onAddSubmit(addForm: NgForm) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    let isFromValid: boolean = validateForm(addForm);
    if (isFromValid && !isEditMode) { 
      this.addModel.entityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.addModel);
      super.pushAndOrderInList(this.list, copy);
      this.loadItems();
      addForm.reset();
      this.addModel = new SubscriptionIpLimitatinViewModel();
    }
  }

  //public onUpdateSubmit(editForm: NgForm) {
  //  let isFromValid: boolean = validateForm(editForm);
  //  if (isFromValid) {
  //    if (this.editModel.id)
  //      this.editModel.entityStatus = EntityStatusEnum.Update;

  //    updateListItem(this.list, this.editModel, this.editModel.uniqueRowId);

  //  }
  //}


  //public onEidtIpChange(item: SubscriptionIpLimitatinViewModel) {
  //  this.changeState(EntityStatusEnum.Update, item);
  //}

  //changeState(newState: EntityStatusEnum, item: SubscriptionIpLimitatinViewModel) {
  //  if (item.entityStatus != EntityStatusEnum.Add && newState == EntityStatusEnum.Update)
  //    item.entityStatus = newState;
  //}

  //public onDelete(item: SubscriptionIpLimitatinViewModel, i) {
  //  if (item.subscriptionIpLimitationId)
  //    item.entityStatus = EntityStatusEnum.Delete;
  //  else
  //    this.list.splice(i, 1);
  //}

  //public cancelEdit(item: SubscriptionIpLimitatinViewModel) {
  //  item.isEditMode = false;
  //  this.editModel = new SubscriptionIpLimitatinViewModel();
  //}

  //public goToEditMode(item: SubscriptionIpLimitatinViewModel) {
  //  super.resetEditModeForList(this.list);
  //  this.editModel = cloneObject(item);
  //  item.isEditMode = true;
  //}

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.list);
      if (this.grid)
        this.closeCurrentRow(this.grid);
    }
  }

  public saveAll() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      super.setIsLoading(true);
      this.problemDetailEdit = null;
      this.subscriptionManager.updateSubscriptionIpLimitationList(this.subscriptionIdFromUrl, this.list).subscribe(
        (response) => {
          this.getIpLimitationList(this.subscriptionIdFromUrl);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
    }
  }

  //KendoGridHandlers
  public subscriptionIpLimitatin(id: number): any {
    return this.list.find(x => x.subscriptionIpLimitationId === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'Id': new FormControl(dataItem.subscriptionIpLimitationId),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'fromIpAddress': new FormControl(dataItem.fromIpAddress, Validators.required), 
      'toIpAddress': new FormControl(dataItem.toIpAddress, Validators.required)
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
    this.problemDetailEdit = null;
    this.dataStateChange(this.state);
  }

  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      this.editModel = dataItem;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.fromIpAddress != "") && (dataItem.toIpAddress != ""); //this.formGroup.valid;
    let regExp = new RegExp(this.ipPattern);
    isFormValid = isFormValid && (regExp.test(dataItem.fromIpAddress) && regExp.test(dataItem.toIpAddress));
    
    if (isFormValid) {
      if (dataItem.subscriptionIpLimitationId)
        dataItem.entityStatus = EntityStatusEnum.Update;
      updateListItem(this.list, dataItem, this.editModel.uniqueRowId);
      this.closeCurrentRow(sender);
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      if (dataItem.subscriptionIpLimitationId) {
        this.subscriptionIpLimitatin(dataItem.subscriptionIpLimitationId).entityStatus = EntityStatusEnum.Delete;
      }
      else
        this.list.splice(rowIndex, 1);
      this.loadItems();
    }
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    let filterList = this.list.filter(item => item.entityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(filterList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.editModel = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  /////////////////////
}

import { Component, OnInit, OnDestroy } from "@angular/core";
import { Subject, Subscription } from "rxjs";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SubscriptionManagement } from "../subscription.management";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { EnumValues } from "enum-values";
import { BaseComponent } from "../../../../shared/base.component";
import { SubscriptionModel } from "../../../../shared/models/subscription/subscription.model";
import { SubscriptionAndModuleApiViewModel } from "../../../../shared/models/subscription/api/subscriptionAndModuleApiView.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ConstItem } from "../../../../shared/common/constItems";
import { MethodTypeEnum } from "../../../../shared/models/enum/httpmethodtype.enum";
import { handleException, cloneObject, validateForm, updateListItem, isNullOrUndefined, setState, saveState, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { State, process } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";


@Component({
  selector: 'app-subscriptionApiseee',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './subscriptionApis.component.html'
})
export class SubscriptionApisComponent extends BaseComponent implements OnInit, OnDestroy {

  public componentName: string = "SubscriptionApis";
  public notifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public subscriptionIdFromUrl: number;
  public subscription: Subscription;
  public subscriptionModel: SubscriptionModel;
  public moduleApiList: SubscriptionAndModuleApiViewModel[] = [];
  public editModel: SubscriptionAndModuleApiViewModel;
  public problemDetailEdit: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();
  public isEnableAllChecked: boolean = false;
  public isSignAllToggle: boolean = false;
  public isEncryptResponseAllToggle: boolean = false;
  public isEncryptRequestAllToggle: boolean = false;
  public tempSubscriptionApiList: SubscriptionAndModuleApiViewModel[];
  public searchInput: string;
  private portPattern = '(6553[0-5]|655[0-2][0-9]\d|65[0-4](\d){2}|6[0-4](\d){3}|[1-5](\d){4}|[1-9](\d){0,3})';
  private userAccessList: UserAccess = new UserAccess();
  public HasUpdateAccess = false;
  public HasBrDetailAccess=false;

  private grid;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedDataService: SharedDataService, private subscriptionManager: SubscriptionManagement, private router: Router,
    private route: ActivatedRoute, private toasterParametr: ToastrService, private languageManagerParamtr: LanguageManagerService) {
    super(toasterParametr, languageManagerParamtr);
  }

  ngOnInit(): void {

    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.subscription = this.route.params
      .subscribe((param: Params) => {
        this.subscriptionIdFromUrl = param['id'];
        this.getSubscriptionAndApisList(this.subscriptionIdFromUrl);
      });
    setState(this);

  }


  ////////////////////////////////////////////////////////////////////////////////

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
      this.HasUpdateAccess = true;
      this.HasBrDetailAccess=true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateSubscriptionApis") > -1) {
      this.HasUpdateAccess = true;
    }
    if (actions.indexOf("GetBusinessRule") > -1) {
      this.HasBrDetailAccess = true;
    }
  }

  private moduleApi(id: number): any {
    return this.moduleApiList.find(x => x.id === id);
  }

  //CustomerViewModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'operationId': new FormControl(dataItem.operationId),
      //'registerDate': new FormControl(dataItem.registerDate),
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
    this.problemDetailEdit = null;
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

    this.editModel = dataItem;
    let validateform = true;
    if (!isNullOrWhiteSpace(dataItem.subscriptionApi.port)) {
      let regExp = new RegExp(this.portPattern);
      validateform = regExp.test(dataItem.subscriptionApi.port);
    }
    if (validateform) {
      updateListItem(this.moduleApiList, this.editModel, this.editModel.uniqueRowId);
      this.closeCurrentRow(sender);
    }

  }

  //private closeEditor(grid, rowIndex = this.editedRowIndex) {
  //  grid.closeRow(rowIndex);
  //  this.editedRowIndex = undefined;
  //  this.formGroup = undefined;
  //}

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    //let filteredModuleApiList = this.moduleApiList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(this.moduleApiList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////


  ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  private getSubscriptionAndApisList(subscriptionId: number) {
    super.setIsLoading(true);
    this.notifier.subscribe((event) => {
      if (event.isSuccess) {
        this.subscriptionModel = event.data;
        this.getSubscriptionApiList(subscriptionId);
        super.setIsLoading(false);
      }
      else {
        handleException(event.data, super.getToastr());
        super.setIsLoading(false);
      }
    });
  }

  private getSubscriptionApiList(subscriptionId: number) {
    super.setIsLoading(true);
    this.subscriptionManager.getSubscriptionApiList(subscriptionId).subscribe(
      (response) => {
        this.moduleApiList = response;
        this.moduleApiList.forEach(item => {
          item.moduleApi.methodTypeText = this.getHttpMethodTypeName(item.moduleApi.methodType);
        });

        this.loadItems();
        this.tempSubscriptionApiList = cloneObject(this.moduleApiList);
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }



  private onCheckedChange(api: SubscriptionAndModuleApiViewModel) {
    api.isChanged = true;
  }

  private hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.moduleApiList);
      if (this.grid)
        this.closeCurrentRow(this.grid);
    }
  }

  private gotoApiLimitationRule(api: SubscriptionAndModuleApiViewModel) {
    if (isNullOrUndefined(api.subscriptionApi.subscriptionApiId) || api.subscriptionApi.subscriptionApiId <= 0) {
      super.getToastr().error("امکان ثبت محدودیت برای سرویس غیرفعال وجود ندارد.");
      return;
    }
    else {
      this.router.navigate(['subscriptions/apis/' + api.subscriptionApi.subscriptionApiId + '/rules']);
    }
  }

  
  redirectToBrItem(model: SubscriptionAndModuleApiViewModel) {
    if (isNullOrUndefined(model.subscriptionApi.subscriptionApiId) || model.subscriptionApi.subscriptionApiId <= 0) {
      super.getToastr().error("امکان ثبت قانون برای سرویس غیرفعال وجود ندارد.");
      return;
    }
    else
    this.router.navigate(['/subscriptions/'+this.subscriptionIdFromUrl+'/subApis/' +model.subscriptionApi.subscriptionApiId+ '/businessRules' ]);    
  }

  private enableAll() {
    this.isEnableAllChecked = !this.isEnableAllChecked;
    this.moduleApiList.forEach(item => { this.onCheckedChange(item); item.subscriptionApi.isActive = this.isEnableAllChecked; });
    this.loadItems();
  }

  private signAllToggle() {
    this.isSignAllToggle = !this.isSignAllToggle;
    this.moduleApiList.forEach(item => { this.onCheckedChange(item); item.subscriptionApi.isResponseSignMandatory = this.isSignAllToggle; });
    this.loadItems();
  }

  private encryptResponseAllToggle() {
    this.isEncryptResponseAllToggle = !this.isEncryptResponseAllToggle;
    this.moduleApiList.forEach(item => { this.onCheckedChange(item); item.subscriptionApi.isResponseEncryptionMandatory = this.isEncryptResponseAllToggle; });
    this.loadItems();
  }

  private encryptRequestAllToggle() {
    this.isEncryptRequestAllToggle = !this.isEncryptRequestAllToggle;
    this.moduleApiList.forEach(item => { this.onCheckedChange(item); item.subscriptionApi.isRequestEncryptionMandatory = this.isEncryptRequestAllToggle; });
    this.loadItems();
  }

  public saveAll() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      super.setIsLoading(true);
      this.problemDetailEdit = null;
      this.subscriptionManager.updateSubscriptionApiList(this.subscriptionIdFromUrl, this.moduleApiList).subscribe(
        (response) => {
          this.getSubscriptionApiList(this.subscriptionIdFromUrl);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        }, (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
  }

  private getHttpMethodTypeName(methodType) {
    return EnumValues.getNameFromValue(MethodTypeEnum, methodType);
  }

  //public searchOnTable() {
  //  this.moduleApiList = [];
  //  for (let i = 0; i < this.tempSubscriptionApiList.length; i++) {
  //    let isFound: boolean = false;
  //    if (this.tempSubscriptionApiList[i].moduleApi.operationId.toString().toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempSubscriptionApiList[i].moduleApi.name.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.tempSubscriptionApiList[i].moduleApi.path.toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (this.getHttpMethodTypeName(this.tempSubscriptionApiList[i].moduleApi.methodType).toLowerCase().includes(this.searchInput.toLowerCase()))
  //      isFound = true;
  //    if (isFound) {
  //      this.moduleApiList.push(this.tempSubscriptionApiList[i]);
  //    }
  //  }
  //}


  //ToDo: Comment function

  //private cancelEdit(api: SubscriptionAndModuleApiViewModel) {
  //  super.resetEditModeForList(this.moduleApiList);
  //  api.isChanged = false;
  //  this.editModel = new SubscriptionAndModuleApiViewModel();
  //}

  //private gotoEditMode(api: SubscriptionAndModuleApiViewModel) {
  //  super.resetEditModeForList(this.moduleApiList);
  //  this.editModel = cloneObject(api);
  //  api.isEditMode = true;
  //}

  //private onSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    updateListItem(this.moduleApiList, this.editModel, this.editModel.uniqueRowId);
  //  }
  //}

}

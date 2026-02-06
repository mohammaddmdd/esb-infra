import { Component } from "@angular/core";
import { Subscription, Subject } from "rxjs";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SubscriptionManagement } from "../subscription.management";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { BaseComponent } from "../../../../shared/base.component";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { SubscriptionModuleEndpointViewModel } from "../../../../shared/models/subscription/subscriptionEndpoint/subscriptionModuleEndpointView.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { handleException, cloneObject, validateForm, updateListItem } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-subscriptionEndpoint',
  templateUrl: './subcriptionEndpoints.component.html'
})

export class SubcriptionEndpointsComponent extends BaseComponent {
  public componentName: string = "SubcriptionEndpoints";
  public notifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public subscriptionIdFromUrl: number;
  public subscription: Subscription;
  public subscriptionModuleEndpointList: SubscriptionModuleEndpointViewModel[] = [];
  public editModel: SubscriptionModuleEndpointViewModel;
  public kendoConsts: KendoConsts = new KendoConsts();
  private userAccessList: UserAccess = new UserAccess();
  public HasUpdateAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private sharedDataService: SharedDataService, private subscriptionManager: SubscriptionManagement, private router: Router, private route: ActivatedRoute, private toasterPara: ToastrService, private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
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
        this.getSubscriptionAndEndpointList(this.subscriptionIdFromUrl);
      });

  }


  ngOnDestroy(): void {
    this.subscription.unsubscribe();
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
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateSubscriptionEndpoints") > -1) {
      this.HasUpdateAccess = true;
    }
  }
  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  public getSubscriptionAndEndpointList(subscriptionId: number) {
    super.setIsLoading(true);
    this.subscriptionManager.getSubscriptionEndpoint(subscriptionId).subscribe(
      (response) => {
        this.subscriptionModuleEndpointList = response;
        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  //public gotoEditMode(endpoint: SubscriptionModuleEndpointViewModel) {
  //  super.resetEditModeForList(this.subscriptionModuleEndpointList);
  //  this.editModel = cloneObject(endpoint);
  //  endpoint.isEditMode = true;
  //}

  //public cancelEdit(endpoint: SubscriptionModuleEndpointViewModel) {
  //  super.resetEditModeForList(this.subscriptionModuleEndpointList);
  //  endpoint.isChanged = false;
  //  this.editModel = new SubscriptionModuleEndpointViewModel();
  //}

  //public onSubscriptEndpointEditSubmit(form: NgForm) {
  //  let isFormValid: boolean = validateForm(form);
  //  if (isFormValid) {
  //    updateListItem(this.subscriptionModuleEndpointList, this.editModel, this.editModel.uniqueRowId);
  //  }
  //}

  //public validateEditModeItemInList(list: any[]) {
  //  if (this.hasAnyEditModeItemInList(list)) {
  //    this.getToastr().error(this.getLanguageManager().getError_ThereIsARecordInEditMode());
  //    return false;
  //  }
  //  return true;
  //}

  public saveAll() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      super.setIsLoading(true);
      this.subscriptionManager.updateSubscriptionModuleEndpoint(this.subscriptionIdFromUrl, this.subscriptionModuleEndpointList).subscribe(
        (response) => {
          this.getSubscriptionAndEndpointList(this.subscriptionIdFromUrl);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        }, (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
  }

  public onCheckedChange(endpoint: SubscriptionModuleEndpointViewModel) {
    endpoint.isChanged = true;

  }

  //KendoGridHandlers
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.subscriptionEndpoint.subscriptionEndpointId),
      'isActive': new FormControl(dataItem.subscriptionEndpoint)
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
    this.dataStateChange(this.state);
  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    updateListItem(this.subscriptionModuleEndpointList, dataItem, dataItem.uniqueRowId);
    this.closeCurrentRow(sender);
  }


  public dataStateChange(state): void {
    this.state = state;
    this.gridData = process(cloneObject(this.subscriptionModuleEndpointList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

}

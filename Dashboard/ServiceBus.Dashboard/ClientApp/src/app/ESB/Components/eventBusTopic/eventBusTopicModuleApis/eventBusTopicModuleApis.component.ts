import { Component, OnInit, ChangeDetectorRef, AfterContentChecked } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, generateRowNumber, handleException, saveState, setState, sortByIdDescending, validateForm } from "../../../../shared/common/utility";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { ModuleManagment } from "../../modules/module.management";
import { ApiService } from "../../modules/modulesApi/api.service";
import { Subscription, Observable } from "rxjs";
import { AutoCompleteComponent } from "@progress/kendo-angular-dropdowns";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { EventBusTopicModel } from "../../../../shared/models/eventBusTopic/eventBusTopic.model";
import { EventBusTopicManagement } from "../eventBusTopic.management";
import { MediatorViewModel } from "../../../../shared/models/mediator/mediatorView.model";
import { MediatorTypeEnum } from "../../../../shared/models/enum/mediatorType.enum";
import { MediatorManagment } from "../../mediators/mediator.management";
import { EventBusTopicModuleApiViewModel } from "../../../../shared/models/eventBusTopicModuleApi/eventBusTopicModuleApiView.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { AcknowledgementStrategyEnum } from "../../../../shared/models/enum/acknowledgementStrategy.enum";
import { ProcessStrategyEnum } from "../../../../shared/models/enum/processStrategy.enum";

@Component({
  selector: 'app-eventBusTopicModuleApis',
  templateUrl: './eventBusTopicModuleApis.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class EventBusTopicModuleApisComponent extends BaseComponent implements OnInit, AfterContentChecked {

  public componentName: string = "EventBusTopicModuleApis";
  public eventBusTopicModuleApisList: EventBusTopicModuleApiViewModel[];
  public confirmationMessage: string;
  public displayDeleteConfirmationBox: boolean;
  public eventBusTopicModuleApisIdForDelete: number;
  public problemDetailEventBusTopicModuleApis: ProblemDetail;
  public problemDetailEditEventBusTopicModuleApis: ProblemDetail;
  public addeventBusTopicModuleApisModel: EventBusTopicModuleApiViewModel = new EventBusTopicModuleApiViewModel();
  public eventBusTopicModuleApisModelForEdit: EventBusTopicModuleApiViewModel;
  public eventBusTopicIdFromUrl: string = "";
  public eventBusTopicRouteSubscription: Subscription;
  public eventBusTopicModel: EventBusTopicModel = new EventBusTopicModel();
  public acknowledgementStrategyList: EnumModel[];
  public processStrategyList: EnumModel[];


  public kendoConsts: KendoConsts = new KendoConsts();

  public resultModuleApikendoConsts: KendoConsts = new KendoConsts();
  public getIsComponentDirty(): boolean {
    return false;
  }
  public checkboxOnly = false;
  public moduleApiList: ApiWithState[];
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasDeleteAccess = false;
  public HasUpdateAccess = false;

  public problemDetail: ProblemDetail;

  ///Mediator///
  public mediatorList: MediatorViewModel[]
  public mediatorListFiltered: MediatorViewModel[]
  public mediatorSelected: MediatorViewModel;
  //

  ///ModuleApi///
  public moduleApiListFiltered: ApiWithState[]
  public moduleApiSelected: ApiWithState;
  //

  private grid;

  constructor(
    private moduleManager: ModuleManagment,
    private route: ActivatedRoute,
    private apiService: ApiService,
    private eventBusTopicManager: EventBusTopicManagement, private router: Router, private toasterPara: ToastrService,
    private sharedDataService: SharedDataService, private translateServiceParameter: LanguageManagerService,
    private mediatorManagment: MediatorManagment,
    private changeDetector: ChangeDetectorRef) {
    super(toasterPara, translateServiceParameter);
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
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddEventBusTopicModuleApi") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("DeleteEventBusTopicModuleApi") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("UpdateEventBusTopicModuleApi") > -1)
      this.HasUpdateAccess = true;
  }

  public eventBusTopicModuleApis(id: number): any {
    return this.eventBusTopicModuleApisList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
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


  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    var subs = formGroup.value;
    this.problemDetailEditEventBusTopicModuleApis = null;
    super.setIsLoading(true);
    this.eventBusTopicManager.updateEventBusTopicModuleApi(dataItem)
      .subscribe(
        (response) => {
          this.getEventBusTopicModuleApisList(this.eventBusTopicIdFromUrl);
          super.getToastr().success("عملیات ویرایش رویداد با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditEventBusTopicModuleApis = handleException(error, super.getToastr());
          if (this.problemDetailEditEventBusTopicModuleApis == null)
            this.closeCurrentRow(sender);

          super.setIsLoading(false);
        }
      );
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = new FormGroup({
        'id': new FormControl(dataItem.id),
      });
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);

  }


  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف  ' + dataItem.operationId + ' ' + dataItem.mediatorName +' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.eventBusTopicModuleApisIdForDelete = dataItem.id;
    }
  }


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.eventBusTopicModuleApisList), this.state) as any;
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
    this.eventBusTopicRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.eventBusTopicModuleApisList = null;
        this.getMediatorList();
        this.eventBusTopicIdFromUrl = param['id'];
        this.getEventBusTopicById(this.eventBusTopicIdFromUrl);
        this.getModuleApiList();
        this.acknowledgementStrategyList = AcknowledgementStrategyEnum.getAcknowledgementStrategyList();
        this.processStrategyList = ProcessStrategyEnum.getProcessStrategyList();
      });

  }



  deleteEventBusTopicModuleApis(eventBusTopicModuleApisId: number) {
    super.setIsLoading(true);
    this.eventBusTopicManager.deleteEventBusTopicModuleApi(eventBusTopicModuleApisId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getEventBusTopicModuleApisList(this.eventBusTopicIdFromUrl);

      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }


  saveEventBusTopicModuleApi(form: NgForm) {

    this.addeventBusTopicModuleApisModel.eventBusTopicId = this.eventBusTopicIdFromUrl;

    if (!this.moduleApiSelected || !this.moduleApiSelected.id) {
      super.getToastr().error("انتخاب سرویس الزامی‌ است", "");
      return;
    }
    else
      this.addeventBusTopicModuleApisModel.moduleApiId = this.moduleApiSelected.id;


    if (!this.mediatorSelected || !this.mediatorSelected.guid) {
      //  super.getToastr().error("انتخاب مدیاتور الزامی‌ است", "");
      //  super.setIsLoading(false);
      //  return;
    }
    else
      this.addeventBusTopicModuleApisModel.wrapperMediatorId = this.mediatorSelected.guid;


    this.eventBusTopicManager.insertEventBusTopicModuleApi(this.addeventBusTopicModuleApisModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          form.reset();
          this.addeventBusTopicModuleApisModel = new EventBusTopicModuleApiViewModel();
          this.getEventBusTopicModuleApisList(this.eventBusTopicIdFromUrl);
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailEventBusTopicModuleApis = handleException(error, super.getToastr());
        }
      );
  }

  onEventBusTopicModuleApisSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveEventBusTopicModuleApi(form);
    }
  }

  onNoConfirmClicked() {
    this.eventBusTopicModuleApisIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteEventBusTopicModuleApis(this.eventBusTopicModuleApisIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.subscriptionList);
      //this.closeCurrentRow(this.grid);
      this.onNoConfirmClicked();
      this.resetProblemDetails();
    }
  }

  resetProblemDetails() {
    this.problemDetailEventBusTopicModuleApis = null;
    this.problemDetailEditEventBusTopicModuleApis = null;
  }


  /////////
  getModuleApiList() {
    super.setIsLoading(true);
    this.apiService.getModuleApiList().subscribe(
      (response) => {
        this.moduleApiList = response;
        this.moduleApiList.forEach(item => {
          item.moduleNameAndApiNameAndOperationId =  item.moduleName + "_" + item.name + "_" + item.operationId;
        });

        this.moduleApiListFiltered = this.moduleApiList;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      });
  }

  getEventBusTopicById(eventBusTopicId: string) {
    super.setIsLoading(true);
    this.eventBusTopicManager.getEventBusTopic(eventBusTopicId).subscribe(
      (response) => {
        this.eventBusTopicModel = response;
        this.getEventBusTopicModuleApisList(eventBusTopicId);
        //this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getEventBusTopicModuleApisList(eventBusTopicId: string) {
    super.setIsLoading(true);
    this.eventBusTopicManager.getEventBusTopicModuleApisList(eventBusTopicId).subscribe(
      (response) => {
        this.eventBusTopicModuleApisList = response;
        this.eventBusTopicModuleApisList.forEach(item => {
          item.acknowledgementStrategyText = AcknowledgementStrategyEnum.getAcknowledgementStrategyNameById(item.acknowledgementStrategy as number);
          item.processStrategyText = ProcessStrategyEnum.getProcessStrategyNameById(item.processStrategy as number);
        });

        this.loadItems();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getMediatorList() {
    super.setIsLoading(true);
    this.mediatorManagment.getMediatorWithMediatorTypeList(MediatorTypeEnum.EventBusTopic).subscribe(
      (response) => {
        this.mediatorList = null;
        this.mediatorList = response;
        this.mediatorList.forEach(item => {
          item.nameAndNameSpaceText = item.name + "_" + item.nameSpace;
        });

        this.mediatorListFiltered = this.mediatorList;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  handleMediatorFilter(value) {
    this.mediatorListFiltered = this.mediatorList.filter((s) => s.nameAndNameSpaceText.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleModuleApiFilter(value) {
    this.moduleApiListFiltered = this.moduleApiList.filter((s) => s.moduleNameAndApiNameAndOperationId.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }


  //////////////////////////////////////

  ngAfterContentChecked(): void {
    this.changeDetector.detectChanges();
  }

}


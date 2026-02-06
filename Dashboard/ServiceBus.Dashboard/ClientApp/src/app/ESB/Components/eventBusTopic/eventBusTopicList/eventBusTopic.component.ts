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
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { EventBusTopicViewModel } from "../../../../shared/models/eventBusTopic/eventBusTopicView.model";
import { EventBusTopicManagement } from "../eventBusTopic.management";

@Component({
  selector: 'app-eventBusTopic',
  templateUrl: './eventBusTopic.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class EventBusTopicComponent extends BaseComponent implements OnInit {
  
  public componentName: string = "EventBusTopic";
  public eventBusTopicList: EventBusTopicViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public eventBusTopicIdForDelete: number;
  public problemDetailEventBusTopic: ProblemDetail;
  public problemDetailEditEventBusTopic: ProblemDetail;
  public addEventBusTopicModel: EventBusTopicViewModel = new EventBusTopicViewModel();
  public kendoConsts: KendoConsts = new KendoConsts();
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasEventBusTopicDetailAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor( 
    private eventBusTopicManager: EventBusTopicManagement,
    private router: Router,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    private translateServiceParameter: LanguageManagerService) {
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
      this.HasEventBusTopicDetailAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateEventBusTopic") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateEventBusTopic") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteEventBusTopic") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("GetEventBusTopicModuleApis") > -1)
      this.HasEventBusTopicDetailAccess = true;
  }

  public eventBusTopic(id: number): any {
    return this.eventBusTopicList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'name': new FormControl(dataItem.name),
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
        'name': new FormControl(dataItem.name),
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
    this.problemDetailEditEventBusTopic = null;
    super.setIsLoading(true);
    this.eventBusTopicManager.updateEventBusTopic(dataItem)
      .subscribe(
        (response) => {
          this.getEventBusTopicList();
          super.getToastr().success("عملیات ویرایش رویداد با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditEventBusTopic = handleException(error, super.getToastr());
          if (this.problemDetailEditEventBusTopic == null)
            this.closeCurrentRow(sender);

          super.setIsLoading(false);
        }
      );
   
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف  ' + dataItem.name + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.eventBusTopicIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.eventBusTopicList), this.state) as any;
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

  ngOnInit() {

    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.eventBusTopicList = null;
    this.displayDeleteConfirmationBox = false;
    this.getEventBusTopicList();
    setState(this);

  }

  deleteeventBusTopic(eventBusTopicId: number) {
    super.setIsLoading(true);
    this.eventBusTopicManager.deleteEventBusTopic(eventBusTopicId).subscribe(
      (response) => {

        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getEventBusTopicList();
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getEventBusTopicList() {
    super.setIsLoading(true);
    this.eventBusTopicManager.getEventBusTopicList().subscribe(
      (response) => {
        this.eventBusTopicList = null;
        if (response) {
          super.resetEditModeForList(response);
            this.eventBusTopicList = response;
          this.loadItems();
          generateRowNumber(this.eventBusTopicList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateEventBusTopic(EventBusTopicViewModel: EventBusTopicViewModel) {
    this.problemDetailEditEventBusTopic = null;
    super.setIsLoading(true);
    this.eventBusTopicManager.updateEventBusTopic(EventBusTopicViewModel)
      .subscribe(
        (response) => {
          this.getEventBusTopicList();
          super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
        },
        (error) => {
          this.problemDetailEditEventBusTopic = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  saveEventBusTopic(form: NgForm) {
    super.setIsLoading(true);
    this.eventBusTopicManager.insertEventBusTopic(this.addEventBusTopicModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          form.reset();
          this.addEventBusTopicModel = new EventBusTopicViewModel();
          this.getEventBusTopicList();
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailEventBusTopic = handleException(error, super.getToastr());
        }
      );
  }

  onEventBusTopicSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveEventBusTopic(form);
    }
  }

  onNoConfirmClicked() {
    this.eventBusTopicIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteeventBusTopic(this.eventBusTopicIdForDelete);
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
    this.problemDetailEventBusTopic = null;
    this.problemDetailEditEventBusTopic = null;
  }

  redirectToEventBusTopicDetail(EventBusTopicViewModel: EventBusTopicViewModel) {
    this.router.navigate(['/eventBusTopics/' + EventBusTopicViewModel.id + '/detail']); 
  }

}


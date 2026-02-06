import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Subscription } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { QueueExecutorZoneModel } from "../../../../shared/models/queueExecutorZone/QueueExecutorZone.model";
import { process, State } from "@progress/kendo-data-query";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { QueueExecutorZoneService } from "../queueExecutorZone.service";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { cloneObject, handleException, saveState, setState } from "../../../../shared/common/utility";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { QueueExecutorZoneManagement } from "../queueExecutorZone.management";

@Component({
  selector: 'app-queueExecutorZoneList',
  templateUrl: './queueExecutorZoneList.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})
export class QueueExecutorZoneListComponent extends BaseComponent implements OnInit {
  public componentName: string = "QueueExecutorZoneList";
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public displayDeleteConfirmationBox: boolean;
  public routeSubscription: Subscription;
  public queueExecutorList: QueueExecutorZoneModel[];
  public problemDetailExecutorZone: ProblemDetail;
  public problemDetailEditExecutorZone: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();
  public gridData: any[];
  private editedRowIndex: number;
  public formGroup: FormGroup;
  private grid;
  public deleteExecutorZoneId: number;
  public queueExecutorInsertModel: QueueExecutorZoneModel = new QueueExecutorZoneModel();
  public queueExecutorUpdateModel: QueueExecutorZoneModel = new QueueExecutorZoneModel();

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  constructor(private queueExecutorManager: QueueExecutorZoneManagement, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit(): void {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.queueExecutorList = null;
    this.displayDeleteConfirmationBox = false;

    this.getQueueExecutorZoneList();
    setState(this);
  }

  public getIsComponentDirty(): boolean {
    return false;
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
    if (actions.indexOf("AddQueueExecutorZone") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateQueueExecutorZone") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteQueueExecutorZone") > -1)
      this.HasDeleteAccess = true;
  }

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

  getQueueExecutorZoneList() {
    super.setIsLoading(true);
    this.queueExecutorManager.getExecutorZones().subscribe(
      (response) => {
        this.queueExecutorList = null;
        if (response) {
          this.queueExecutorList = response;
          this.loadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }

  resetProblemDetails() {
    this.problemDetailExecutorZone = null;
    this.problemDetailEditExecutorZone = null;
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.queueExecutorList), this.state) as any;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  onExecutorZoneSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.saveExecutorZone(form);
    }
  }

  onNoConfirmClicked() {
    this.deleteExecutorZoneId = null;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteExecutorZone();
  }

  deleteExecutorZone() {
    super.setIsLoading(true);
    this.queueExecutorManager.deleteExecutorZone(this.deleteExecutorZoneId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.deleteExecutorZoneId = null;
        this.getQueueExecutorZoneList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'rowNumber': new FormControl(dataItem.rowNumber),
      'id': new FormControl(dataItem.id),
      '': new FormControl(dataItem.accountNo),
      'isEnabled': new FormControl(dataItem.isEnabled)
    });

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
    this.problemDetailExecutorZone = null;
    let isFormValid = (dataItem.queueName != "") && (dataItem.id != 0);
    if (isFormValid) {
      super.setIsLoading(true);
      this.queueExecutorManager.updateExecutorZone(dataItem.id, dataItem)
        .subscribe(
          (response) => {
            this.getQueueExecutorZoneList();
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditExecutorZone = handleException(error, super.getToastr());
            if (this.problemDetailExecutorZone == null)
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
      this.sharedService.putData('آیا از حذف صف ' + dataItem.queueName + ' اطمینان دارید؟ ');
      this.deleteExecutorZoneId = dataItem.id;
    }
  }

  saveExecutorZone(form: NgForm) {

    if (this.queueExecutorInsertModel.queueName == '') {
      super.getToastr().error("لطفا عنوان صف وارد نمایید.", "");
      return;
    }

    if (this.queueExecutorInsertModel.id == 0) {
      super.getToastr().error("لطفا id صف وارد نمایید.", "");
      return;
    }

    super.setIsLoading(true);
    this.queueExecutorManager.createExecutorZone(this.queueExecutorInsertModel)
      .subscribe(
        (response) => {
          this.getQueueExecutorZoneList();
          form.reset();
          this.queueExecutorInsertModel = new QueueExecutorZoneModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailExecutorZone = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }



}

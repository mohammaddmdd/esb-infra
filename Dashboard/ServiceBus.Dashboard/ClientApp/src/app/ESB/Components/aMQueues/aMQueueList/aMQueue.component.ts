import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { AMQueueViewModel } from "../../../../shared/models/aMQueue/aMQueueView.model";
import { EnumModel } from "../../../../shared/models/enum.model";
import { AcknowledgementModeEnum } from "../../../../shared/models/enum/acknowledgementMode.enum";
import { AcknowledgementStrategyEnum } from "../../../../shared/models/enum/acknowledgementStrategy.enum";
import { MessageDeliveryModeEnum } from "../../../../shared/models/enum/messageDeliveryMode.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { AMQueueManagment } from "../aMQueue.management";

@Component({
  selector: 'app-aMQueue',
  templateUrl: './aMQueue.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class AMQueueComponent extends BaseComponent implements OnInit {

  public componentName: string = "aMQueue";
  public aMQueueList: AMQueueViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public aMQueueIdForDelete: string;
  public problemDetailAMQueue: ProblemDetail;
  public addAMQueueModel: AMQueueViewModel = new AMQueueViewModel();
  public problemDetailEditAMQueue: ProblemDetail;
  public aMQueueId: string = "";
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public messageDeliveryModeList: EnumModel[];
  public acknowledgementModeList: EnumModel[];
  public acknowledgementStrategyList: EnumModel[];

  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private aMQueueManager: AMQueueManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
  }

  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.aMQueueList = null;
    this.displayDeleteConfirmationBox = false;

    this.getAMQueueList();
    this.acknowledgementModeList = AcknowledgementModeEnum.getAcknowledgementModeList();
    this.acknowledgementStrategyList = AcknowledgementStrategyEnum.getAcknowledgementStrategyList();
    this.messageDeliveryModeList = MessageDeliveryModeEnum.getMessageDeliveryModeList();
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
    if (actions.indexOf("AddAMQueue") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateAMQueue") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteAMQueue") > -1)
      this.HasDeleteAccess = true;
  }

  public aMQueue(id: number): any {
    return this.aMQueueList.find(x => x.id === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'inBondQueueName': new FormControl(dataItem.inBondQueueName, Validators.required),      
      'concurrentConsumerCount': new FormControl(dataItem.concurrentConsumerCount, Validators.required),
      'isEnabled': new FormControl(dataItem.isEnabled)
    });


  public gridData: any[];
  public categories: any[];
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
    var client = dataItem;
    this.problemDetailEditAMQueue = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.aMQueueManager.updateAMQueue(client)
        .subscribe(
          (response) => {
            this.getAMQueueList();
            super.getToastr().success("عملیات ویرایش صف با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditAMQueue = handleException(error, super.getToastr());
            if (this.problemDetailEditAMQueue == null)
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
      this.sharedService.putData('آیا از حذف صف ' + dataItem.inBondQueueName + "_" +dataItem.outBondQueueName + ' اطمینان دارید؟ ');
      this.aMQueueIdForDelete = dataItem.guid;
    }
  }


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }


  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.aMQueueList), this.state) as any;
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


  getAMQueueList() {
    super.setIsLoading(true);
    this.aMQueueManager.getAMQueueList().subscribe(
      (response) => {
        this.aMQueueList = null;
        if (response) {
          this.aMQueueList = response;
          this.aMQueueList.forEach(item => {
            item.acknowledgementModeText = AcknowledgementModeEnum.getAcknowledgementModeNameById(item.acknowledgementMode as number);
            item.acknowledgementStrategyText = AcknowledgementStrategyEnum.getAcknowledgementStrategyNameById(item.acknowledgementStrategy as number);
            item.messageDeliveryModeText = MessageDeliveryModeEnum.getMessageDeliveryModeNameById(item.msgDeliveryMode as number);
          });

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

  saveAMQueue(form: NgForm) {
    super.setIsLoading(true);
    this.aMQueueManager.insertAMQueue(this.addAMQueueModel)
      .subscribe(
        (response) => {
          this.getAMQueueList();
          form.reset();
          this.addAMQueueModel = new AMQueueViewModel();
          super.getToastr().success("عملیات ثبت صف با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailAMQueue = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateAMQueue(AMQueue: AMQueueViewModel) {
    this.problemDetailEditAMQueue = null;
    super.setIsLoading(true);
    this.aMQueueManager.updateAMQueue(AMQueue)
      .subscribe(
        (response) => {
          this.getAMQueueList();
          super.getToastr().success("عملیات ویرایش صف با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditAMQueue = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteAMQueue(moduleId: string) {
    super.setIsLoading(true);
    this.aMQueueManager.deleteAMQueue(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getAMQueueList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  onNoConfirmClicked() {
    this.aMQueueIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteAMQueue(this.aMQueueIdForDelete);
  }


  onAMQueueSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveAMQueue(form);
    }
  }



  resetProblemDetails() {
    this.problemDetailAMQueue = null;
    this.problemDetailEditAMQueue = null;
  }



  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.aMQueueId);
    let target = event.target || event.srcElement;
    if (elem != null) {
      if (!(<HTMLElement>target).classList.contains("popUp")) {
        elem.style.visibility = "hidden";
      }
      else {
        elem.style.visibility = "";
      }
    }
  }


}




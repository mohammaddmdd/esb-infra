import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { FormControl, FormGroup, NgForm, Validators } from "@angular/forms";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { State, process } from "@progress/kendo-data-query";
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service"; 
import { ResultMessageManagement } from "../resultMessage.management";
import { ResultMessageViewModel } from "../../../../shared/models/resultMessage/resultMessageView.model";
import { ResultMessageModel } from "../../../../shared/models/resultMessage/resultMessage.model";
import { LanguageManagerService} from "../../../../shared/services/languageManager.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-modele',
  templateUrl: './resultMessage.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class ResultMessageComponent extends BaseComponent implements OnInit {
  public componentName: string = "ResultMessage";
  public resultMessageList: ResultMessageModel[];
  public displayDeleteConfirmationBox: boolean;
  public displayFillRedisConfirmationBox :boolean;
  public resultMessageIdForDelete: number;
  public problemDetailModule: ProblemDetail;
  public addResultMessageModel: ResultMessageViewModel = new ResultMessageViewModel();
  public problemDetailEditResultMessage: ProblemDetail;
  public rsCode: string = "";
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasFillOnRedisAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private resultMessageManager: ResultMessageManagement, private router: Router, private toasterPara: ToastrService,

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

    this.resultMessageList = null;
    this.displayDeleteConfirmationBox = false;
    this.displayFillRedisConfirmationBox = false;
    this.getResultMessageList();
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
      this.HasFillOnRedisAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("InsertResultMessage") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateResultMessage") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteResultMessage") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("FillResultMessageOnRedis") > -1)
      this.HasFillOnRedisAccess = true;
  }

  public resultMessage(id: number): any {
    return this.resultMessageList.find(x => x.id === id);
  }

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
    this.problemDetailEditResultMessage = null;
    let isFormValid = (dataItem.RsCode != "") && (dataItem.title != "") && (dataItem.enMessage != "") && (dataItem.faMessage != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.resultMessageManager.updateResultMessage(client)
        .subscribe(
          (response) => {
            this.getResultMessageList();
            if (response)
              super.getToastr().success("عملیات ویرایش پیغام با موفقیت انجام شد.", "");
            else
              super.getToastr().error(response.message, "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditResultMessage = handleException(error, super.getToastr());
            if (this.problemDetailEditResultMessage == null)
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
      this.sharedService.putData('آیا از حذف پیغام با کد  ' + dataItem.rsCode + ' اطمینان دارید؟ ');
      this.resultMessageIdForDelete = dataItem.rsCode;
    }
  }

  public fillRedis():void {
    this.resetProblemDetails();
    this.displayFillRedisConfirmationBox = true;
    this.sharedService.putData('آیا از ثبت تمامی رکورد های پیام های سیستم در ردیس اطمینان دارید؟');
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
    this.gridData = process(cloneObject(this.resultMessageList), this.state) as any;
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


  getResultMessageList() {
    super.setIsLoading(true);
    this.resultMessageManager.getResultMessageList().subscribe(
      (response) => {
        this.resultMessageList = null;
        if (response) {
          this.resultMessageList = response;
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

  saveResultMessage(form: NgForm) {
    super.setIsLoading(true);
    this.resultMessageManager.insertResultMessage(this.addResultMessageModel)
      .subscribe(
        (response) => {
          this.getResultMessageList();
          form.reset();
          this.addResultMessageModel = new ResultMessageViewModel();
          if (response)
            super.getToastr().success("عملیات ثبت پیغام با موفقیت انجام شد.", "");
          else
            super.getToastr().error(response.message, "");

          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailModule = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  updateResultMessage(resultMessageModel: ResultMessageViewModel) {
    this.problemDetailEditResultMessage = null;
    super.setIsLoading(true);
    this.resultMessageManager.updateResultMessage(resultMessageModel)
      .subscribe(
        (response) => {
          this.getResultMessageList();
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditResultMessage = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteResultMessage(rsCode: number) {
    super.setIsLoading(true);
    let resultMessageModel = new ResultMessageModel();
    resultMessageModel.rsCode = rsCode;
    this.resultMessageManager.deleteResultMessage(resultMessageModel).subscribe(
      (response) => {
        if (response)
          super.getToastr().success("عملیات حذف پیغام با موفقیت انجام شد.", "");
        else
          super.getToastr().error(response.message, "");
        this.displayDeleteConfirmationBox = false;
        this.getResultMessageList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  fillResultMessageOnRedis(): void {
    super.setIsLoading(true);
    this.resultMessageManager.fillResultMessageOnRedis().subscribe(
      (response) => {
        if (response) 
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
        else
          super.getToastr().error(response.message, "");
        super.setIsLoading(false);
        this.displayFillRedisConfirmationBox = false;
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  fillRedisYesConfirmClicked():void {
    this.fillResultMessageOnRedis();
  }

  fillRedisNoConfirmClicked(): void {
    this.displayFillRedisConfirmationBox = false;
  }

  onNoConfirmClicked() {
    this.resultMessageIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteResultMessage(this.resultMessageIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onResultMessageSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveResultMessage(form);
    }
  }

  resetProblemDetails() {
    this.problemDetailModule = null;
    this.problemDetailEditResultMessage = null;
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.rsCode);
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




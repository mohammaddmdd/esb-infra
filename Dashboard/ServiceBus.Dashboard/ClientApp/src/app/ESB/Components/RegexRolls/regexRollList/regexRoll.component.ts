import { OnInit, Component, Output } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { RegexRollManagment } from "../regexRoll.management";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { RegexRollViewModel } from "../../../../shared/models/regexRoll/regexRollView.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-regexRoll',
  templateUrl: './regexRoll.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class RegexRollComponent extends BaseComponent implements OnInit {

  public componentName: string = "regexRoll";
  public regexRollList: RegexRollViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public regexRollIdForDelete: string;
  public problemDetailRegexRoll: ProblemDetail;
  public addRegexRollModel: RegexRollViewModel = new RegexRollViewModel();
  public regexRollModelForEdit: RegexRollViewModel;
  public problemDetailEditRegexRoll: ProblemDetail;
  public selectedRegexRollId: number;
  public regexRollId: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempRegexRollList: RegexRollViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private regexRollManager: RegexRollManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private zoneTypeEnum: ZoneTypeEnum) {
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

    this.regexRollList = null;
    this.displayDeleteConfirmationBox = false;
    this.getRegexRollList();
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
    if (actions.indexOf("AddRegexRoll") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateRegexRoll") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteRegexRoll") > -1)
      this.HasDeleteAccess = true;
  }

  public regexRoll(id: number): any {
    return this.regexRollList.find(x => x.id === id);
  }

  //regexRollViewModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'name': new FormControl(dataItem.name, Validators.required),
      'registerDate': new FormControl(dataItem.registerDate),
      'isEnabled': new FormControl(dataItem.isEnabled),//, Validators.compose([Validators.required, Validators.pattern('^[0-9]{1,3}')])),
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
    this.problemDetailEditRegexRoll = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.regexRollManager.updateRegexRoll(client)
        .subscribe(
          (response) => {
            this.getRegexRollList();
            super.getToastr().success("عملیات ویرایش عبارت با قاعده با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditRegexRoll = handleException(error, super.getToastr());
            if (this.problemDetailEditRegexRoll == null)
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
      this.sharedService.putData('آیا از حذف عبارت با قاعده ' + dataItem.name + ' اطمینان دارید؟ ');
      this.regexRollIdForDelete = dataItem.guid;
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

  //public dataStateChange(state: DataStateChangeEvent): void {
  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(cloneObject(this.regexRollList), this.state) as any;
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


  getRegexRollList() {
    super.setIsLoading(true);
    this.regexRollManager.getRegexRollList().subscribe(
      (response) => {
        this.regexRollList = null;
        if (response) {
          this.regexRollList = response;
          this.loadItems();
          this.tempRegexRollList = cloneObject(this.regexRollList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveRegexRoll(form: NgForm) {
    super.setIsLoading(true);
    this.regexRollManager.insertRegexRoll(this.addRegexRollModel)
      .subscribe(
        (response) => {
          this.getRegexRollList();
          form.reset();
          this.addRegexRollModel = new RegexRollViewModel();
          super.getToastr().success("عملیات ثبت عبارت با قاعده با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailRegexRoll = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateRegexRoll(regexRoll: RegexRollViewModel) {
    this.problemDetailEditRegexRoll = null;
    super.setIsLoading(true);
    this.regexRollManager.updateRegexRoll(regexRoll)
      .subscribe(
        (response) => {
          this.getRegexRollList();
          super.getToastr().success("عملیات ویرایش عبارت با قاعده با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditRegexRoll = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteRegexRoll(moduleId: string) {
    super.setIsLoading(true);
    this.regexRollManager.deleteRegexRoll(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getRegexRollList();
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
    this.regexRollIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteRegexRoll(this.regexRollIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onRegexRollSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveRegexRoll(form);
    }
  }

  showSubMenu(regexRoll: RegexRollViewModel) {
    this.selectedRegexRollId = regexRoll.id;
    this.regexRollId = "Menu_" + regexRoll.id;
  }



  resetProblemDetails() {
    this.problemDetailRegexRoll = null;
    this.problemDetailEditRegexRoll = null;
  }

  onRegexRollEditSubmit(form: NgForm) {
    this.selectedRegexRollId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateRegexRoll(this.regexRollModelForEdit);
    }
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.moduleList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.regexRollId);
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
  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }

}




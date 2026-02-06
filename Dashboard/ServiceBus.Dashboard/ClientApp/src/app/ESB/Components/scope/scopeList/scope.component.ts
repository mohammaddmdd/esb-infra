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
import { ScopeViewModel } from "../../../../shared/models/scope/scopeView.model";
import { ScopeManagement } from "../scope.management";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-scope',
  templateUrl: './scope.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class ScopeComponent extends BaseComponent implements OnInit {
  
  public componentName: string = "Scope"; 
  public scopeList: ScopeViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public scopeIdForDelete: number;
  public problemDetailScope: ProblemDetail;
  public problemDetailEditScope: ProblemDetail;
  public addscopeModel: ScopeViewModel = new ScopeViewModel();
  public kendoConsts: KendoConsts = new KendoConsts();
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasScopeDetailAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }
  private grid;

  constructor( 
    private scopeManager: ScopeManagement,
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
      this.HasScopeDetailAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateScope") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateScopeAsync") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteScope") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("GetScopeModuleApi") > -1)
      this.HasScopeDetailAccess = true;
  }

  public scope(id: number): any {
    return this.scopeList.find(x => x.id === id);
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

    this.problemDetailEditScope = null;
    super.setIsLoading(true);
    this.scopeManager.updateScope(dataItem)
      .subscribe(
        (response) => {
          this.getScopeList();
          super.getToastr().success("عملیات ویرایش نگاشت با موفقیت انجام شد.", "");
          this.closeCurrentRow(sender);
        },
        (error) => {
          this.problemDetailEditScope = handleException(error, super.getToastr());
          if (this.problemDetailEditScope == null)
            this.closeCurrentRow(sender);

          super.setIsLoading(false);
        }
      );
    this.closeCurrentRow(sender);
  }

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      let message = 'آیا از حذف  ' + dataItem.name + ' اطمینان دارید؟ ';
      this.sharedDataService.putData(message);
      this.scopeIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.scopeList), this.state) as any;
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

    this.scopeList = null;
    this.displayDeleteConfirmationBox = false;
    this.getScopeList();
    setState(this);

  }

  deletescope(scopeId: number) {
    super.setIsLoading(true);
    this.scopeManager.deleteScope(scopeId).subscribe(
      (response) => {

        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "")
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
        this.getScopeList();
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
        this.displayDeleteConfirmationBox = false;
      }
    );
  }

  getScopeList() {
    super.setIsLoading(true);
    this.scopeManager.getScopeList().subscribe(
      (response) => {
        this.scopeList = null;
        if (response) {
          super.resetEditModeForList(response);
            this.scopeList = response;
          this.loadItems();
          generateRowNumber(this.scopeList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        super.setIsLoading(false);
        handleException(error, super.getToastr());
      }
    );
  }

  updateScope(scopeViewModel: ScopeViewModel) {
    this.problemDetailEditScope = null;
    super.setIsLoading(true);
    this.scopeManager.updateScope(scopeViewModel)
      .subscribe(
        (response) => {
          this.getScopeList();
          super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
        },
        (error) => {
          this.problemDetailEditScope = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  saveScope(form: NgForm) {
    super.setIsLoading(true);
    this.scopeManager.insertScope(this.addscopeModel)
      .subscribe(
        (response) => {
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          form.reset();
          this.addscopeModel = new ScopeViewModel();
          this.getScopeList();
        },
        (error) => {
          super.setIsLoading(false);
          this.problemDetailScope = handleException(error, super.getToastr());
        }
      );
  }

  onScopeSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveScope(form);
    }
  }

  onNoConfirmClicked() {
    this.scopeIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deletescope(this.scopeIdForDelete);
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
    this.problemDetailScope = null;
    this.problemDetailEditScope = null;
  }

  redirectToScopeDetail(scopeViewModel: ScopeViewModel) {
    this.router.navigate(['/scopes/' + scopeViewModel.id + '/detail']); 
  }

}


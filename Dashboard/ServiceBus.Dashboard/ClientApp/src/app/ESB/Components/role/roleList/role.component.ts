import { Component, OnInit } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { Subscription, Subject, Observable } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { RoleManagment } from "../role.management";
import { BaseComponent } from "../../../../shared/base.component";
import { EnumModel } from "../../../../shared/models/enum.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { RoleViewModel } from "../../../../shared/models/role/roleView.model";
import { ControllerModel } from "../../../../shared/models/role/controller.model";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { ConstItem } from "../../../../shared/common/constItems";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import 'rxjs/add/operator/filter';
//import { SelectableSettings } from '@progress/kendo-angular-treeview';
import { of } from "rxjs/observable/of";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'app-role',
  templateUrl: './role.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class RoleComponent extends BaseComponent implements OnInit {

  public componentName: string = "role";
  public roleList: RoleViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public roleIdForDelete: number;
  public problemDetailRole: ProblemDetail;
  public addRoleModel: RoleViewModel = new RoleViewModel();
  public roleModelForEdit: RoleViewModel;
  public roleRouteSubscription: Subscription;
  public problemDetailEditRole: ProblemDetail;
  public selectedRoleId: number;
  public roleId: string = "";
  public roleRollId: string = "";
  public logPortTypeList: EnumModel[];
  public temproleList: RoleViewModel[];
  public temproleRollList: RoleViewModel[];
  public selectedRoll: string[] = [];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  public roleRollKendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public selectedControllerValues: ControllerModel[];
  public selectedActionValues: ActionModel[];
  public controllers: ControllerModel[];
  public controllersInEdit: ControllerModel[];
  public actions: ActionModel[];
  public actionsInEdit: ActionModel[];
  public expandedKeys: any[] = ['0', '1'];
  public selectedKeys: any[] = ['0_1'];
  public confirmationMessage: string;
  public urlRegex = ConstItem.UrlRegex;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private roleManager: RoleManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedDataService: SharedDataService,
    private sharedService: SharedDataService) {
    super(toasterPara, translateServiceParameter);
  }
  ngOnInit() {

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.roleList = null;
    this.displayDeleteConfirmationBox = false;
    this.getRoleList();
    this.getControllers();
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
    if (actions.indexOf("AddRole") > -1 && actions.indexOf("GetControllers") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("DeleteRole") > -1)
      this.HasDeleteAccess = true;

    if (actions.indexOf("UpdateRole") > -1 && actions.indexOf("GetControllers") > -1)
      this.HasUpdateAccess = true;
  }

  getSelectedControllers(value: ControllerModel[]) {
    this.selectedControllerValues = value;
    var actionArray = value.map(x => {
      return x.actions;
    });
    this.actions = [].concat.apply([], actionArray);
  }

  getSelectedControllersInEdit(value: ControllerModel[]) {
    var actionArray = value.map(x => {
      return x.actions;
    });
    this.actionsInEdit = [].concat.apply([], actionArray);
  }

  getSelectedActions(value: any) {
    this.selectedActionValues = value;
  }

  public role(id: number): any {
    return this.roleList.find(x => x.id === id);
  }


  //RoleViewModelModel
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
    this.problemDetailEditRole = null;
    let isFormValid = (dataItem.roleName != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.roleManager.updateRole(client)
        .subscribe(
          (response) => {
            this.getRoleList();
            super.getToastr().success("عملیات ویرایش نقش با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditRole = handleException(error, super.getToastr());
            if (this.problemDetailEditRole == null)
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
      this.sharedService.putData('آیا از حذف  ' + dataItem.displayName + ' اطمینان دارید؟ ');
      this.roleIdForDelete = dataItem.id;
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
    this.gridData = process(cloneObject(this.roleList), this.state) as any;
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
  getRoleList() {
    super.setIsLoading(true);
    this.roleManager.getRoleList().subscribe(
      (response) => {
        this.roleList = null;
        if (response) {
          this.roleList = response;
          this.loadItems();
          this.temproleList = cloneObject(this.roleList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }
  getControllers() {
    super.setIsLoading(true);
    this.roleManager.getControllerList().subscribe(
      (response) => {
        this.controllers = null;
        this.controllersInEdit = null;
        if (response) {
          this.controllers = response;
          this.controllersInEdit = response;

          var actionArray = this.controllers.map(x => {
            return x.actions;
          });
          this.actions = [].concat.apply([], actionArray);
          this.actionsInEdit = [].concat.apply([], actionArray);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return this.controllers;
  }

  saveRole(form: NgForm) {
    super.setIsLoading(true);

    this.addRoleModel.controllers = this.selectedControllerValues;
    this.addRoleModel.actions = this.selectedActionValues;

    this.roleManager.insertRole(this.addRoleModel)
      .subscribe(
        (response) => {
          this.getRoleList();
          form.reset();
          this.addRoleModel = new RoleViewModel();
          super.getToastr().success("عملیات ثبت نقش با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailRole = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateRole(role: RoleViewModel) {
    this.problemDetailEditRole = null;
    super.setIsLoading(true);
    this.roleManager.updateRole(role)
      .subscribe(
        (response) => {
          this.getRoleList();
          super.getToastr().success("عملیات ویرایش نقش با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditRole = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteRole(roleId: number) {
    super.setIsLoading(true);
    this.roleManager.deleteRole(roleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getRoleList();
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
    this.roleIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteRole(this.roleIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onRoleSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveRole(form);
    }
  }

  showSubMenu(role: RoleViewModel) {
    this.selectedRoleId = role.id;
    this.roleId = "Menu_" + role.id;
  }



  resetProblemDetails() {
    this.problemDetailRole = null;
    this.problemDetailEditRole = null;
  }

  onRoleEditSubmit(form: NgForm) {
    this.selectedRoleId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateRole(this.roleModelForEdit);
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
    let elem: HTMLElement = document.getElementById(this.roleId);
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

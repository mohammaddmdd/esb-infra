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
  selector: 'app-adminRole',
  templateUrl: './adminRole.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class AdminRoleComponent extends BaseComponent implements OnInit {

  public componentName: string = "adminRole";
  public roleList: RoleViewModel[]; //Used
  public problemDetailRole: ProblemDetail;
  public addRoleModel: RoleViewModel = new RoleViewModel();
  public roleModelForEdit: RoleViewModel;
  public problemDetailEditRole: ProblemDetail;
  public roleId: string = "";
  public roleRollId: string = "";
  public temproleList: RoleViewModel[]; //used but could delete
  public selectedRoll: string[] = [];
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  public selectedControllerValues: ControllerModel[];
  public selectedActionValues: ActionModel[];
  public controllers: ControllerModel[];
  public controllersInEdit: ControllerModel[];
  public allControllers: ControllerModel[];
  public actions: ActionModel[];
  public actionsInEdit: ActionModel[];
  
  

  public HasUpdateAccess = true;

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

    this.roleList = null;
    this.getSuperAdminRoleList();
    this.getControllers();
    setState(this);

  }

  ////////////////////////////////////////////////////////////////////////////////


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
            this.getSuperAdminRoleList();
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
  getSuperAdminRoleList() {
    super.setIsLoading(true);
    this.roleManager.getSuperAdminRoleList().subscribe(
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
          this.allControllers = response;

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


  updateRole(role: RoleViewModel) {
    this.problemDetailEditRole = null;
    super.setIsLoading(true);
    this.roleManager.updateRole(role)
      .subscribe(
        (response) => {
          this.getSuperAdminRoleList();
          super.getToastr().success("عملیات ویرایش نقش با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditRole = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }



  resetProblemDetails() {
    this.problemDetailRole = null;
    this.problemDetailEditRole = null;
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //super.resetEditModeForList(this.moduleList);
      if (this.grid)
        this.closeCurrentRow(this.grid);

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

  onAllRoleSubmit(form: NgForm) {
    if (this.roleList.length > 0) {
      var client = this.roleList[0];
      client.controllers = this.allControllers;
      super.setIsLoading(true);
      this.roleManager.updateRole(client)
        .subscribe(
          (response) => {
            this.getSuperAdminRoleList();
            super.getToastr().success("عملیات اضافه کردن همه نقشها با موفقیت انجام شد.", "");
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditRole = handleException(error, super.getToastr());
            if (this.problemDetailEditRole == null)
              super.setIsLoading(false);
          }
        );
    }
    else {
      super.getToastr().error("Error in some system settings");

    }
  }

}

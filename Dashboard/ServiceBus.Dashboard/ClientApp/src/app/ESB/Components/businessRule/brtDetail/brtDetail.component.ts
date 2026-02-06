import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState, sortBrtMediatorByStepAscending, validateForm } from "../../../../shared/common/utility";
import { BrtMediatorViewModel } from "../../../../shared/models/businessRule/brtMediator/brtMediatorView.model";
import { BrtPropViewModel } from "../../../../shared/models/businessRule/brtProp/brtPropView.model";
import { BrtPropTypeModel } from "../../../../shared/models/businessRule/brtPropType/brtPropTypeModel";
import { BrtPropTypeMapViewModel } from "../../../../shared/models/businessRule/brtPropTypeMap/brtPropTypeMapView.model";
import { BusinessRuleTemplateViewModel } from "../../../../shared/models/businessRuleTemplate/businessRuleTemplateView.model";
import { BusinessRuleTypeEnum } from "../../../../shared/models/enum/businessRuleType.enum";
import { MediatorTypeEnum } from "../../../../shared/models/enum/mediatorType.enum";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { MediatorViewModel } from "../../../../shared/models/mediator/mediatorView.model";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { MediatorManagment } from "../../mediators/mediator.management";
import { BusinessRuleManagement } from "../businessRule.management";

@Component({
  selector: 'app-brtDetail',
  templateUrl: './brtDetail.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class BrtDetailComponent extends BaseComponent implements OnInit {

  public componentName: string = "brtDetail";
  public displayDeleteConfirmationBox: boolean;


  public businessRuleTemplate: BusinessRuleTemplateViewModel = new BusinessRuleTemplateViewModel()

  ///Mediator///
  public mediatorList: MediatorViewModel[]
  public mediatorListFiltered: MediatorViewModel[]
  public brtMediatorList: BrtMediatorViewModel[];
  public brtMediatorSelected: MediatorViewModel;
  public brtMediatorIdForDelete: string;
  public problemDetail: ProblemDetail;
  public addBrtMediatorModel: BrtMediatorViewModel = new BrtMediatorViewModel();
  public apiStepModelForEdit: BrtMediatorViewModel;
  public brtIdFromUrl: string = "";
  public brtDetailRouteSubscription: Subscription;
  public mediatorKendoConsts: KendoConsts = new KendoConsts();
  private mediatorGrid;
  //

  ///prop////
  public brtPropTypeList: BrtPropTypeModel[]
  public brtPropList: BrtPropViewModel[];
  public brtPropIdForDelete: string;
  public addBrtPropModel: BrtPropViewModel = new BrtPropViewModel();
  public propKendoConsts: KendoConsts = new KendoConsts();
  private propGrid;
  //////

  ///propTypeMap////
  public brtPropTypeMapList: BrtPropTypeMapViewModel[];
  public brtPropTypeMapIdForDelete: string;
  public addBrtPropTypeMapModel: BrtPropTypeMapViewModel = new BrtPropTypeMapViewModel()
  public propTypeMapKendoConsts: KendoConsts = new KendoConsts();
  private propTypeMapGrid;
  //////


  private userAccessList: UserAccess = new UserAccess()
  public HasMediatorCreateAccess = false;
  public HasMediatorUpdateAccess = false;
  public HasMediatorDeleteAccess = false;
  public HasPropCreateAccess = false;
  public HasPropUpdateAccess = false;
  public HasPropDeleteAccess = false;
  public HasPropTypeMapCreateAccess = false;
  public HasPropTypeMapUpdateAccess = false;
  public HasPropTypeMapDeleteAccess = false;


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private mediatorManagment: MediatorManagment,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private businessRuleManagement: BusinessRuleManagement,
    private zoneTypeEnum: ZoneTypeEnum) {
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

    this.brtDetailRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.brtMediatorList = null;
        this.brtPropList = null;
        this.displayDeleteConfirmationBox = false;
        this.brtIdFromUrl = param['id'];
        this.getBusinessRuleTemplate(this.brtIdFromUrl);
        this.getMediatorList();
        this.getBrtMediatorList(this.brtIdFromUrl);
        this.getPropTypeList();
        this.getBrtPropTypeMapList(this.brtIdFromUrl);
        this.getBrtPropList(this.brtIdFromUrl);
      });
    setState(this, "mediatorState");
    setState(this, "propState");
    setState(this, "propTypeMapState");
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

  CheckAccess() {
    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        this.ManageAccesses();
      }
    } else {
      this.HasMediatorCreateAccess = true;
      this.HasMediatorUpdateAccess = true;
      this.HasMediatorDeleteAccess = true;
      this.HasPropCreateAccess = true;
      this.HasPropUpdateAccess = true;
      this.HasPropDeleteAccess = true;
      this.HasPropTypeMapCreateAccess = true;
      this.HasPropTypeMapUpdateAccess = true;
      this.HasPropTypeMapDeleteAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AddBrtMediator") > -1)
      this.HasMediatorCreateAccess = true;

    if (actions.indexOf("UpdateBrtMediator") > -1)
      this.HasMediatorUpdateAccess = true;

    if (actions.indexOf("DeleteBrtMediator") > -1)
      this.HasMediatorDeleteAccess = true;

    if (actions.indexOf("AddBrtProp") > -1)
      this.HasPropCreateAccess = true;

    if (actions.indexOf("UpdateBrtProp") > -1)
      this.HasPropUpdateAccess = true;

    if (actions.indexOf("DeleteBrtProp") > -1)
      this.HasPropDeleteAccess = true;

  }

  ////////////////////////mediator////////
  public brtMediator(id: string): any {
    return this.brtMediatorList.find(x => x.guid === id);
  }

  public mediatorPageChange(event: PageChangeEvent): void {
    this.mediatorState.skip = event.skip;
    this.mediatorLoadItems();
  }

  mediatorCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public mediatorGridData: any[];
  public mediatorsData: any[];
  public categories: any[];
  public mediatorFormGroup: FormGroup;
  private mediatorEditedRowIndex: number;

  public mediatorState: State = {
    skip: 0,
    take: this.mediatorKendoConsts.tinyTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private mediatorLoadItems(): void {
    this.resetProblemDetails();
    this.mediatorDataStateChange(this.mediatorState);
  }


  public mediatorEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.mediatorEditedRowIndex) || super.checkEditMode(this.propEditedRowIndex);
    if (!isEditMode) {
      this.mediatorCloseCurrentRow(sender);
      this.mediatorFormGroup = this.mediatorCreateFormGroup(dataItem);
      this.mediatorEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.mediatorGrid = sender;
    }
  }

  public mediatorCancelHandler({ sender, rowIndex }) {
    this.mediatorCloseCurrentRow(sender);

  }

  public mediatorSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetail = null;
    let isFormValid = (dataItem.step != null);
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManagement.updateBrtMediator(this.brtIdFromUrl, dataItem)
        .subscribe(
          (response) => {
            this.getBrtMediatorList(this.brtIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.mediatorCloseCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            if (this.problemDetail == null)
              this.mediatorCloseCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }
  }

  public mediatorRemoveHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.mediatorEditedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.mediator.nameSpace + ' اطمینان دارید؟ ');
      this.brtMediatorIdForDelete = dataItem.id;
      this.brtPropIdForDelete = "";
    }
  }



  public mediatorDataStateChange(state): void {
    this.mediatorState = state;
    saveState(this, "mediatorState");
    sortBrtMediatorByStepAscending(this.brtMediatorList);
    if (this.brtMediatorList)
      this.mediatorGridData = process(cloneObject(this.brtMediatorList), state) as any;
  }



  private mediatorCloseCurrentRow(sender) {
    if (this.mediatorEditedRowIndex >= 0) {
      sender.closeRow(this.mediatorEditedRowIndex);
      this.mediatorEditedRowIndex = undefined;
      this.mediatorFormGroup = undefined;
      this.mediatorLoadItems();
    }
  }


  ////brtProp//////
  public brtProp(id: string): any {
    return this.brtPropTypeList.find(x => x.guid === id);
  }

  public propPageChange(event: PageChangeEvent): void {
    this.propState.skip = event.skip;
    this.propLoadItems();
  }

  propCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public propGridData: any[];
  public propFormGroup: FormGroup;
  private propEditedRowIndex: number;

  public propState: State = {
    skip: 0,
    take: this.propKendoConsts.tinyTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private propLoadItems(): void {
    this.resetProblemDetails();
    this.propDataStateChange(this.propState);
  }

  public propEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.propEditedRowIndex) || super.checkEditMode(this.mediatorEditedRowIndex);
    if (!isEditMode) {
      this.propCloseCurrentRow(sender);
      this.propFormGroup = this.propCreateFormGroup(dataItem);
      this.propEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.propGrid = sender;
    }
  }

  public propCancelHandler({ sender, rowIndex }) {
    this.propCloseCurrentRow(sender);

  }

  public propSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetail = null;
    let isFormValid = (dataItem.propName != "") && (dataItem.propTitle != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManagement.updateBrtProp(this.brtIdFromUrl, dataItem)
        .subscribe(
          (response) => {
            this.getBrtPropList(this.brtIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.propCloseCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            if (this.problemDetail == null)
              this.propCloseCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }

  }

  public propRemoveHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.propEditedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.propName + ' اطمینان دارید؟ ');
      this.brtPropIdForDelete = dataItem.id;
      this.brtMediatorIdForDelete = "";
    }
  }


  public propDataStateChange(state): void {
    this.propState = state;
    saveState(this, "propState");
    if (this.brtPropList)
      this.propGridData = process(cloneObject(this.brtPropList), state) as any;
  }



  private propCloseCurrentRow(sender) {
    if (this.propEditedRowIndex >= 0) {
      sender.closeRow(this.propEditedRowIndex);
      this.propEditedRowIndex = undefined;
      this.propFormGroup = undefined;
      this.propLoadItems();
    }
  }

  //////////


  ////brtPropTypeMap//////
  public brtPropTypeMap(id: string): any {
    return this.brtPropTypeMapList.find(x => x.guid === id);
  }

  public propTypeMapPageChange(event: PageChangeEvent): void {
    this.propTypeMapState.skip = event.skip;
    this.propTypeMapLoadItems();
  }

  propTypeMapCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public propTypeMapGridData: any[];
  public propTypeMapFormGroup: FormGroup;
  private propTypeMapEditedRowIndex: number;

  public propTypeMapState: State = {
    skip: 0,
    take: this.propKendoConsts.tinyTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private propTypeMapLoadItems(): void {
    this.resetProblemDetails();
    this.propTypeMapDataStateChange(this.propTypeMapState);
  }

  public propTypeMapEditHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.propTypeMapEditedRowIndex) || super.checkEditMode(this.mediatorEditedRowIndex);
    if (!isEditMode) {
      this.propTypeMapCloseCurrentRow(sender);
      this.propTypeMapFormGroup = this.propTypeMapCreateFormGroup(dataItem);
      this.propTypeMapEditedRowIndex = rowIndex;
      sender.editRow(rowIndex, null);
      this.propTypeMapGrid = sender;
    }
  }

  public propTypeMapCancelHandler({ sender, rowIndex }) {
    this.propTypeMapCloseCurrentRow(sender);

  }

  public propTypeMapSaveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    this.problemDetail = null;
    let isFormValid = (dataItem.propName != "") && (dataItem.propTitle != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.businessRuleManagement.updateBrtPropTypeMap(this.brtIdFromUrl, dataItem)
        .subscribe(
          (response) => {
            this.getBrtPropTypeMapList(this.brtIdFromUrl);
            super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
            this.propTypeMapCloseCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            if (this.problemDetail == null)
              this.propTypeMapCloseCurrentRow(sender);
            super.setIsLoading(false);
          }
        );
    }

  }

  public propTypeMapRemoveHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.propTypeMapEditedRowIndex);
    if (!isEditMode) {
      this.resetProblemDetails();
      this.displayDeleteConfirmationBox = true;
      this.sharedService.putData('آیا از حذف  ' + dataItem.propType.name + ' اطمینان دارید؟ ');
      this.brtPropTypeMapIdForDelete = dataItem.id;
      this.brtMediatorIdForDelete = "";
    }
  }


  public propTypeMapDataStateChange(state): void {
    this.propTypeMapState = state;
    saveState(this, "propTypeMapState");
    if (this.brtPropTypeMapList)
      this.propTypeMapGridData = process(cloneObject(this.brtPropTypeMapList), state) as any;
  }



  private propTypeMapCloseCurrentRow(sender) {
    if (this.propTypeMapEditedRowIndex >= 0) {
      sender.closeRow(this.propTypeMapEditedRowIndex);
      this.propTypeMapEditedRowIndex = undefined;
      this.propTypeMapFormGroup = undefined;
      this.propTypeMapLoadItems();
    }
  }

  //////////


  getBrtMediatorList(brtId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtMediatorList(brtId).subscribe(
      (response) => {
        this.brtMediatorList = null;
        if (response) {
          this.brtMediatorList = response;
          this.brtMediatorList.forEach(item => {
            item.stepZoneTypeText = this.getZoneTypeName((item.mediator.zone));
          });
          this.mediatorLoadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  saveBrtMediator(form: NgForm) {
    super.setIsLoading(true);
    if (!this.brtMediatorSelected || !this.brtMediatorSelected.guid) {
      super.getToastr().error("انتخاب مدیاتور الزامی‌ است", "");
      super.setIsLoading(false);
      return;
    }
    this.addBrtMediatorModel.mediatorId = this.brtMediatorSelected.guid;


    this.businessRuleManagement.insertBrtMediator(this.brtIdFromUrl, this.addBrtMediatorModel)
      .subscribe(
        (response) => {
          this.getBrtMediatorList(this.brtIdFromUrl);
          form.reset();
          this.addBrtMediatorModel = new BrtMediatorViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateBrtMediator(brtMediatorViewModel: BrtMediatorViewModel) {
    this.problemDetail = null;
    super.setIsLoading(true);
    this.businessRuleManagement.updateBrtMediator(this.brtIdFromUrl, brtMediatorViewModel)
      .subscribe(
        (response) => {
          this.getBrtMediatorList(this.brtIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteBrtMediator(brtMediatorId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.deleteBrtMediator(brtMediatorId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBrtMediatorList(this.brtIdFromUrl);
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
    this.brtMediatorIdForDelete = "";
    this.brtPropIdForDelete = "";
    this.brtPropTypeMapIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    if (this.brtMediatorIdForDelete != "") {
      this.deleteBrtMediator(this.brtMediatorIdForDelete);
    }
    else {
      if (this.businessRuleTemplate.ruleType == 0) {
        if (this.brtPropIdForDelete != "") {
          this.deleteBrtPropTypeMap(this.brtPropTypeMapIdForDelete);
        }
      }
      else {
        if (this.brtPropIdForDelete != "") {
          this.deleteBrtProp(this.brtPropIdForDelete);
        }
      }
    }
  }
  onMediatorPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onPropPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }


  onBrtMediatorSubmit(form: NgForm) {
    this.resetProblemDetails();
    this.saveBrtMediator(form);

  }

  onBrtPropSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.saveBrtProp(form);
    }
  }


  resetProblemDetails() {
    this.problemDetail = null;
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.mediatorGrid)
        this.mediatorCloseCurrentRow(this.mediatorGrid);

      if (this.propGrid)
        this.propCloseCurrentRow(this.propGrid);

      if (this.propTypeMapGrid)
        this.propTypeMapCloseCurrentRow(this.propTypeMapGrid);


      this.onNoConfirmClicked();
      this.resetProblemDetails();

    }
  }

  deleteBrtProp(brtPropId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.deleteBrtProp(brtPropId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBrtPropList(this.brtIdFromUrl);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }

  getMediatorList() {
    super.setIsLoading(true);
    this.mediatorManagment.getMediatorWithMediatorTypeList(MediatorTypeEnum.BusinessRule).subscribe(
      (response) => {
        this.mediatorList = null;
        this.mediatorList = response;//.filter(item => item.mediatorType == 1);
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

  getPropTypeList() {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtPropTypeList().subscribe(
      (response) => {
        this.brtPropTypeList = null;
        this.brtPropTypeList = response;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getBrtPropList(brtId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtPropList(brtId).subscribe(
      (response) => {
        //this.brtMediatorList = null;
        this.brtPropList = null;
        if (response) {
          this.brtPropList = response;
          this.propLoadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveBrtProp(form: NgForm) {
    super.setIsLoading(true);
    if (!this.addBrtPropModel.propTypeId) {
      super.getToastr().error("انتخاب نوع الزامی‌ است", "");
      super.setIsLoading(false);
      return;
    }


    this.businessRuleManagement.insertBrtProp(this.brtIdFromUrl, this.addBrtPropModel)
      .subscribe(
        (response) => {
          this.getBrtPropList(this.brtIdFromUrl);
          form.reset();
          this.addBrtPropModel = new BrtPropViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  updateBrtProp(brtPropViewModel: BrtPropViewModel) {
    this.problemDetail = null;
    super.setIsLoading(true);
    this.businessRuleManagement.updateBrtProp(this.brtIdFromUrl, brtPropViewModel)
      .subscribe(
        (response) => {
          this.getBrtPropList(this.brtIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  getBrtPropTypeMapList(brtId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.getBrtPropTypeMapList(brtId).subscribe(
      (response) => {
        //this.brtMediatorList = null;
        this.brtPropTypeMapList = null;
        if (response) {
          this.brtPropTypeMapList = response;
          this.propTypeMapLoadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveBrtPropTypeMap(form: NgForm) {
    super.setIsLoading(true);
    if (!this.addBrtPropTypeMapModel.propTypeId) {
      super.getToastr().error("انتخاب نوع الزامی‌ است", "");
      super.setIsLoading(false);
      return;
    }


    this.businessRuleManagement.insertBrtPropTypeMap(this.brtIdFromUrl, this.addBrtPropTypeMapModel)
      .subscribe(
        (response) => {
          this.getBrtPropTypeMapList(this.brtIdFromUrl);
          form.reset();
          this.addBrtPropTypeMapModel = new BrtPropTypeMapViewModel();
          super.getToastr().success("عملیات ثبت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  updateBrtPropTypeMap(brtPropTypeMapViewModel: BrtPropTypeMapViewModel) {
    this.problemDetail = null;
    super.setIsLoading(true);
    this.businessRuleManagement.updateBrtPropTypeMap(this.brtIdFromUrl, brtPropTypeMapViewModel)
      .subscribe(
        (response) => {
          this.getBrtPropTypeMapList(this.brtIdFromUrl);
          super.getToastr().success("عملیات ویرایش  با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetail = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteBrtPropTypeMap(brtPropTypeMapId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.deleteBrtPropTypeMap(brtPropTypeMapId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getBrtPropTypeMapList(this.brtIdFromUrl);
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  onBrtPropTypeMapSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.saveBrtPropTypeMap(form);
    }
  }



  getBusinessRuleTemplate(brtId: string) {
    super.setIsLoading(true);
    this.businessRuleManagement.getBusinessRuleTemplateList().subscribe(
      (response) => {
        if (response) {
          let businessRuleTemplate = response.filter(x => x.id.toString() == brtId);
          if (businessRuleTemplate.length == 1) {
            this.businessRuleTemplate = businessRuleTemplate[0];
            this.businessRuleTemplate.ruleTypeText = this.getRuleTypeName(this.businessRuleTemplate.ruleType);
          }
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  public getRuleTypeName(id: number): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameById(id);
  }


  handleFilter(value) {
    this.mediatorListFiltered = this.mediatorList.filter((s) => s.nameAndNameSpaceText.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

}

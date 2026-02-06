import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm, Validators, FormArray } from "@angular/forms";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { Subscription, Subject } from "rxjs";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../shared/common/utility";
import { ToastrService } from "ngx-toastr";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { BusinessRuleManagement } from "../businessRule.management";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { BaseComponent } from "../../../../shared/base.component";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { BusinessRuleModel } from "../../../../shared/models/businessRule/br/businessRuleModel";
import { promise } from "protractor";
import { businessRuleItemModel } from "../../../../shared/models/businessRule/br/businessRuleItemModel";
import { process, State, GroupResult, groupBy } from "@progress/kendo-data-query";
import { BusinessRuleInputOutputAssembly } from "../../../../shared/models/businessRule/br/businessRuleInputOutputAssembly";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { BusinessRuleTemplatePropModel } from "../../../../shared/models/businessRule/br/businessRuleTemplatePropModel";
import { BusinessRuleTemplatePropTypeOperatorModel } from "../../../../shared/models/businessRule/br/businessRuleTemplatePropTypeOperatorModel";
import { BusinessRuleItemInputPlace } from "../../../../shared/models/enum/businessRuleItemInputPlace";
import { EnumModel } from "../../../../shared/models/enum.model";
import { BusinessRuleServiceModel } from "../../../../shared/models/businessRule/br/businessRuleServiceModel";
import { BusinessRuleInternalModel } from "../../../../shared/models/businessRule/br/businessRuleInternalModel";
import { BusinessRuleTemplatePropServiceModel } from "../../../../shared/models/businessRule/br/businessRuleTemplatePropServiceModel";
import { HttpContentType } from "../../../../shared/models/enum/httpContentType";
import { PageChangeEvent, RowClassArgs } from "@progress/kendo-angular-grid";
import { businessRuleItemServiceModel } from "../../../../shared/models/businessRule/br/businessRuleItemServiceModel";
import { BusinessRuleItemInternalModel } from "../../../../shared/models/businessRule/br/businessRuleItemInternalModel";
import { BusinessRuleTemplatePropTypeInternalModel } from "../../../../shared/models/businessRule/br/businessRuleTemplatePropTypeInternalModel";
import { forEach } from "@angular/router/src/utils/collection";
import { BusinessRuleTypeEnum } from "../../../../shared/models/enum/businessRuleType.enum";
import { Messages } from "../../../../shared/common/constItems";

@Component({
  selector: 'app-businessRuleItem',
  templateUrl: './businessRuleItem.component.html',
  styleUrls: ['./modal.component.css']
})

export class BusinessRuleItemComponent extends BaseComponent implements OnInit {
  public componentName: string = "BusinessRuleItem";

  constructor(
    private sharedData: SharedDataService,
    private businessRuleManager: BusinessRuleManagement,
    private router: Router,
    private toasterPara: ToastrService,
    private route: ActivatedRoute,
    languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
  }

  //#region Props

  public userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public fromUrlBusinessRuleId: string = "";
  public formGroup: FormGroup;
  public businessRule: BusinessRuleModel;
  public businessRuleService: BusinessRuleServiceModel;
  public problemDetailBusinessRuleItemService: ProblemDetail;
  public loadData: Promise<boolean>;
  public businessRuleItems: businessRuleItemModel[];
  public inputsData: GroupResult[];
  public inputDataSelectValue: BusinessRuleInputOutputAssembly;
  public kendoConsts: KendoConsts = new KendoConsts();
  public editedRowIndexService: number;
  public gridDataService: any[];
  public editDataItemPropService: BusinessRuleTemplatePropServiceModel;
  public showEditDialogService: boolean = false;
  public showEditDialogInternal: boolean = false;
  public itemInputSelectValue: EnumModel;
  public itemInputList: EnumModel[];
  public itemInputSwitch: string;
  public clientEntityData: BusinessRuleInputOutputAssembly[];
  public clientEntityDataFilter: BusinessRuleInputOutputAssembly[];
  public clientEntitySelectValue: BusinessRuleInputOutputAssembly;
  public httpContentTypeList: EnumModel[];

  public displayDeleteConfirmationBoxService: boolean = false;
  public businessRuleItemIdForDelete: string;
  public isVisiblePanelService: boolean = false;
  public problemInsertBusinessRuleItemInternal: ProblemDetail;
  public isVisiblePanelInternal: boolean = false;
  public isVisiblePanelOutPutFilter: boolean = false;
  public propTypes: BusinessRuleTemplatePropTypeInternalModel[];
  public propTypeSelectValue: BusinessRuleTemplatePropTypeInternalModel;
  public operators: BusinessRuleTemplatePropTypeOperatorModel[];
  public operatorSelectValue: BusinessRuleTemplatePropTypeOperatorModel;
  public operatorSwitch: string;
  public gridInternalTemplate: any[];
  public editedRowIndexInternalTemplate: number;
  public showEditDialogInternalTemplate: boolean = false;
  public businessRuleInternal: BusinessRuleInternalModel;
  public businessRuleItemInsertModel: BusinessRuleItemInternalModel = new BusinessRuleItemInternalModel();
  public editDataItemInternal: BusinessRuleItemInternalModel = new BusinessRuleItemInternalModel();
  public itemInputSelectValueEdit: EnumModel;
  public itemInputSwitchEdit: string;
  public inputDataSelectValueEdit: BusinessRuleInputOutputAssembly;
  public clientEntitySelectValueEdit: BusinessRuleInputOutputAssembly;
  public operatorSelectValueEdit: BusinessRuleTemplatePropTypeOperatorModel;
  public operatorSwitchEdit: string;
  public propTypeSelectValueEdit: BusinessRuleTemplatePropTypeInternalModel;


  //OutPutFilter
  public outPutFiltersData: GroupResult[];
  public outPutFilterDataSelectValue: BusinessRuleInputOutputAssembly;
  public editedRowIndexOutPutFilterTemplate: number;
  public showEditDialogOutPutFilterTemplate: boolean = false;
  public businessRuleOutPutFilter: BusinessRuleInternalModel;
  public editDataItemOutPutFilter: BusinessRuleItemInternalModel = new BusinessRuleItemInternalModel();
  public gridOutPutFilterTemplate: any[];
  public inputDataSelectValue2: BusinessRuleInputOutputAssembly;
  public clientEntitySelectValue2: BusinessRuleInputOutputAssembly;
  public outPutFilterValue1: string;
  public outPutFilterValue2: string;
  public deletePathList: string[];
  public problemInsertBusinessRuleItemOutPutFilter: ProblemDetail;
  public outPutFilterDataSelectValueEdit: BusinessRuleInputOutputAssembly;
  public inputDataSelectValueEdit2: BusinessRuleInputOutputAssembly;
  public clientEntitySelectValueEdit2: BusinessRuleInputOutputAssembly;
  public businessRuleItemOutPutFilterInsertModel: BusinessRuleItemInternalModel = new BusinessRuleItemInternalModel();


  //#endregion

  //#region Init
  ngOnInit() {
    this.sharedData.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.route.params.subscribe((param: Params) => {
      this.fromUrlBusinessRuleId = param['id'];
    });

    this.getBusinessRuleItemList();
    this.itemInputList = BusinessRuleItemInputPlace.getInputPlaceList();
    this.httpContentTypeList = HttpContentType.getHttpContentTypeList();
    setState(this);

  }

  getBusinessRuleItemList() {
    super.setIsLoading(true);
    this.loadData = Promise.resolve(false);
    this.businessRuleManager.getBusinessRuleItems(this.fromUrlBusinessRuleId)
      .subscribe(
        (response) => {
          this.businessRule = null;
          if (response) {
            this.businessRule = response;
            if (this.businessRule.inputs != null) {
              this.inputsData = groupBy<any>(this.businessRule.inputs, [{ field: 'parentName' }]);
            }
            if (this.businessRule.outPuts != null) {
              this.outPutFiltersData = groupBy<any>(this.businessRule.outPuts, [{ field: 'parentName' }]);
            }

            this.clientEntityData = this.businessRule.clientEntity;

            if (this.businessRule.ruleType == "ServiceOriented") {
              this.businessRuleService = response as BusinessRuleServiceModel;
              this.loadItemsService();
              this.isVisiblePanelService = true;
              this.isVisiblePanelOutPutFilter = false;
              this.isVisiblePanelInternal = false;
            }
            else if (this.businessRule.ruleType == "Internal") {
              this.businessRuleInternal = response as BusinessRuleInternalModel;
              this.loadItemsInternalTemplate();
              this.isVisiblePanelService = false;
              this.isVisiblePanelOutPutFilter = false;
              this.isVisiblePanelInternal = true;
            }
            else if (this.businessRule.ruleType == "OutPutFilter") {
              this.businessRuleOutPutFilter = response as BusinessRuleInternalModel;
              this.loadItemsOutPutFilterTemplate();
              this.isVisiblePanelService = false;
              this.isVisiblePanelInternal = false;
              this.isVisiblePanelOutPutFilter = true;
              if (!this.itemInputList.find(item => item.id == BusinessRuleItemInputPlace.Static))
                this.itemInputList.push(new EnumModel(BusinessRuleItemInputPlace.Static, "Static"));
            }


            this.loadData = Promise.resolve(true);
            super.setIsLoading(false);
          }

        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  public getInputPlaceNameById(id: number, isOutputFilter: boolean = false): string {
    return BusinessRuleItemInputPlace.getInputPlaceById(id, isOutputFilter).name;
  }

  getNotFoundTypeMsg(path: string) {
    return path ? Messages.notFoundType + " " + path : Messages.notFoundType;
  }


  public getInputSelectorByPath(inputPlaceId: number, path: string, selector: string): string {

    let inputPlace = this.getInputPlaceNameById(inputPlaceId);

    if (inputPlace == "Body") {
      return (this.businessRule.inputs && this.businessRule.inputs.find(f => f.path == path)) ? this.businessRule.inputs.find(f => f.path == path).fullName : this.getNotFoundTypeMsg(path);
    }
    else if (inputPlace == "ClientEntity") {
      return this.businessRule.clientEntity.find(f => f.path == path).fullName;
    }
    else {
      return selector;
    }
  }

  public getOutPutFilterSelectorByPath(path: string): string {
    return (this.businessRule.outPuts && this.businessRule.outPuts.find(f => f.path == path)) ? this.businessRule.outPuts.find(f => f.path == path).fullName : this.getNotFoundTypeMsg(path);
  }


  public getBusinessRuleTypeNameByEnum(enumString: string): string {
    return BusinessRuleTypeEnum.getBusinessRuleTypeNameByEnum(enumString);
  }

  onItemInputValueChange(dataItem) {
    this.RestFormStepOne();
    this.itemInputSwitch = this.itemInputSelectValue != undefined ? this.itemInputSelectValue.name : undefined;
  }

  onItemInputFilterValueChange(dataItem) {
    this.RestFormStepOneFilter();
    this.itemInputSwitch = this.itemInputSelectValue != undefined ? this.itemInputSelectValue.name : undefined;
  }


  onItemInputEditValueChange(dataItem) {
    this.RestFormStepOne();
    this.itemInputSwitchEdit = this.itemInputSelectValueEdit != undefined ? this.itemInputSelectValueEdit.name : undefined;
  }

  RestFormStepOne() {
    this.clientEntitySelectValue = undefined;
    this.inputDataSelectValue = undefined;
    this.itemInputSwitch = undefined;
    this.RestFormSteptwo()
    this.businessRuleItemInsertModel.inputSelectorString = undefined;
  }

  RestFormStepOneFilter() {
    //this.clientEntitySelectValue = undefined;
    //this.inputDataSelectValue = undefined;
    this.itemInputSwitch = undefined;
    //this.itemInputSelectValue = undefined;
    this.RestFormSteptwoFilter()
    //this.businessRuleItemInsertModel.inputSelectorString = undefined;
  }

  RestFormSteptwo() {
    this.propTypeSelectValue = undefined;
    this.RestFormStepThree()
  }

  RestFormSteptwoFilter() {
    this.propTypeSelectValue = undefined;
    this.RestFormStepThreeFilter()
  }

  RestFormStepThree() {
    this.operators = undefined;
    this.operatorSelectValue = undefined;
    this.operatorSwitch = undefined;
    let temp = this.businessRuleItemInsertModel.inputSelectorString;
    this.businessRuleItemInsertModel = new BusinessRuleItemInternalModel();
    this.businessRuleItemInsertModel.inputSelectorString = temp;
  }

  RestFormStepThreeFilter() {
    this.operators = undefined;
    this.operatorSelectValue = undefined;
    this.operatorSwitch = undefined;
    this.inputDataSelectValue = undefined;
    this.inputDataSelectValue2 = undefined;
    this.clientEntitySelectValue = undefined;
    this.clientEntitySelectValue2 = undefined;
    this.outPutFilterValue1 = undefined;
    this.outPutFilterValue2 = undefined;
    //let temp = this.businessRuleItemInsertModel.inputSelectorString;
    //this.businessRuleItemInsertModel = new BusinessRuleItemInternalModel();
    //this.businessRuleItemInsertModel.inputSelectorString = temp;
  }

  onBodyInputValueChange(dataItem) {
    this.RestFormSteptwo();
  }


  onOutPutFilterDataSelectValueChange(dataItem) {
    this.RestFormSteptwoFilter();
    this.businessRuleItemOutPutFilterInsertModel.deletePath = "";
    this.deletePathList = this.getDeletePathList(this.outPutFilterDataSelectValue);
  }

  getDeletePathList(outPutFilterDataSelectValue: BusinessRuleInputOutputAssembly): string[] {
    let result: string[] = [];
    let list = outPutFilterDataSelectValue.path.split(".");
    let tempStr = "";
    list.forEach(item => {
      tempStr += item;
      result.push(tempStr);
      tempStr += ".";
    })

    return result ;
  }


  onClientValueChange(dataItem) {
    this.RestFormSteptwo();
  }

  onChangeInputSelectorString(data) {
    if (data == null || data == "")
      this.RestFormSteptwo();
  }

  onChangeOutPutFilterInputSelectorString(data) {
    if (data == null || data == "")
      this.RestFormSteptwoFilter();
  }

  onItemPropTypeValueChange(dataItem) {
    this.RestFormStepThree();
    if (this.propTypeSelectValue != undefined)
      this.operators = this.propTypeSelectValue.operators;
  }

  onOperatorValueChange(dataItem) {
    this.operatorSwitch = this.operatorSelectValue != undefined ? this.operatorSelectValue.inputType : undefined;
  }

  onOperatorEditValueChange(dataItem) {
    this.operatorSwitchEdit = this.operatorSelectValueEdit != undefined ? this.operatorSelectValueEdit.inputType : undefined;
  }

  handleFilterPropTypes(value) {
    this.propTypes = this.businessRuleInternal.propTypes.filter((s) => s.typeTitle.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleFilterBodyInput(value) {
    if (this.businessRule.inputs) {
      let filter = this.businessRule.inputs.filter(f => f.fullName.toLowerCase().indexOf(value.toLowerCase()) !== -1)
      this.inputsData = groupBy<any>(filter, [{ field: 'parentName' }])
    }
  }

  handleFilterBodyOutPutFilter(value) {
    if (this.businessRuleOutPutFilter.outPuts) {
      let filter = this.businessRule.outPuts.filter(f => f.fullName.toLowerCase().indexOf(value.toLowerCase()) !== -1)
      this.outPutFiltersData = groupBy<any>(filter, [{ field: 'parentName' }])

      this.editDataItemOutPutFilter.deletePath = "";
      this.deletePathList = this.getDeletePathList(this.outPutFilterDataSelectValue);
    }
  }


  handleFilterClientEntity(value) {
    this.clientEntityData = this.businessRule.clientEntity.filter((s) => s.fullName.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

  //#endregion

  //#region Check Access

  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedData.getUserAccessList().subscribe(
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
      this.HasDeleteAccess = true;
      this.HasUpdateAccess = true;

    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("InsertOrUpdateItem") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("InsertOrUpdateItem") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteBusinessRuleItem") > -1)
      this.HasDeleteAccess = true;
  }
  //#endregion

  //#region Service

  public stateService: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItemsService(): void {
    this.resetProblemDetailsService();
    this.dataStateChangeService(this.stateService);
  }

  resetProblemDetailsService() {
    this.problemDetailBusinessRuleItemService = null;
    this.editedRowIndexService = undefined;
    this.showEditDialogService = false;
    this.itemInputSwitch = undefined;
    this.businessRuleItemIdForDelete = null;
  }

  onNoConfirmClickedService() {
    this.resetProblemDetailsService();
  }

  onYesConfirmClickedService() {

    if (this.itemInputSelectValue == undefined) {
      super.getToastr().error("محل ورودی را انتخاب نمایید", "");
      return;
    }

    if (this.itemInputSelectValue.name == "Body" && this.inputDataSelectValue != undefined)
      this.editDataItemPropService.item.inputSelectorString = this.inputDataSelectValue.path;

    else if (this.itemInputSelectValue.name == "ClientEntity" && this.clientEntitySelectValue != undefined)
      this.editDataItemPropService.item.inputSelectorString = this.clientEntitySelectValue.path;

    else if (this.editDataItemPropService.item.inputSelectorString == undefined) {
      super.getToastr().error("ورودی را انتخاب نمایید", "");
      return;
    }

    super.setIsLoading(true);
    this.editDataItemPropService.item.inputPlace = this.itemInputSelectValue.id;
    this.editDataItemPropService.item.brtPropId = this.editDataItemPropService.guid;
    this.editDataItemPropService.item.businessRuleId = this.fromUrlBusinessRuleId;
    this.businessRuleManager.insertOrUpdateBusinessRuleItem(this.editDataItemPropService.item)
      .subscribe(
        (response) => {
          if (response) {
            this.getBusinessRuleItemList();
          }
          super.setIsLoading(false);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  public dataStateChangeService(state): void {
    this.stateService = state;
    saveState(this);
    this.gridDataService = process(cloneObject(this.businessRuleService.props), this.stateService) as any;
  }

  public pageChangeService(event: PageChangeEvent): void {
    this.stateService.skip = event.skip;
    this.loadItemsService();
  }

  rowCallBackSetStyle(context: RowClassArgs) {
    if (context.dataItem.item == null)
      return { uncomplete: true };
    else
      return { complete: true };
  }

  public editHandlerService({ sender, rowIndex, dataItem }) {


    this.editedRowIndexService = rowIndex;
    this.editDataItemPropService = cloneObject(this.businessRuleService.props.find(f => f.guid == dataItem.guid));//cloneObject(this.businessRuleService.props[this.editedRowIndexService]);
    if (this.editDataItemPropService.item == null)
      this.editDataItemPropService.item = new businessRuleItemServiceModel();

    this.itemInputSelectValue = BusinessRuleItemInputPlace.getInputPlaceById(this.editDataItemPropService.item.inputPlace);

    if (this.itemInputSelectValue != null && this.itemInputSelectValue != undefined && this.itemInputSelectValue.id != -1) {
      this.itemInputSwitch = this.itemInputSelectValue.name;
      if (this.itemInputSelectValue.name == "Body") {

        this.inputDataSelectValue = this.businessRuleService.inputs ? this.businessRuleService.inputs.find(f => f.path == this.editDataItemPropService.item.inputSelectorString) : null;
        if (!this.inputDataSelectValue || (dataItem.inputSelectorString && dataItem.inputSelectorString.indexOf(Messages.notFoundType) > -1)) {
          super.getToastr().error(Messages.notFoundType, "");
          return;
        }

      }
      else if (this.itemInputSelectValue.name == "ClientEntity") {

        this.clientEntitySelectValue = this.businessRuleService.clientEntity.find(f => f.path == this.editDataItemPropService.item.inputSelectorString)
      }
    }

    this.showEditDialogService = true;
  }

  public removeHandlerService({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndexService);
    if (!isEditMode) {
      this.resetProblemDetailsService();
      this.displayDeleteConfirmationBoxService = true;
      this.sharedData.putData('آیا از حذف مقادیر ' + dataItem.title + ' اطمینان دارید؟ ');
      if (dataItem.item != null || dataItem.item != undefined)
        this.businessRuleItemIdForDelete = dataItem.item.guid;
    }
  }

  deleteBusinessRuleItem(businessRuleItemId: string) {
    super.setIsLoading(true);
    this.businessRuleManager.deleteBusinessRuleItem(businessRuleItemId, this.fromUrlBusinessRuleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBoxService = false;
        this.getBusinessRuleItemList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBoxService = false;
        super.setIsLoading(false);
      }
    );
  }

  onNoConfirmClickedDeleteService() {
    this.businessRuleItemIdForDelete = "";
    this.displayDeleteConfirmationBoxService = false;
  }

  onYesConfirmClickedDeleteService() {
    if (this.businessRuleItemIdForDelete == null) {
      super.getToastr().error("موردی یافت نشد.", "");
      this.displayDeleteConfirmationBoxService = false;
    }
    else
      this.deleteBusinessRuleItem(this.businessRuleItemIdForDelete);
  }

  //#endregion

  //#region Internal

  public stateInternalTemplate: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  resetProblemDetailsInternalTemplate() {
    this.editedRowIndexInternalTemplate = undefined;
    this.showEditDialogInternalTemplate = false;
    this.onItemPropTypeValueChange(null);
  }


  resetProblemDetailsInternalEdit() {
    this.editedRowIndexInternalTemplate = undefined;
    this.itemInputSelectValueEdit = undefined;
    this.itemInputSwitchEdit = undefined;
    this.inputDataSelectValueEdit = undefined;
    this.clientEntitySelectValueEdit = undefined;
    this.operatorSelectValueEdit = undefined;
    this.operatorSwitchEdit = undefined;
    this.propTypeSelectValueEdit = undefined;
    this.editDataItemInternal = new BusinessRuleItemInternalModel();
    this.showEditDialogInternalTemplate = false;
    this.dataStateInternalTemplate(this.stateInternalTemplate);
  }

  private loadItemsInternalTemplate(): void {

    this.propTypes = this.businessRuleInternal.propTypes;
    this.resetProblemDetailsInternalTemplate();
    this.dataStateInternalTemplate(this.stateInternalTemplate);
  }

  public dataStateInternalTemplate(state): void {
    this.stateInternalTemplate = state;
    saveState(this);
    this.gridInternalTemplate = process(cloneObject(this.businessRuleInternal.items), this.stateInternalTemplate) as any;
  }

  public pageChangeInternalTemplate(event: PageChangeEvent): void {
    this.stateInternalTemplate.skip = event.skip;
    this.loadItemsInternalTemplate();
  }

  public editHandlerInternalTemplate({ sender, rowIndex, dataItem }) {

    let inputSelector = this.getInputSelectorByPath(dataItem.inputPlace, dataItem.inputSelectorString, dataItem.inputSelectorString);
    if (!inputSelector || inputSelector.indexOf(Messages.notFoundType) > -1) {
      super.getToastr().error(Messages.notFoundType, "");
      return;
    }


    this.editedRowIndexInternalTemplate = rowIndex;
    this.editDataItemInternal = cloneObject(this.businessRuleInternal.items.find(f => f.guid == dataItem.guid))//cloneObject(this.businessRuleInternal.items[this.editedRowIndexInternalTemplate]);
    this.itemInputSelectValueEdit = BusinessRuleItemInputPlace.getInputPlaceById(this.editDataItemInternal.inputPlace);
    this.itemInputSwitchEdit = this.itemInputSelectValueEdit.name;

    switch (this.itemInputSwitchEdit) {
      case "Body": {
        this.inputDataSelectValueEdit = this.businessRuleInternal.inputs ? this.businessRuleInternal.inputs.find(f => f.path == this.editDataItemInternal.inputSelectorString) : null;
        break;
      }
      case "ClientEntity": {
        this.clientEntitySelectValueEdit = this.businessRuleInternal.clientEntity.find(f => f.path == this.editDataItemInternal.inputSelectorString);
        break;
      }
    }

    this.propTypes = this.businessRuleInternal.propTypes;

    let flag = false;
    for (let i = 0; i < this.businessRuleInternal.propTypes.length; i++) {
      for (let j = 0; j < this.businessRuleInternal.propTypes[i].operators.length; j++) {
        if (this.businessRuleInternal.propTypes[i].operators[j].guid == this.editDataItemInternal.operator.guid) {
          flag = true;
          this.operators = this.businessRuleInternal.propTypes[i].operators;
          break;
        }
      }
      if (flag) {
        this.propTypeSelectValueEdit = this.businessRuleInternal.propTypes[i];
        break;
      }
    }

    if (!flag) {
      super.getToastr().error("نوع داده ای " + this.editDataItemInternal.operator.typeName + " در قالب قوانین یافت نشد. ", "");
      return;
    }

    this.operatorSelectValueEdit = this.operators.find(f => f.guid == this.editDataItemInternal.brtPropOperatorId)
    this.operatorSwitchEdit = this.operatorSelectValueEdit.inputType;

    switch (this.operatorSwitchEdit) {
      case "Double": {
        let arr = this.editDataItemInternal.expectedValue.split(",");
        this.editDataItemInternal.expectedValueDoubleFirst = arr[0];
        this.editDataItemInternal.expectedValueDoubleSecond = arr[1];
        break;
      }
      case "List": {
        this.editDataItemInternal.expectedValueList = this.editDataItemInternal.expectedValue;
        break;
      }
    }

    this.showEditDialogInternalTemplate = true;
  }

  onNoConfirmClickedInternalTemplate() {
    this.resetProblemDetailsInternalEdit();
  }

  onYesConfirmClickedInternalTemplate() {

    if (this.itemInputSelectValueEdit == undefined) {
      super.getToastr().error("محل ورودی را انتخاب نمایید", "");
      return;
    }

    if (this.operatorSwitchEdit == undefined) {
      super.getToastr().error("نوع شرط را انتخاب نمایید", "");
      return;
    }

    switch (this.operatorSwitchEdit) {
      case "Double": {
        if (this.editDataItemInternal.expectedValueDoubleFirst == undefined || this.editDataItemInternal.expectedValueDoubleSecond == undefined) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط را وارد نمایید", "");
          return;
        }
        else if (this.editDataItemInternal.expectedValueDoubleFirst == this.editDataItemInternal.expectedValueDoubleSecond) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط نباید یکسان باشد", "");
          return;
        }
        else
          this.editDataItemInternal.expectedValue = this.editDataItemInternal.expectedValueDoubleFirst + "," + this.editDataItemInternal.expectedValueDoubleSecond;
        break;
      }
      case "List": {
        if (this.editDataItemInternal.expectedValueList == undefined) {
          super.getToastr().error("لیست شرط را تکمیل نمایید", "");
          return;
        }
        else
          this.editDataItemInternal.expectedValue = this.editDataItemInternal.expectedValueList;
        break;
      }
      default: {
        if (this.editDataItemInternal.expectedValue == undefined || this.editDataItemInternal.expectedValue == "") {
          super.getToastr().error("مقدار شرط را وارد نمایید", "");
          return;
        }
        break;
      }
    }

    if (this.itemInputSelectValueEdit.name == "Body" && this.inputDataSelectValueEdit != undefined)
      this.editDataItemInternal.inputSelectorString = this.inputDataSelectValueEdit.path;

    else if (this.itemInputSelectValueEdit.name == "ClientEntity" && this.clientEntitySelectValueEdit != undefined)
      this.editDataItemInternal.inputSelectorString = this.clientEntitySelectValueEdit.path;

    else if (this.editDataItemInternal.inputSelectorString == undefined) {
      super.getToastr().error("ورودی را انتخاب نمایید", "");
      return;
    }

    super.setIsLoading(true);
    this.editDataItemInternal.inputPlace = this.itemInputSelectValueEdit.id;
    this.editDataItemInternal.businessRuleId = this.fromUrlBusinessRuleId;
    this.editDataItemInternal.brtPropOperatorId = this.operatorSelectValueEdit.guid;

    this.businessRuleManager.insertOrUpdateBusinessRuleItem(this.editDataItemInternal)
      .subscribe(
        (response) => {
          if (response) {
            this.resetProblemDetailsInternalEdit();
            this.getBusinessRuleItemList();
          }
          super.setIsLoading(false);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );

  }

  addBusinessRuleItem() {
    if (this.itemInputSelectValue == undefined) {
      super.getToastr().error("محل ورودی را انتخاب نمایید", "");
      return;
    }

    if (this.operatorSwitch == undefined) {
      super.getToastr().error("نوع شرط را انتخاب نمایید", "");
      return;
    }

    switch (this.operatorSwitch) {
      case "Double": {
        if (this.businessRuleItemInsertModel.expectedValueDoubleFirst == undefined || this.businessRuleItemInsertModel.expectedValueDoubleSecond == undefined) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط را وارد نمایید", "");
          return;
        }
        else if (this.businessRuleItemInsertModel.expectedValueDoubleFirst == this.businessRuleItemInsertModel.expectedValueDoubleSecond) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط نباید یکسان باشد", "");
          return;
        }
        else
          this.businessRuleItemInsertModel.expectedValue = this.businessRuleItemInsertModel.expectedValueDoubleFirst + "," + this.businessRuleItemInsertModel.expectedValueDoubleSecond;
        break;
      }
      case "List": {
        if (this.businessRuleItemInsertModel.expectedValueList == undefined) {
          super.getToastr().error("لیست شرط را تکمیل نمایید", "");
          return;
        }
        else
          this.businessRuleItemInsertModel.expectedValue = this.businessRuleItemInsertModel.expectedValueList;
        break;
      }
      default: {
        if (this.businessRuleItemInsertModel.expectedValue == undefined || this.businessRuleItemInsertModel.expectedValue == "") {
          super.getToastr().error("مقدار شرط را وارد نمایید", "");
          return;
        }
        break;
      }
    }

    if (this.itemInputSelectValue.name == "Body" && this.inputDataSelectValue != undefined)
      this.businessRuleItemInsertModel.inputSelectorString = this.inputDataSelectValue.path;

    else if (this.itemInputSelectValue.name == "ClientEntity" && this.clientEntitySelectValue != undefined)
      this.businessRuleItemInsertModel.inputSelectorString = this.clientEntitySelectValue.path;

    else if (this.businessRuleItemInsertModel.inputSelectorString == undefined) {
      super.getToastr().error("ورودی را انتخاب نمایید", "");
      return;
    }

    super.setIsLoading(true);
    this.businessRuleItemInsertModel.inputPlace = this.itemInputSelectValue.id;
    this.businessRuleItemInsertModel.businessRuleId = this.fromUrlBusinessRuleId;
    this.businessRuleItemInsertModel.brtPropOperatorId = this.operatorSelectValue.guid;

    this.businessRuleManager.insertOrUpdateBusinessRuleItem(this.businessRuleItemInsertModel)
      .subscribe(
        (response) => {
          if (response) {
            this.getBusinessRuleItemList();
          }
          super.setIsLoading(false);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );

  }

  onBusinessRuleItemSubmit(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndexInternalTemplate);
    if (isFormValid && !isEditMode) {
      this.addBusinessRuleItem()
    }
    else {
      super.getToastr().error("فیلد های ستاره دار را تکمیل نمایید", "");
    }
  }


  public removeHandlerInternal({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndexInternalTemplate);
    if (!isEditMode) {
      this.resetProblemDetailsInternalTemplate();
      this.displayDeleteConfirmationBoxService = true;

      let itemInputSwitchEdit = BusinessRuleItemInputPlace.getInputPlaceById(dataItem.inputPlace).name;
      let field: string = dataItem.inputSelectorString;
      switch (itemInputSwitchEdit) {
        case "Body": {
          field = (this.businessRuleInternal.inputs && this.businessRuleInternal.inputs.find(f => f.path == dataItem.inputSelectorString)) ? this.businessRuleInternal.inputs.find(f => f.path == dataItem.inputSelectorString).fullName : this.getNotFoundTypeMsg(dataItem.inputSelectorString);
          break;
        }
        case "ClientEntity": {
          field = this.businessRuleInternal.clientEntity.find(f => f.path == dataItem.inputSelectorString).fullName;
          break;
        }
      }


      this.sharedData.putData('آیا از حذف شرط ' + dataItem.operator.title + ' روی ' + field + ' اطمینان دارید؟ ');
      if (dataItem != null || dataItem != undefined)
        this.businessRuleItemIdForDelete = dataItem.guid;
    }
  }

  //#endregion

  //#region OutPutFilter

  public stateOutPutFilterTemplate: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  resetProblemDetailsOutPutFilterTemplate() {
    this.editedRowIndexOutPutFilterTemplate = undefined;
    this.showEditDialogOutPutFilterTemplate = false;
    this.onItemPropTypeValueChange(null);
  }


  resetProblemDetailsOutPutFilterEdit() {
    this.editedRowIndexOutPutFilterTemplate = undefined;
    this.itemInputSelectValueEdit = undefined;
    this.itemInputSwitchEdit = undefined;
    this.inputDataSelectValueEdit = undefined;
    this.clientEntitySelectValueEdit = undefined;
    this.operatorSelectValueEdit = undefined;
    this.operatorSwitchEdit = undefined;
    this.propTypeSelectValueEdit = undefined;
    this.editDataItemOutPutFilter = new BusinessRuleItemInternalModel();
    this.showEditDialogOutPutFilterTemplate = false;
    this.dataStateOutPutFilterTemplate(this.stateOutPutFilterTemplate);
  }

  private loadItemsOutPutFilterTemplate(): void {
    this.propTypes = this.businessRuleOutPutFilter.propTypes;
    this.resetProblemDetailsOutPutFilterTemplate();
    this.dataStateOutPutFilterTemplate(this.stateOutPutFilterTemplate);
  }

  public dataStateOutPutFilterTemplate(state): void {
    this.stateOutPutFilterTemplate = state;
    saveState(this);
    this.gridOutPutFilterTemplate = process(cloneObject(this.businessRuleOutPutFilter.items), this.stateOutPutFilterTemplate) as any;
  }

  public pageChangeOutPutFilterTemplate(event: PageChangeEvent): void {
    this.stateOutPutFilterTemplate.skip = event.skip;
    this.loadItemsOutPutFilterTemplate();
  }

  public editHandlerOutPutFilterTemplate({ sender, rowIndex, dataItem }) {

    this.editedRowIndexOutPutFilterTemplate = rowIndex;
    this.editDataItemOutPutFilter = cloneObject(this.businessRuleOutPutFilter.items.find(f => f.guid == dataItem.guid)); //cloneObject(this.businessRuleOutPutFilter.items[this.editedRowIndexOutPutFilterTemplate]);
    this.itemInputSelectValueEdit = BusinessRuleItemInputPlace.getInputPlaceById(this.editDataItemOutPutFilter.inputPlace, true);
    this.itemInputSwitchEdit = this.itemInputSelectValueEdit.name;

    this.outPutFilterDataSelectValueEdit = this.businessRuleOutPutFilter.outPuts ? this.businessRuleOutPutFilter.outPuts.find(f => f.path == this.editDataItemOutPutFilter.inputSelectorString) : null;

    if (!this.outPutFilterDataSelectValueEdit) {
      super.getToastr().error(Messages.notFoundType, "");
      return;
    }

    this.deletePathList = this.getDeletePathList(this.outPutFilterDataSelectValueEdit);



    this.propTypes = this.businessRuleOutPutFilter.propTypes;

    let flag = false;
    for (let i = 0; i < this.businessRuleOutPutFilter.propTypes.length; i++) {
      for (let j = 0; j < this.businessRuleOutPutFilter.propTypes[i].operators.length; j++) {
        if (this.businessRuleOutPutFilter.propTypes[i].operators[j].guid == this.editDataItemOutPutFilter.operator.guid) {
          flag = true;
          this.operators = this.businessRuleOutPutFilter.propTypes[i].operators;
          break;
        }
      }
      if (flag) {
        this.propTypeSelectValueEdit = this.businessRuleOutPutFilter.propTypes[i];
        break;
      }
    }

    if (!flag) {
      super.getToastr().error("نوع داده ای " + this.editDataItemOutPutFilter.operator.typeName + " در قالب قوانین یافت نشد. ", "");
      return;
    }

    this.operatorSelectValueEdit = this.operators.find(f => f.guid == this.editDataItemOutPutFilter.brtPropOperatorId)
    this.operatorSwitchEdit = this.operatorSelectValueEdit.inputType;

    switch (this.operatorSwitchEdit) {
      case "Double": {
        let arr = this.editDataItemOutPutFilter.expectedValue.split(",");
        this.editDataItemOutPutFilter.expectedValueDoubleFirst = arr[0];
        this.editDataItemOutPutFilter.expectedValueDoubleSecond = arr[1];
        switch (this.itemInputSwitchEdit) {
          case "Body": {
            this.inputDataSelectValueEdit = this.businessRuleOutPutFilter.inputs ? this.businessRuleOutPutFilter.inputs.find(f => f.path == arr[0]) : null;
            this.inputDataSelectValueEdit2 = this.businessRuleOutPutFilter.inputs ? this.businessRuleOutPutFilter.inputs.find(f => f.path == arr[1]) : null;
            break;
          }
          case "ClientEntity": {
            this.clientEntitySelectValueEdit = this.businessRuleOutPutFilter.clientEntity.find(f => f.path == arr[0]);
            this.clientEntitySelectValueEdit2 = this.businessRuleOutPutFilter.clientEntity.find(f => f.path == arr[1]);
            break;
          }
          default:
            {
              this.outPutFilterValue1 = arr[0];
              this.outPutFilterValue2 = arr[1];
            }
        }
        break;
      }
      case "List": {
        this.editDataItemOutPutFilter.expectedValueList = this.editDataItemOutPutFilter.expectedValue;
        break;
      }
      case "Single": {
        switch (this.itemInputSwitchEdit) {
          case "Body": {
            this.inputDataSelectValueEdit = this.businessRuleOutPutFilter.inputs ? this.businessRuleOutPutFilter.inputs.find(f => f.path == this.editDataItemOutPutFilter.expectedValue) : null;
            break;
          }
          case "ClientEntity": {
            this.clientEntitySelectValueEdit = this.businessRuleOutPutFilter.clientEntity.find(f => f.path == this.editDataItemOutPutFilter.expectedValue);
            break;
          }
          default:
            {
              this.outPutFilterValue1 = this.editDataItemOutPutFilter.expectedValue;
            }
        }

      }
    }

    this.showEditDialogOutPutFilterTemplate = true;
  }

  onNoConfirmClickedOutPutFilterTemplate() {
    this.resetProblemDetailsOutPutFilterEdit();
  }

  onYesConfirmClickedOutPutFilterTemplate() {

    if (this.outPutFilterDataSelectValueEdit == undefined) {
      super.getToastr().error("نام خروجی را انتخاب نمایید", "");
      return;
    }

    if (this.itemInputSelectValueEdit == undefined) {
      super.getToastr().error("محل ورودی را انتخاب نمایید", "");
      return;
    }

    if (this.operatorSwitchEdit == undefined) {
      super.getToastr().error("نوع شرط را انتخاب نمایید", "");
      return;
    }

    if (this.outPutFilterDataSelectValueEdit != undefined)
      this.editDataItemOutPutFilter.inputSelectorString = this.outPutFilterDataSelectValueEdit.path;



    switch (this.operatorSwitchEdit) {
      case "Double": {
        this.getDoubleValueEdit();
        if (this.editDataItemOutPutFilter.expectedValueDoubleFirst == undefined || this.editDataItemOutPutFilter.expectedValueDoubleSecond == undefined) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط را وارد نمایید", "");
          return;
        }
        else if (this.editDataItemOutPutFilter.expectedValueDoubleFirst == this.editDataItemOutPutFilter.expectedValueDoubleSecond) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط نباید یکسان باشد", "");
          return;
        }
        else
          this.editDataItemOutPutFilter.expectedValue = this.editDataItemOutPutFilter.expectedValueDoubleFirst + "," + this.editDataItemOutPutFilter.expectedValueDoubleSecond;
        break;
      }
      case "List": {
        if (this.editDataItemOutPutFilter.expectedValueList == undefined) {
          super.getToastr().error("لیست شرط را تکمیل نمایید", "");
          return;
        }
        else
          this.editDataItemOutPutFilter.expectedValue = this.editDataItemOutPutFilter.expectedValueList;
        break;
      }
      default: {
        this.getOutPutFilterExpectedValueEdit();
        if (this.editDataItemOutPutFilter.expectedValue == undefined || this.editDataItemOutPutFilter.expectedValue == "") {
          super.getToastr().error("مقدار شرط را وارد نمایید", "");
          return;
        }
        break;
      }
    }

    if (this.editDataItemOutPutFilter.deletePath == undefined) {
      super.getToastr().error("مسیر حذف را انتخاب نمایید", "");
      return;
    }



    super.setIsLoading(true);
    this.editDataItemOutPutFilter.inputPlace = this.itemInputSelectValueEdit.id;
    this.editDataItemOutPutFilter.businessRuleId = this.fromUrlBusinessRuleId;
    this.editDataItemOutPutFilter.brtPropOperatorId = this.operatorSelectValueEdit.guid;

    this.businessRuleManager.insertOrUpdateBusinessRuleItem(this.editDataItemOutPutFilter)
      .subscribe(
        (response) => {
          if (response) {
            this.resetProblemDetailsOutPutFilterEdit();
            this.getBusinessRuleItemList();
          }
          super.setIsLoading(false);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );

  }

  addBusinessRuleItemOutPutFilter() {

    if (this.outPutFilterDataSelectValue == undefined) {
      super.getToastr().error("نام خروجی را انتخاب نمایید", "");
      return;
    }

    if (this.itemInputSelectValue == undefined) {
      super.getToastr().error("محل ورودی را انتخاب نمایید", "");
      return;
    }

    if (this.operatorSwitch == undefined) {
      super.getToastr().error("نوع شرط را انتخاب نمایید", "");
      return;
    }


    if (this.outPutFilterDataSelectValue != undefined)
      this.businessRuleItemOutPutFilterInsertModel.inputSelectorString = this.outPutFilterDataSelectValue.path;



    switch (this.operatorSwitch) {
      case "Double": {
        this.getDoubleValue();
        if (this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst == undefined || this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond == undefined) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط را وارد نمایید", "");
          return;
        }
        else if (this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst == this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond) {
          super.getToastr().error("مقادیر فیلد اول و دوم شرط نباید یکسان باشد", "");
          return;
        }
        else
          this.businessRuleItemOutPutFilterInsertModel.expectedValue = this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst + "," + this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond;
        break;
      }
      case "List": {
        if (this.businessRuleItemOutPutFilterInsertModel.expectedValueList == undefined) {
          super.getToastr().error("لیست شرط را تکمیل نمایید", "");
          return;
        }
        else
          this.businessRuleItemOutPutFilterInsertModel.expectedValue = this.businessRuleItemOutPutFilterInsertModel.expectedValueList;
        break;
      }
      default: {
        this.getOutPutFilterExpectedValue();
        if (this.businessRuleItemOutPutFilterInsertModel.expectedValue == undefined || this.businessRuleItemOutPutFilterInsertModel.expectedValue == "") {
          super.getToastr().error("مقدار شرط را وارد نمایید", "");
          return;
        }
        break;
      }
    }

    if (this.businessRuleItemOutPutFilterInsertModel.deletePath == undefined) {
      super.getToastr().error("مسیر حذف را انتخاب نمایید", "");
      return;
    }


    super.setIsLoading(true);
    this.businessRuleItemOutPutFilterInsertModel.inputPlace = this.itemInputSelectValue.id;
    this.businessRuleItemOutPutFilterInsertModel.businessRuleId = this.fromUrlBusinessRuleId;
    this.businessRuleItemOutPutFilterInsertModel.brtPropOperatorId = this.operatorSelectValue.guid;

    this.businessRuleManager.insertOrUpdateBusinessRuleItem(this.businessRuleItemOutPutFilterInsertModel)
      .subscribe(
        (response) => {
          if (response) {
            this.getBusinessRuleItemList();
            this.RestFormSteptwoFilter()
            console.log("After Save", this);
          }
          super.setIsLoading(false);
          super.getToastr().success("عملیات با موفقیت انجام شد.", "");
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );

  }

  private getOutPutFilterExpectedValue() {
    this.businessRuleItemOutPutFilterInsertModel.expectedValue == undefined;

    if (this.itemInputSelectValue.name == "Body" && this.inputDataSelectValue != undefined)
      this.businessRuleItemOutPutFilterInsertModel.expectedValue = this.inputDataSelectValue.path;
    else if (this.itemInputSelectValue.name == "ClientEntity" && this.clientEntitySelectValue != undefined)
      this.businessRuleItemOutPutFilterInsertModel.expectedValue = this.clientEntitySelectValue.path;
    else if (this.outPutFilterValue1 != undefined)
      this.businessRuleItemOutPutFilterInsertModel.expectedValue = this.outPutFilterValue1;
  }

  private getOutPutFilterExpectedValueEdit() {
    this.editDataItemOutPutFilter.expectedValue == undefined;

    if (this.itemInputSelectValueEdit.name == "Body" && this.inputDataSelectValueEdit != undefined)
      this.editDataItemOutPutFilter.expectedValue = this.inputDataSelectValueEdit.path;
    else if (this.itemInputSelectValueEdit.name == "ClientEntity" && this.clientEntitySelectValueEdit != undefined)
      this.editDataItemOutPutFilter.expectedValue = this.clientEntitySelectValueEdit.path;
    else if (this.outPutFilterValue1 != undefined)
      this.editDataItemOutPutFilter.expectedValue = this.outPutFilterValue1;
  }


  private getDoubleValue() {
    this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst == undefined;
    this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond == undefined;
    if (this.itemInputSelectValue.name == "Body") {
      if (this.inputDataSelectValue != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst = this.inputDataSelectValue.path;
      if (this.inputDataSelectValue2 != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond = this.inputDataSelectValue2.path;
    }
    else if (this.itemInputSelectValue.name == "ClientEntity") {
      if (this.clientEntitySelectValue != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst = this.clientEntitySelectValue.path;
      if (this.clientEntitySelectValue2 != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond = this.clientEntitySelectValue2.path;
    }
    else {
      if (this.outPutFilterValue1 != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleFirst = this.outPutFilterValue1;

      if (this.outPutFilterValue2 != undefined)
        this.businessRuleItemOutPutFilterInsertModel.expectedValueDoubleSecond = this.outPutFilterValue2;
    }
  }

  private getDoubleValueEdit() {
    this.editDataItemOutPutFilter.expectedValueDoubleFirst == undefined;
    this.editDataItemOutPutFilter.expectedValueDoubleSecond == undefined;
    if (this.itemInputSelectValueEdit.name == "Body") {
      if (this.inputDataSelectValueEdit != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleFirst = this.inputDataSelectValueEdit.path;
      if (this.inputDataSelectValueEdit2 != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleSecond = this.inputDataSelectValueEdit2.path;
    }
    else if (this.itemInputSelectValueEdit.name == "ClientEntity") {
      if (this.clientEntitySelectValueEdit != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleFirst = this.clientEntitySelectValueEdit.path;
      if (this.clientEntitySelectValueEdit2 != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleSecond = this.clientEntitySelectValueEdit2.path;
    }
    else {
      if (this.outPutFilterValue1 != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleFirst = this.outPutFilterValue1;

      if (this.outPutFilterValue2 != undefined)
        this.editDataItemOutPutFilter.expectedValueDoubleSecond = this.outPutFilterValue2;
    }
  }

  onBusinessRuleItemSubmitOutPutFilter(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndexOutPutFilterTemplate);
    if (isFormValid && !isEditMode) {
      this.addBusinessRuleItemOutPutFilter()
    }
    else {
      super.getToastr().error("فیلد های ستاره دار را تکمیل نمایید", "");
    }
  }

  public removeHandlerOutPutFilter({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndexOutPutFilterTemplate);
    if (!isEditMode) {
      this.resetProblemDetailsOutPutFilterTemplate();
      this.displayDeleteConfirmationBoxService = true;

      //let field: string = dataItem.inputSelectorString;
      let field = (this.businessRuleOutPutFilter.outPuts && this.businessRuleOutPutFilter.outPuts.find(f => f.path == dataItem.inputSelectorString)) ? this.businessRuleOutPutFilter.outPuts.find(f => f.path == dataItem.inputSelectorString).fullName : this.getNotFoundTypeMsg(dataItem.inputSelectorString);

      this.sharedData.putData('آیا از حذف شرط ' + dataItem.operator.title + ' روی ' + field + ' اطمینان دارید؟ ');
      if (dataItem != null || dataItem != undefined)
        this.businessRuleItemIdForDelete = dataItem.guid;
    }
  }

  //#endregion
}

import { ApiService } from "../api.service";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { OnInit, Component, ElementRef } from "@angular/core";
import { Subscription } from "rxjs";
import { forEach } from "@angular/router/src/utils/collection";
import { isNullOrUndefined } from "util";
import { EnumValues } from "enum-values";
import { ImportActionStateEnum } from "../../../../../shared/models/enum/importactionstate.enum";
import { BaseComponent } from "../../../../../shared/base.component";
import { ApiCompare, ApiCompareSelect } from "../../../../../shared/models/module/api/apiCompareResponse";
import { cloneObject, handleException, isListEmpty, updateListItem, saveState, setState } from "../../../../../shared/common/utility";
import { ProblemDetail } from "../../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { FormGroup, FormControl, Validators } from "@angular/forms";
import { process, State } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../../shared/common/kendoConsts";
import { PageChangeEvent, SelectableSettings, SelectableMode } from "@progress/kendo-angular-grid";
import { EntityStatusEnum } from "../../../../../shared/models/enum/entityStatus.enum";
import { EditService } from "@progress/kendo-angular-grid/dist/es2015/editing/edit.service";

@Component({
  selector: 'app-compare',
  templateUrl: './compare.component.html',
})

export class CompareComponent extends BaseComponent implements OnInit {
  public componentName: string = "Compare"; 
  public compareList: ApiCompare[];
  public compareListByState: ApiCompareSelect[];
  public compareListByStateFiltered: ApiCompareSelect[];
  public isSelectedAllToggled: boolean = false;

  apiRouteSubscription: Subscription;
  moduleIdFromUrl: number = 0;
  ParamIdFromUrl: number = 0;
  swaggerUrlFromUrl: string;
  public problemDetailEdit: ProblemDetail;
  public compareStateList: ImportActionStateEnum[];
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;

  public checkboxOnly: boolean = false;
  public mode = 'multiple';
  public selectableSettings: SelectableSettings;


  public getIsComponentDirty(): boolean {
    return false;
  }
  public tempCompareList: ApiCompare[];
  public searchInput: string;

  constructor(private ApiService: ApiService, private router: Router, private route: ActivatedRoute, private toasterParametr: ToastrService,
    private languageManagerParamtr: LanguageManagerService, private sharedDataService: SharedDataService) {
    super(toasterParametr, languageManagerParamtr);
  }

  ngOnInit() {
    this.apiRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.compareList = null;
        this.moduleIdFromUrl = param['moduleid']
        const data = sessionStorage.getItem("ImportContent")
        if (!isNullOrUndefined(data)) {
          this.compareList = JSON.parse(data) as ApiCompare[];
          this.tempCompareList = cloneObject(this.compareList);
          //this.compareListByState = this.compareList;
          this.compareListByState = this.convertApiCompare2Selected(this.compareList);
          this.compareListByStateFiltered = this.compareListByState;
          this.compareListByStateFiltered.forEach(item => {
            item.stateText = this.getStateName(item.state);
          });
          this.loadItems();
        }
        sessionStorage.removeItem("ImportContent");
      });
    this.compareStateList = ImportActionStateEnum.getMethodTypeList();
    setState(this);

  }



  //////////////////////////////////////



  public compare(id: number): any {
    return this.compareListByStateFiltered.find(x => x.id === id);
  }


  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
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
    this.dataStateChange(this.state);
  }


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    //let filterClientList = this.compareList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    //this.gridData = process(this.clientList, this.state) as any;
    this.gridData = process(cloneObject(this.compareListByStateFiltered), this.state) as any;
  }




  public cellClickHandler({ sender, rowIndex, columnIndex, dataItem, isEdited }) {
    dataItem.isSelected = !dataItem.isSelected;
    if (dataItem.operationId)
      this.compareListByStateFiltered.find(x => x.operationId === dataItem.operationId).isSelected = dataItem.isSelected;
    else
      this.compareListByStateFiltered[0].isSelected = dataItem.isSelected;
    //this.loadItems();
    //if (!isEdited) {
    //  sender.editCell(rowIndex, columnIndex, this.createFormGroup(dataItem));
    //}
  }



  //////////////////////////////////////

  private isSelectedAllToggle() {
    this.isSelectedAllToggled = !this.isSelectedAllToggled;
    this.compareListByStateFiltered.forEach(item => { item.isSelected = this.isSelectedAllToggled; });
    this.loadItems();
  }


  convertApiCompare2Selected(list: ApiCompare[]): ApiCompareSelect[] {
    let result: ApiCompareSelect[] = [];
    list.forEach(item => {
      let apiCompareSelect: ApiCompareSelect = cloneObject(item);
      result.push(apiCompareSelect);
    });
    return result;
  }

  convertSelected2ApiCompare(list: ApiCompareSelect[]): ApiCompare[] {
    let result: ApiCompare[] = [];
    list.forEach(item => {
      if (item.isSelected) {
        let apiCompare: ApiCompare = cloneObject(item);
        result.push(apiCompare);
      }
    });
    return result;
  }


  submitAll() {
    this.compareList = this.convertSelected2ApiCompare(this.compareListByState);
    if (this.compareList.length > 0) {
      super.setIsLoading(true);
      this.ApiService.confirmActionCompare(this.moduleIdFromUrl, this.compareList)
        .subscribe((response) => {
          super.setIsLoading(false);
          this.router.navigate(['modules/' + this.moduleIdFromUrl + '/apis']);
          super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        }, (error) => {
          this.problemDetailEdit = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
    else
      this.getToastr().error("هیچ سرویسی انتخاب نشده است.");

  }

  getStateName(id) {
    return EnumValues.getNameFromValue(ImportActionStateEnum, id);
  }

  //onPageChange(event) {
  //  super.getPaginationConfig().config.currentPage = event;
  //}

  isCompareListEmpty() {
    return isListEmpty(this.compareList);
  }

  showListByComparedState(selectedState) {
    //this.compareListByState = this.compareList;
    this.compareListByStateFiltered = this.compareListByState; // this.convertApiCompare2Selected(this.compareList);
    if (selectedState != -1) {
      this.compareListByStateFiltered = this.compareListByStateFiltered.filter(item => item.state == selectedState)
    }
  }


  public searchOnTable() {
    this.compareListByStateFiltered = [];
    for (let i = 0; i < this.compareListByState.length; i++) {
      let isFound: boolean = false;
      if (this.compareListByState[i].operationId.toString().toLowerCase().includes(this.searchInput.toLowerCase()))
        isFound = true;
      if ((this.compareListByState[i].oldApiString != undefined) && (this.compareListByState[i].oldApiString.toString().toLowerCase().includes(this.searchInput.toLowerCase())))
        isFound = true;
      if ((this.compareListByState[i].newApiString != undefined) && (this.compareListByState[i].newApiString.toString().toLowerCase().includes(this.searchInput.toLowerCase())))
        isFound = true;
      if (isFound) {
        this.compareListByStateFiltered.push(this.compareListByState[i]);
      }
    }
  }
}

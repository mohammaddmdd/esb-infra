import { OnInit, Component, ViewChild, ElementRef } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { isInteger } from "fast-json-patch/lib/helpers";
import { Subscription, Subject } from "rxjs";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { EnumValues } from "enum-values";
import { Session } from "selenium-webdriver";
import { compare } from "fast-json-patch";
import { forEach } from "@angular/router/src/utils/collection";
import { BaseComponent } from "../../../../shared/base.component";
import { ModuleViewModel } from "../../../../shared/models/module/moduleView.model";
import { ApiWithState } from "../../../../shared/models/module/api/apiwithstate";
import { ApiCreateModel } from "../../../../shared/models/module/api/apiCreateModel";
import { EnumModel } from "../../../../shared/models/enum.model";
import { ModuleStatusEnum } from "../../../../shared/models/enum/modulestatus.enum";
import { NotifierModel } from "../../../../shared/models/notifier.model";
import { ConstItem, Messages } from "../../../../shared/common/constItems";
import { EntityStatusEnum } from "../../../../shared/models/enum/entityStatus.enum";
import { MethodTypeEnum } from "../../../../shared/models/enum/httpmethodtype.enum";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { validateForm, cloneObject, handleException, updateListItem } from "../../../../shared/common/utility";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent, GridComponent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { EsbConnectionTypeEnum } from "../../../../shared/models/enum/esbConnectionType.enum";
import { UrlModel } from "../../../../shared/models/module/api/url.model";
import { ZoneTypeEnum } from "../../../../shared/models/enum/zoneType.enum";
import { saveAs as importedSaveAs } from "file-saver";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { PreventableEvent } from "@progress/kendo-angular-buttons/dist/es2015/preventable-event";
import { ModuleService } from "../../modules/module.service";
import { ApiService } from "../../modules/modulesApi/api.service";

@Component({
  selector: 'app-api',
  templateUrl: './mediatorapi.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' }
})

export class MediatorApiComponent extends BaseComponent implements OnInit {

  public componentName: string = "MediatorApi";
  public apiList: ApiWithState[];

  public problemDetailApiList: ProblemDetail;
  public apiRouteSubscription: Subscription;
  public selectableSettingsForApi: SelectableSettings;
  public displayDeleteConfirmationBox: boolean;
  public MethodTypeEnum: EnumModel[];
  public hasApiFile: boolean = false;
  public isSelectApiFileForImportClicked: boolean = false;
  public problemDetailEdit: ProblemDetail;
  public moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public kendoConsts: KendoConsts = new KendoConsts();
  @ViewChild(GridComponent)
  private grid: GridComponent;
  public zoneTypeList: string[];
  public executeModeTypeList: EnumModel[];
  public mediatorName: string = "";// = "GetCardInfo";


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private apiService: ApiService,
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedDataService: SharedDataService,
    private sharedService: SharedDataService,
    private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, translateServiceParameter);

  }

  ngOnInit() {
    this.apiRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.apiList = null;
        this.zoneTypeList = this.zoneTypeEnum.getZoneTypeList();
        //this.getModuleById(this.moduleIdFromUrl);
      });

    this.mediatorName = this.route.snapshot.paramMap.get('mediatorName');
    if (this.mediatorName == "0")
      this.mediatorName = "";
    else
      this.filterMediators();

  }


  //////////////////////////////////////



  public api(id: number): any {
    return this.apiList.find(x => x.id === id);
  }

  //CustomerViewModel
  createFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
      'operationId': new FormControl(dataItem.operationId),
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
    this.grid.autoFitColumns;
    this.problemDetailApiList = null;
    this.problemDetailEdit = null;
    this.dataStateChange(this.state);

  }

  public editHandler({ sender, rowIndex, dataItem }) {

  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
  }

  public removeHandler({ dataItem, rowIndex }): void {
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    let filteredApiList = this.apiList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(filteredApiList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////


  onClientFilterSubmit(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode)
      this.filterMediators();
  }

  filterMediators() {
    if (this.mediatorName.trim() == "") {
      this.apiList = [];
      this.loadItems()
      return;

    }

    super.setIsLoading(true);

    this.apiService.getApiByMediatorName(this.mediatorName)
      .subscribe(
        (response) => {
          this.apiList = response;
          this.loadItems();
          //this.tempClientList = cloneObject(this.clientList);
          super.setIsLoading(false);
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //this.cancelEditModel(this.apiList);
      if (this.grid)
        this.closeCurrentRow(this.grid);
      //this.onNoConfirmClicked();
    }
  }

  unTouchForm(form: NgForm) {
    for (let i in form.controls) {
      form.controls[i].markAsUntouched();
    }
    return form.valid;
  }

  getMethodTypeName(id: number) {
    return EnumValues.getNameFromValue(MethodTypeEnum, Number(id));
  }

  public onSelect({ dataItem, item }): void {
    switch (item) {
      case "Api":
        {
          this.redirectToModuleApi(dataItem);
          break;
        }
      case "Module":
        {
          this.redirectToModule(dataItem);
          break;
        }
      default:
        {
          break;
        }
    }
  }


  redirectToModuleApi(apiWithState: ApiWithState) {
    this.router.navigate(['/modules/' + apiWithState.moduleId + '/apis/' + apiWithState.id + '/apiSteps']);
  }

  redirectToModule(apiWithState: ApiWithState) {
    this.router.navigate(['/modules/' + apiWithState.moduleId + '/apis']);
  }

}


import { OnInit, Component, Output } from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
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
import { StaticValueViewModel } from "../../../../shared/models/staticValue/staticValueView.model";
import { StaticValueManagment } from "../staticValue.management";
import { Subscription, Subject } from "rxjs";
import { ClientService } from "../../client/client.service";
import { ClientManagment } from "../../client/client.management";
import { NotifierModel } from "../../../../shared/models/notifier.model";

@Component({
  selector: 'app-staticValue',
  templateUrl: './staticValue.component.html',
  host: { '(window:keydown)': 'hotkeys($event)', '(document:click)': 'onClickClosePopUp($event)' }
})

export class StaticValueComponent extends BaseComponent implements OnInit {

  public componentName: string = "staticValue";
  public staticValueList: StaticValueViewModel[];
  public displayDeleteConfirmationBox: boolean;
  public staticValueIdForDelete: string;
  public problemDetailStaticValue: ProblemDetail;
  public addStaticValueModel: StaticValueViewModel = new StaticValueViewModel();
  public staticValueModelForEdit: StaticValueViewModel;
  public problemDetailEditStaticValue: ProblemDetail;
  public selectedStaticValueId: number;
  public staticValueId: string = "";
  public staticValuesAdded: string = "";
  public httpRequestTrust = ZoneTypeEnum.HttpRequestTrust;
  public tempStaticValueList: StaticValueViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;

  public tableNameFromUrl: string = "";
  public idFromUrl: number = 0;
  public clientName: string;
  public routeSubscription: Subscription;
  public moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public apiNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();
  public subscriptionNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private staticValueManager: StaticValueManagment, private router: Router, private toasterPara: ToastrService,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService, private route: ActivatedRoute, private clientManagment: ClientManagment,
    private zoneTypeEnum: ZoneTypeEnum) {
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

    this.displayDeleteConfirmationBox = false;
    this.routeSubscription = this.route.params
      .subscribe((param: Params) => {
        this.staticValueList = null;
        this.displayDeleteConfirmationBox = false;
        this.tableNameFromUrl = param['tableName'];
        this.idFromUrl = param['id'];
        if (this.tableNameFromUrl == 'client') {
          this.clientManagment.getClient(this.idFromUrl).subscribe(
            (response) => {
              this.clientName = response.name;
            },
            (error) => {
            });
        }

        this.getStaticValueList();
      });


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
    if (actions.indexOf("AddStaticValue") > -1)
      this.HasCreateAccess = true;

    if (actions.indexOf("UpdateStaticValue") > -1)
      this.HasUpdateAccess = true;

    if (actions.indexOf("DeleteStaticValue") > -1)
      this.HasDeleteAccess = true;
  }

  public staticValue(id: number): any {
    return this.staticValueList.find(x => x.id === id);
  }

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
    var staticValue = dataItem;
    this.problemDetailEditStaticValue = null;
    let isFormValid = (dataItem.name != "") && (dataItem.nameSpace != "");
    if (isFormValid) {
      super.setIsLoading(true);
      this.staticValueManager.updateStaticValue(this.tableNameFromUrl, staticValue)
        .subscribe(
          (response) => {
            this.getStaticValueList();
            super.getToastr().success("عملیات ویرایش مقدار ثابت با موفقیت انجام شد.", "");
            this.closeCurrentRow(sender);
            super.setIsLoading(false);
          },
          (error) => {
            this.problemDetailEditStaticValue = handleException(error, super.getToastr());
            if (this.problemDetailEditStaticValue == null)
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
      this.sharedService.putData('آیا از حذف ثابت ' + dataItem.name + ' اطمینان دارید؟ ');
      this.staticValueIdForDelete = dataItem.guid;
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
    this.gridData = process(cloneObject(this.staticValueList), this.state) as any;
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


  getStaticValueList() {
    super.setIsLoading(true);
    this.staticValueManager.getStaticValues(this.tableNameFromUrl, this.idFromUrl).subscribe(
      (response) => {
        this.staticValueList = null;
        if (response) {
          this.staticValueList = response;

          this.loadItems();
          this.tempStaticValueList = cloneObject(this.staticValueList);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  saveStaticValue(form: NgForm) {
    switch (this.tableNameFromUrl) {
      case "client":
        this.addStaticValueModel.clientId = this.idFromUrl;
        break;
      case "module":
        this.addStaticValueModel.moduleId = this.idFromUrl;
        break;
      case "moduleApi":
        this.addStaticValueModel.moduleApiId = this.idFromUrl;
        break;
      case "subscription":
        this.addStaticValueModel.subscriptionId = this.idFromUrl;
        break;
      default:
    }
    super.setIsLoading(true);
    this.staticValueManager.insertStaticValue(this.addStaticValueModel)
      .subscribe(
        (response) => {
          this.getStaticValueList();
          form.reset();
          this.addStaticValueModel = new StaticValueViewModel();
          super.getToastr().success("عملیات ثبت مقدار ثابت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailStaticValue = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }


  updateStaticValue(StaticValue: StaticValueViewModel) {
    this.problemDetailEditStaticValue = null;
    super.setIsLoading(true);
    this.staticValueManager.updateStaticValue(this.tableNameFromUrl, StaticValue)
      .subscribe(
        (response) => {
          this.getStaticValueList();
          super.getToastr().success("عملیات ویرایش مقدار ثابت با موفقیت انجام شد.", "");
          super.setIsLoading(false);
        },
        (error) => {
          this.problemDetailEditStaticValue = handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
  }

  deleteStaticValue(moduleId: string) {
    super.setIsLoading(true);
    this.staticValueManager.deleteStaticValue(moduleId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.getStaticValueList();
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
    this.staticValueIdForDelete = "";
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteStaticValue(this.staticValueIdForDelete);
  }

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

  onStaticValueSubmit(form: NgForm) {
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.saveStaticValue(form);
    }
  }

  showSubMenu(StaticValue: StaticValueViewModel) {
    this.selectedStaticValueId = StaticValue.id;
    this.staticValueId = "Menu_" + StaticValue.id;
  }



  resetProblemDetails() {
    this.problemDetailStaticValue = null;
    this.problemDetailEditStaticValue = null;
  }

  onStaticValueEditSubmit(form: NgForm) {
    this.selectedStaticValueId = -1;
    this.resetProblemDetails();
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      this.updateStaticValue(this.staticValueModelForEdit);
    }
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      if (this.grid)
        this.closeCurrentRow(this.grid);

      this.onNoConfirmClicked();
    }
  }

  onClickClosePopUp(event) {
    let elem: HTMLElement = document.getElementById(this.staticValueId);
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




import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Subscription } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { QueueExecutorZoneModel } from "../../../../shared/models/queueExecutorZone/QueueExecutorZone.model";
import { process, State } from "@progress/kendo-data-query";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { cloneObject, handleException, saveState, setState } from "../../../../shared/common/utility";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { CacheToolsService } from "../cacheTools.service";
import { CacheToolPatternModel, DelKeyModel, KeysAndDataResult, KeyWithData } from "../../../../shared/models/cacheTools/cacheTools.model";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { EnumModel } from "../../../../shared/models/enum.model";
import { RedisTypeEnum } from "../../../../shared/models/enum/redisType.enum";

@Component({
  selector: 'app-cacheToolsCommonPatternComponent',
  templateUrl: './commonPatternTools.component.html',
  styleUrls: ['./modal.component.css'],
  host: { '(window:keydown)': 'hotkeys($event)' }
})
export class CacheToolsCommonPatternComponent extends BaseComponent implements OnInit {
  public componentName: string = "CacheToolsCommonPattern";
  private userAccessList: UserAccess = new UserAccess();
  public HasDeleteAccess = false;
  public displayDeleteConfirmationBox: boolean;
  public routeSubscription: Subscription;
  public cacheToolPatternModel: CacheToolPatternModel = new CacheToolPatternModel();
  public problemDetailExecutorZone: ProblemDetail;
  public problemDetailEditExecutorZone: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();
  public gridData: any[];
  private editedRowIndex: number;
  public formGroup: FormGroup;
  private grid;
  public selectedKeys: string[] = [];
  public cacheKeysResult: KeysAndDataResult = new KeysAndDataResult();
  public cacheValueJson: string;
  public showDataDialog: boolean = false;
  public redisTypeList: EnumModel[];

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  public selectableSettings: SelectableSettings;

  constructor(private cacheToolsService: CacheToolsService, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
    private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
    super(toasterPara, languageManagerParameter);
    this.setSelectableSettings();
  }

  ngOnInit(): void {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.cacheToolPatternModel = new CacheToolPatternModel();
    this.displayDeleteConfirmationBox = false;
    this.redisTypeList = RedisTypeEnum.getRedisList();
    this.cacheToolPatternModel.redisType = 0;

    setState(this);
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

  CheckAccess() {
    if (!this.userAccessList.isAdmin) {
      if (this.userAccessList.actions.length > 0) {
        this.ManageAccesses();
      }
    } else {
      this.HasDeleteAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("DelKeys") > -1)
      this.HasDeleteAccess = true;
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

  getKeysByPatternList() {
    super.setIsLoading(true);
    this.selectedKeys = [];
    this.cacheToolsService.getKeysByPattern(this.cacheToolPatternModel).subscribe(
      (response) => {

        this.cacheKeysResult = null;
        if (response) {
          this.cacheKeysResult = response;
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

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }

  resetProblemDetails() {
    this.problemDetailExecutorZone = null;
    this.problemDetailEditExecutorZone = null;
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.cacheKeysResult.keyWithData.forEach(m => {

    })
    this.gridData = process(cloneObject(this.cacheKeysResult.keyWithData), this.state) as any;
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }


  OnGetKeysByPatternList(form: NgForm) {
    this.resetProblemDetails();
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.getKeysByPatternList();
    }
  }

  onNoConfirmClicked() {
    this.selectedKeys = [];
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deleteKeysFromCache();
  }

  deleteKeysFromCache() {
    if (this.selectedKeys.length == 0) {
      super.getToastr().warning("آیتمی جهت حذف وجود ندارد.", "");
      return;
    }

    super.setIsLoading(true);

    let delKeyModel: DelKeyModel = new DelKeyModel();
    delKeyModel.keys = this.selectedKeys;
    delKeyModel.redisType = this.cacheToolPatternModel.redisType;
    this.cacheToolsService.deleteKeys(delKeyModel).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.selectedKeys = [];
        this.getKeysByPatternList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: false,
      mode: 'multiple'
    };
  }

  public onSelectedKeysChange(e) {
    console.table(this.selectedKeys);
  }

  public removeHandler(isAll: boolean): void {
    if (!isAll && this.selectedKeys.length == 0) {
      super.getToastr().warning("حداقل یک سطر باید انتخاب گردد", "");
      return;
    }

    if (isAll) {
      let isEditMode = super.checkEditMode(this.editedRowIndex);
      if (!isEditMode) {
        this.resetProblemDetails();
        this.displayDeleteConfirmationBox = true;
        if (this.cacheKeysResult && this.cacheKeysResult.keys && this.cacheKeysResult.keys.length > 0)
          this.selectedKeys = this.cacheKeysResult.keys;
        this.sharedService.putData('آیا از حذف همه کلید های فیلتر شده اطمینان دارید؟');
      }
    }
    else {
      let isEditMode = super.checkEditMode(this.editedRowIndex);
      if (!isEditMode) {
        this.resetProblemDetails();
        this.displayDeleteConfirmationBox = true;
        this.sharedService.putData('آیا از حذف کلید های انتخابی اطمینان دارید؟');
      }
    }


  }


  public delExpireRequestCaches(): void {
    this.cacheToolsService.deleteExpireRequestCaches().subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.selectedKeys = [];
        this.getKeysByPatternList();
        super.setIsLoading(false);
      },
      (error: Response) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  openDataViewModal(item: KeyWithData) {
    this.showDataDialog = true;

    if (item.value) {
      let jsonObject = JSON.parse(item.value);
      this.cacheValueJson = JSON.stringify(jsonObject, null, 2);
    }
    else {
      super.setIsLoading(true);
      let input: CacheToolPatternModel = new CacheToolPatternModel();
      input.isFetchData = true;
      input.pattern = item.key;
      input.redisType = this.cacheToolPatternModel.redisType;
      debugger;
      this.cacheToolsService.getKeysByPattern(input).subscribe(
        (response) => {
          if (response) {
            let dataF: KeysAndDataResult = response;
            let jsonObject = JSON.parse(dataF.keyWithData[0].value);
            this.cacheValueJson = JSON.stringify(jsonObject, null, 2);
          }
          super.setIsLoading(false);
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
    }
  }

  onCloseDataViewModalClicked() {
    this.showDataDialog = false;
  }
}

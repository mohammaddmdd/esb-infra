import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { NgForm } from "@angular/forms";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../../shared/base.component";
import { cloneObject, getNewGuid, handleException, validateForm } from "../../../../../shared/common/utility";
import { EnumModel } from "../../../../../shared/models/enum.model";
import { EntityStatusEnum } from "../../../../../shared/models/enum/entityStatus.enum";
import { MethodTypeEnum } from "../../../../../shared/models/enum/httpmethodtype.enum";
import { ModuleStatusEnum } from "../../../../../shared/models/enum/modulestatus.enum";
import { ReverseGroupConfigEnum } from "../../../../../shared/models/enum/reverseGroupconfig.enum";
import { RunningStrategyEnum } from "../../../../../shared/models/enum/runningStrategy.enum";
import { ZoneTypeEnum } from "../../../../../shared/models/enum/zoneType.enum";
import { ApiWithState } from "../../../../../shared/models/module/api/apiwithstate";
import { UserAccess } from "../../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../../shared/sharedData.service";
import { ApiService } from "../api.service";
import { ActivatedRoute, Params, Router, } from "@angular/router";
import { ModuleService } from "../../module.service";
import { Messages } from "../../../../../shared/common/constItems";
import { SendAckBeforeProcessEnum } from "../../../../../shared/models/enum/sendAckBeforeProcess.enum";
import { debug } from "console";
import { NotifierModel } from "../../../../../shared/models/notifier.model";
import { Subject } from "rxjs/Subject";

@Component({
  selector: 'esb-module-api-detail',
  templateUrl: './moduleApiDetails.component.html'
})
export class ApiModuleDetailComponent extends BaseComponent implements OnInit, OnDestroy {

  public componentName: string = "ApiModuleDetail";

  public zoneTypeList: string[] = [];
  public dataApiModel: ApiWithState = new ApiWithState();
  private userAccessList: UserAccess = new UserAccess();
  public HasCreateAccess = false;
  public HasUpdateAccess = false;
  public HasDeleteAccess = false;
  public HasDownloadAccess = false;
  public HasUploadAccess = false;
  public HasDeleteWsdlAccess = false;
  public HasDownloadWsdlAccess = false;
  public HasSaveWsdlAccess = false;
  public HasImportWsdlFileAccess = false;
  public HasImportWsdlUrlAccess = false;
  public HasImportSwaggerUrlAccess = false;
  public HasImportSwaggerFileAccess = false;
  public HasCompareAccess = false;
  public HasBrDetailAccess = false;
  public MethodTypeEnum: EnumModel[];
  public runningStrategyList: EnumModel[];
  public reverseGroupConfigList: EnumModel[];
  public soapModuleType = ModuleStatusEnum.Soap;
  private aModuleId: number;
  private aApiId: number;
  public sendAckBeforeProcessUIList: EnumModel[];
  public moduleNotifier: Subject<NotifierModel> = new Subject<NotifierModel>();


  public getIsComponentDirty(): boolean {
    return false;
  }
  constructor(
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private sharedService: SharedDataService,
    private apiService: ApiService,
    private moduleService: ModuleService,
    private route: ActivatedRoute,
    private router: Router,
    private zoneTypeEnum: ZoneTypeEnum) {
    super(toasterPara, translateServiceParameter);

  }

  ngOnInit(): void {
    this.zoneTypeEnum.init(() => {
      this.zoneTypeList = this.zoneTypeEnum.zoneList;
    });

    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.route.params
      .subscribe((param: Params) => {
        this.aApiId = param['apiid'];
        this.aModuleId = param['moduleid'];
        if (this.aApiId == 0) {
          this.dataApiModel.EntityStatus = EntityStatusEnum.Add;
          this.moduleService.getModule(this.aModuleId).subscribe(
            (response) => {
              this.MethodTypeEnum = MethodTypeEnum.getMethodTypeListByModuleType(response.moduleType);
            },
            (error) => {

            });
        }
        else {
          this.apiService.getApiByApiId(this.aApiId).subscribe(
            (response) => {
              this.dataApiModel = response;
              this.dataApiModel.EntityStatus = EntityStatusEnum.Update;
              this.MethodTypeEnum = MethodTypeEnum.getMethodTypeListByModuleType(response.moduleType);
            },
            (error) => {

            });
        }
      });

    this.runningStrategyList = RunningStrategyEnum.getRunningStrategyList();
    this.reverseGroupConfigList = ReverseGroupConfigEnum.getReverseGroupConfigList();
    this.sendAckBeforeProcessUIList = SendAckBeforeProcessEnum.getSendAckBeforeProcessList();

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

      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
      this.HasDownloadWsdlAccess = true;
      this.HasDownloadAccess = true;
      this.HasDeleteWsdlAccess = true;
      this.HasCompareAccess = true;
      this.HasImportSwaggerUrlAccess = true;
      this.HasImportWsdlFileAccess = true;
      this.HasImportWsdlUrlAccess = true;
      this.HasSaveWsdlAccess = true;
      this.HasUploadAccess = true;
      this.HasImportSwaggerFileAccess = true;
      this.HasBrDetailAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("UpdateModuleApis") > -1) {
      this.HasCreateAccess = true;
      this.HasUpdateAccess = true;
      this.HasDeleteAccess = true;
    }
    if (actions.indexOf("DownloadFile") > -1)
      this.HasDownloadAccess = true;
    if (actions.indexOf("ImportApis") > -1 && actions.indexOf("GetApiListFromFile") > -1)
      this.HasUploadAccess = true;

    if (actions.indexOf("DownloadWsdl") > -1)
      this.HasDownloadWsdlAccess = true;
    if (actions.indexOf("DeleteWsdl") > -1)
      this.HasDeleteWsdlAccess = true;

    if (actions.indexOf("SaveWsdlUrl") > -1 || actions.indexOf("SaveWsdlFile") > -1)
      this.HasSaveWsdlAccess = true;

    if (actions.indexOf("ImportWsdlUrl") > -1)
      this.HasImportWsdlUrlAccess = true;

    if (actions.indexOf("ImportWsdlFile") > -1)
      this.HasImportWsdlFileAccess = true;

    if (actions.indexOf("ImportSwaggerFile") > -1)
      this.HasImportSwaggerFileAccess = true;

    if (actions.indexOf("ImportSwaggerUrl") > -1)
      this.HasImportSwaggerUrlAccess = true;

    if (actions.indexOf("ConfirmActionCompare") > -1)
      this.HasCompareAccess = true;

    if (actions.indexOf("GetBusinessRuleMapWithRule") > -1)
      this.HasBrDetailAccess = true;
  }

  onGenerateGuid(addApiModel: ApiWithState) {
    addApiModel.cacheId = getNewGuid();
  }

  onSaveApi(form: NgForm) {
    //this.router.navigate(['/modules/' + this.aModuleId + '/apis/26060/apiSteps'],{replaceUrl:true});
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      if (this.dataApiModel.EntityStatus == EntityStatusEnum.Update || this.dataApiModel.EntityStatus == EntityStatusEnum.Add) {
        //this.dataApiModel.EntityStatus = EntityStatusEnum.Add;

        let copy = cloneObject(this.dataApiModel);
        let apiList: ApiWithState[] = [];
        super.pushAndOrderInList(apiList, copy);

        if (apiList[0].runningStrategy != 0 && apiList[0].enableTransactionGroup && apiList[0].countTransactionGroup == 0) {
          super.getToastr().error("در صورت فعال بودن دسته بندی، فیلد تعداد در هر دسته نباید صفر باشد.");
          super.setIsLoading(false);

        } else {

          this.apiService.updateApiList(this.aModuleId, apiList)
            .subscribe((response) => {
              super.setIsLoading(false);

              let findApi = response.find(m => m.operationId == this.dataApiModel.operationId && m.path == this.dataApiModel.path && m.moduleId == this.aModuleId);
              let _apiId: number = findApi.id;


              super.getToastr().success(Messages.successMessage, "");
              this.router.navigate(['/modules/' + this.aModuleId + '/apis/' + _apiId + '/apiSteps'], { replaceUrl: true });
            }, (error) => {
              handleException(error, super.getToastr());
              super.setIsLoading(false);
            });
        }

      }
    }
  }

  ngOnDestroy(): void {
    // this.subject.complete();
  }
}

import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { forEach } from "@angular/router/src/utils/collection";
import { PageChangeEvent, SelectableSettings } from "@progress/kendo-angular-grid";
import { State, process } from "@progress/kendo-data-query";
import { ToastrService } from "ngx-toastr";
import { Subscription } from "rxjs";
import 'rxjs/add/operator/filter';
import { BaseComponent } from "../../../../shared/base.component";
import { ConstItem } from "../../../../shared/common/constItems";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { cloneObject, handleException, saveState, setState } from "../../../../shared/common/utility";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { DeploymentManagement } from "../deployment.management";
import { ActionTypeEnum } from "../models/actionType.enum";
import { ApplyAllModel } from "../models/applyAllModel";
import { BranchModel } from "../models/branchModel";
import { DeployArrayResult } from "../models/deployArrayResult";
import { DeployBoolResult } from "../models/deployBooResultl";
import { DeploymentModel } from "../models/deploymentModel";
import { Password } from "../models/password";
import { SelectedProjects } from "../models/selectedProjects";
import { saveAs as importedSaveAs } from "file-saver";
import { FileServiceModel } from "../../mediators/mediatorList/mediator.component";

@Component({
  selector: 'app-deploymentList',
  templateUrl: './deploymentList.component.html',
  //host: { '(window:keydown)': 'hotkeys($event)' }
  //host: { '(window:ready)': 'gotToEnd()' }

})

export class DeploymentListComponent extends BaseComponent implements OnInit {

  public componentName: string = "deploymentList";
  public deploymentList: DeploymentModel[];
  public problemDetail: ProblemDetail;
  public problemDetailEditStaticValue: ProblemDetail;
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;
  private userAccessList: UserAccess = new UserAccess();
  public HasAllStepAccess = false;
  public HasApplyAllAccess = false;
  public HasPushAllAccess = false;
  public routeSubscription: Subscription;
  public branchResults: DeployArrayResult;

  public selectableSettings: SelectableSettings;
  public branchModel: BranchModel;
  public destSelected: string;
  public sourceSelected: string;
  public destFiltered: string[];
  public sourceFiltered: string[];
  public cpuCountFiltered: string[];
  public inPut: string;
  public outPut: string;
  public selectedMediators: string[] = [];
  public isVersion: boolean;
  public isSettings: boolean;
  public isBuild: boolean;
  public withRestore: boolean;
  public password: boolean;

  public cpuCounts: string[] = ['0', '1', '2', '3', '4'];

  public cpuCountSelected: string = '2';
  
  public dllFileServiceModel: FileServiceModel = new FileServiceModel();



  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(
    private router: Router,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService,
    private route: ActivatedRoute,
    private sharedService: SharedDataService,
    private deploymentManagement: DeploymentManagement) {
    super(toasterPara, translateServiceParameter);
    this.setSelectableSettings();


  }
  ngOnInit() {
    this.sharedService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.routeSubscription = this.route.params
      .subscribe((param: Params) => {
        this.deploymentList = null;
        //this.getBranches("");
      });

    this.cpuCountFiltered = this.cpuCounts;

    setState(this);
  }

  ngAfterViewInit() {
    this.gotToEnd();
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
      this.HasAllStepAccess = true;
      this.HasApplyAllAccess = true;
      this.HasPushAllAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("AllStep") > -1)
      this.HasAllStepAccess = true;

    if (actions.indexOf("ApplyAll") > -1)
      this.HasApplyAllAccess = true;

    if (actions.indexOf("PushAll") > -1)
      this.HasPushAllAccess = true;


  }

  ////////////////////////propType////////
  public brtPropType(id: string): any {
    //  return this.brtPropTypeList.find(x => x.guid === id);
  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  propTypeCreateFormGroup = dataItem =>
    new FormGroup({
      'id': new FormControl(dataItem.id),
      'rowNumber': new FormControl(dataItem.rowNumber),
    });


  public gridData: any[];
  public categories: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;

  public state: State = {
    skip: 0,
    take: this.kendoConsts.smallTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.resetProblemDetails();
    this.dataStateChange(this.state);
  }



  public dataStateChange(state): void {
    this.state = state;

    saveState(this, "state");
    if (this.deploymentList)
      this.gridData = process(cloneObject(this.deploymentList), state) as any;
  }





  //////////




  onPropTypePageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }



  resetProblemDetails() {
    //  this.problemDetail = null;
  }


  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //  if (this.propTypeGrid)
      //    this.propTypeCloseCurrentRow(this.propTypeGrid);

      //  this.onNoConfirmClicked();
      //  this.resetProblemDetails();

    }
  }


  getBranches(text) {
    super.setIsLoading(true);
    this.deploymentManagement.getBranches(new Password(text)).subscribe(
      (response) => {
        this.branchResults = null;
        if (response) {
          this.branchResults = response;
          this.sourceFiltered = this.branchResults.data;
          this.destFiltered = this.branchResults.data;
          this.setInOut(this.branchResults.inPut, this.branchResults.outPut);
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  public onSelectedKeysChange(e) {
    //  this.selectedModuleApiId = this.selectedModuleApi[0];
    //  this.addclientInfoServiceMappingModel.esbApiId = this.selectedModuleApiId;
  }

  public setSelectableSettings(): void {
    this.selectableSettings = {
      checkboxOnly: true,
      mode: 'multiple'
    };
  }

  handleDestFilter(value) {
    this.destFiltered = this.branchResults.data.filter((s) => s.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleSourceFilter(value) {
    this.sourceFiltered = this.branchResults.data.filter((s) => s.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleCpuCountFilter(value) {
    this.cpuCountFiltered = this.cpuCounts.filter((s) => s.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }



  public getUpdated(): void {
    let arrayResult: DeployArrayResult;
    // if (!this.validInputs(false))
    //   return;

    if (!this.sourceSelected) {
      super.getToastr().error("برنچ مبدا خالی است.");
      return;
    }
  

    super.setIsLoading(true);
    this.deploymentManagement.getUpdated(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {

        if (response) {
          arrayResult = response;
          this.deploymentList = [];
          this.selectedMediators = [];
          arrayResult.data.forEach(item => {
            this.deploymentList.push(new DeploymentModel(item))
          })

          this.loadItems();
          this.setInOut(arrayResult.inPut, arrayResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  public getAll(): void {

    let arrayResult: DeployArrayResult;
    // if (!this.validInputs(false))
    //   return;

    if (!this.sourceSelected) {
      super.getToastr().error("برنچ مبدا خالی است.");
      return;
    }


    super.setIsLoading(true);
    this.deploymentManagement.getAll(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {

        if (response) {
          arrayResult = response;
          this.deploymentList = [];
          this.selectedMediators = [];
          arrayResult.data.forEach(item => {
            this.deploymentList.push(new DeploymentModel(item))
          })

          this.loadItems();
          this.setInOut(arrayResult.inPut, arrayResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );


  }

  public getExcluded(): void {

    let arrayResult: DeployArrayResult;
    if (!this.validInputs(false))
      return;

    super.setIsLoading(true);
    this.deploymentManagement.getExcluded(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {

        if (response) {
          arrayResult = response;
          this.deploymentList = [];
          this.selectedMediators = [];
          arrayResult.data.forEach(item => {
            this.deploymentList.push(new DeploymentModel(item))
          })

          this.loadItems();
          this.setInOut(arrayResult.inPut, arrayResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );


  }




  public setInOut(inPut: string, outPut: string): void {
    this.inPut = inPut;
    this.outPut = outPut;
    this.gotToEnd();
  }



  public goToSource(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.goToSource(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {

        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;

  }

  public copyProjects(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.copyProjects(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators)).subscribe(
      (response) => {

        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;

  }

  public goToDest(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.goToDest(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {

        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;

  }

  public pasteProjects(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);

    this.deploymentManagement.pasteProjects(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators)).subscribe(
      (response) => {

        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;

  }

  public addToSolution(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(false))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.addToSolution(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }

  public version(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.version(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }

  public appSetting(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.appSetting(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }

  public build(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(false))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.build(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators, this.cpuCountSelected, this.withRestore)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }

  public pushAll(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(false))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.pushAll(new BranchModel(this.sourceSelected, this.destSelected)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }

  public allStep(): DeployBoolResult {

    let boolResult: DeployBoolResult;
    if (!this.validInputs(true))
      return boolResult;

    super.setIsLoading(true);
    this.deploymentManagement.allStep(new SelectedProjects(this.sourceSelected, this.destSelected, this.selectedMediators, this.cpuCountSelected, this.withRestore)).subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;
  }



  public applyAll() {

    if (!this.validInputs(false))
      return;

    let action = 0;
    if (this.isVersion)
      action += ActionTypeEnum.Version;
    if (this.isSettings)
      action += ActionTypeEnum.Settings;
    if (this.isBuild)
      action += ActionTypeEnum.Build;

    if (action == 0) {
      super.getToastr().error("هیچ حالتی انتخاب نشده است.");
      return;
    }

    super.setIsLoading(true);

    this.deploymentManagement.applyAll(new ApplyAllModel(action, this.destSelected, this.cpuCountSelected, this.withRestore)).subscribe(
      (response) => {

        if (response) {
          let boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return;
  }

  private validInputs(checkProject: boolean): boolean {

    if (checkProject && !this.sourceSelected) {
      super.getToastr().error("برنچ مبدا خالی است.");
      return false;
    }

    if (!this.destSelected) {
      super.getToastr().error("برنچ مقصد خالی است");
      return false;
    }

    if (checkProject && this.selectedMediators.length == 0) {
      super.getToastr().error("هیچ مدیاتوری انتخاب نشده است.");
      return false;
    }

    return true;
  }

  public cleanGit(): DeployBoolResult {

    super.setIsLoading(true);
    let boolResult: DeployBoolResult;
    this.deploymentManagement.cleanGit().subscribe(
      (response) => {
        if (response) {
          boolResult = response;
          this.setInOut(boolResult.inPut, boolResult.outPut)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
    return boolResult;

  }

  public gotToEnd(): void {
    let ms = Date.now();
    //console.log("goToEnd Called", ms);
    var textareaInPut = document.getElementById('inPutName');
    if (textareaInPut) {
      textareaInPut.scrollTop = textareaInPut.scrollHeight;
      //textareaInPut.focus();
    }

    var textareaOutPut = document.getElementById('outPutName');
    if (textareaInPut) {
      textareaOutPut.scrollTop = textareaOutPut.scrollHeight;
      let ms0 = Date.now();
      //console.log("textareaOutPut.scrollHeight", textareaOutPut.scrollHeight, ms0);
      //textareaOutPut.focus()
    }

  }

  public getBranchList(): void {
    //this.getBranches("");
    this.getBranches(this.password);
  }


  castStringToDeploymentModel(item: any) {
    let deploymentModel: DeploymentModel = new DeploymentModel(item);
    return deploymentModel;
  }

  public saveDllsToDbFromExportPath() {
    super.setIsLoading(true);
    this.deploymentManagement.saveDllsToDbFromExportPath().subscribe(
      (response) => {
        super.getToastr().success("ثبت با موفقیت انجام شد", "");
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  public exportZipedDllsFromExportPath() {
    super.setIsLoading(true);
    this.deploymentManagement.exportZipedDllsFromExportPath().subscribe(
        (response: Blob) => {
          super.getToastr().success("فایل جهت ایمپورت دانلود شد", "");
          importedSaveAs(response, "mediators.zip");
          super.setIsLoading(false);
      },
      (error) => {
          super.setIsLoading(false);
          handleException(error, super.getToastr());
      });
  }

  public importZipedDllsToDb() {
    super.setIsLoading(true);
    this.deploymentManagement.importZipedDllsToDb(this.dllFileServiceModel.fileContent).subscribe(
        (response) => {
          super.getToastr().success("انتقال با موفقیت انجام شد", "");
          super.setIsLoading(false);
      },
      (error) => {
          super.setIsLoading(false);
          handleException(error, super.getToastr());
      });
  }

  uploadDllFile(file) {
    this.dllFileServiceModel.name = file[0].name;
    this.dllFileServiceModel.fileContent = file;
  }

  public resetMediatorsVersion(){
    super.setIsLoading(true);
    this.deploymentManagement.resetMediatorVersions().subscribe(
        (response) => {
          super.getToastr().success("ریست کردن ورژن با موفقیت انجام شد", "");
          super.setIsLoading(false);
      },
      (error) => {
          super.setIsLoading(false);
          handleException(error, super.getToastr());
      });
  }
}

import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {FormBuilder} from "@angular/forms";
import {Api, ApiResult} from "../_models/api";
import {Component, OnInit} from '@angular/core';
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {ActivatedRoute, Router} from "@angular/router";
import {HttpMethod} from "../_models/enums/httpMethod";
import {ContentType} from "../_models/enums/contentType";
import {ExecuteMode} from "../_models/enums/executeMode";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {SimulatorState} from "../_models/enums/simulator-state";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";
import {ApiModalComponent} from "../api-modal/api-modal.component";
import {FileUploadComponent} from "../file-upload/file-upload.component";
import {GridDataResult, PageChangeEvent, PageSizeItem} from "@progress/kendo-angular-grid";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";
import {Module, ModuleResult} from "../_models/module";

declare var $: any;

const defaultItems: BreadCrumbItem[] = [
  {
    text: "Modules",
    title: "Modules",
    icon: "home",
  },
  {
    text: "Apis",
    title: "Apis",

  }
];

const controllerName = "ModuleApi";

@Component({
  selector: 'api',
  templateUrl: './api.component.html',
  styleUrls: ['./api.component.css']
})
export class ApiComponent implements OnInit {
  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<ApiResult>,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private router: Router
  ) {
    this.selectedModuleId = this.route.snapshot.params['id'];
    this.simulatorState = SimulatorState.Api;
  }

  selectedModuleId: number;
  simulatorState: SimulatorState;
  public type: any = "numeric";
  public buttonCount = 10;
  public info = true;
  public previousNext = true;
  public position: any = "bottom";
  public pageSize = 10;
  public skip = 0;
  public pageSizes: PageSizeItem[] | any = [
    5,
    10,
    20,
    50,
    {
      text: "All",
      value: "all",
    },
  ];

  public pageChange({skip, take}: PageChangeEvent): void {
    this.skip = skip;
    this.pageSize = take;
    this.loadItems();
  }

  private loadItems(): void {
    this.view = {
      data: this.selectedApi.slice(this.skip, this.skip + this.pageSize),
      total: this.selectedApi.length,
    };
  }


  gridState: State | any = {
    sort: [],
    skip: 0,
    take: 10,
  };
// region of Enums
  httpMethods = Object.keys(HttpMethod);
  contentTypes = Object.keys(ContentType);
  executeModes = Object.keys(ExecuteMode);
  currentUserRole = localStorage.getItem("role");
// end region
  public editDataItem?: Api;
  public isNew: boolean;
  public view: Observable<GridDataResult> | any;

  selectedApi: Api[];

  public ngOnInit(): void {
    this.getResults();
  }

  getResults() {
    this.globalService
      .getAll<ApiResult>(`${controllerName}/GetModuleApis/${this.selectedModuleId}`)?.subscribe((x: any) => {
      let apiResult = x as unknown as ApiResult;
      if (apiResult.isSuccess)
        this.selectedApi = apiResult.resultData;
      else {
        if (apiResult.failureType == 4)
          this.router.navigate(["../forbidden"]);
      }
    }, error => {
      this.error()
    })
  };

  public onStateChange(state: State) {
    this.gridState = state;
  }

  routeApi(moduleId: number, id: string) {
    let path = `/modules/${moduleId}/apis/${id}`;
    this.router.navigateByUrl(path);
  }


  public addHandler() {
    this.isNew = true;
    this.editDataItem = new Api();
    const modalRef = this.modalService.open(ApiModalComponent);
    modalRef.componentInstance.model = new Api();
    modalRef.componentInstance.save.subscribe((res: any) => {
      let api = <Api>res;
      api.moduleId = this.selectedModuleId;
      this.saveData(api);
    });
  }

  public importHandler():void{
   const  modalRef=this.modalService.open(FileUploadComponent);
  }

  public exportHandler():void{
    this.globalService.getModuleApisByModuleId<void>
    (controllerName + "/ExportModuleApis", this.selectedModuleId).subscribe((data: any) => {
      //inja esme moduleApiName ro lazem daram
         this.exportModuleApis(data, "moduleName");
        this.success();
      } , err => {
       if (err.status == 404)
         this.unSuccessMessage = "Can not find any apis for this moduleApi   moduleApiName  ";
      this.error();
    });
  }

  exportModuleApis(data: any, apiName: string): void {
    //debugger
    const blob: Blob = new Blob([data], {type: 'application/json'});
    const fileName: string = apiName + ".Apis.json";
    const objectUrl: string = URL.createObjectURL(blob);
    const a: HTMLAnchorElement = document.createElement('a') as HTMLAnchorElement;
    a.href = objectUrl;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(objectUrl);
  }

  public editHandler({dataItem}: { dataItem: any }) {
    this.isNew = false;
    let showEdit = this.currentUserRole == '0' || this.currentUserRole != '0' && dataItem.role != 0;
    const modalRef = this.modalService.open(ApiModalComponent);
    modalRef.componentInstance.model = dataItem;
    modalRef.componentInstance.showItem = showEdit;
    modalRef.componentInstance.tempId = dataItem.templateId;
    modalRef.componentInstance.isUseEncryption =
      ((dataItem.generalKey != null && dataItem.generalKey != "") ||
        (dataItem.privateKey != null && dataItem.privateKey != "") ||
        (dataItem.privateKeyPem != null && dataItem.privateKeyPem != "") ||
        (dataItem.publicKey != null && dataItem.publicKey != "") ||
        (dataItem.publicKeyPem != null && dataItem.publicKeyPem != ""));


    modalRef.componentInstance.save.subscribe((res: any) => {
      let api = <Api>res;
      res.moduleId = this.selectedModuleId;
      this.saveData(api);
    });
  }

  unSuccessMessage: string;

  downloadPostman(moduleApiId: number, moduleApiName: string) {
    this.globalService.getByIdItem<void>(controllerName + "/DownloadPostman", moduleApiId).subscribe((data: any) => {

      this.downloadPostmanFile(data, moduleApiName);
      this.success();
    }, err => {
      if (err.status == 404)
        this.unSuccessMessage = "Can not find any condition for this moduleApi '" + moduleApiName + "'";
      this.error();
    });
  }

  downloadPostmanFile(data: any, apiName: string): void {
    //debugger
    const blob: Blob = new Blob([data], {type: 'application/json'});
    const fileName: string = apiName + ".postman_collection.json";
    const objectUrl: string = URL.createObjectURL(blob);
    const a: HTMLAnchorElement = document.createElement('a') as HTMLAnchorElement;
    a.href = objectUrl;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(objectUrl);
  }

  public cancelHandler() {
    this.editDataItem = undefined;
  }

  public saveHandler(api: Event) {
    this.saveData(api);
    this.editDataItem = undefined;
  }

  public items: BreadCrumbItem[] = [...defaultItems];

  public onItemClick(item: any): void {
    const index = this.items.findIndex((i) => i.text === item.text);
    const url = this.items
      .slice(0, index + 1)
      .map((i) => i.text?.toLowerCase());
    this.router.navigate(url);
  }


  success() {
    $(".notify").toggleClass("active");
    $("#notifyType").toggleClass("success");
    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("success");
    }, 3000);
  };

  error() {
    $(".notify").addClass("active");
    $("#notifyType").addClass("failure");

    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 3000);
  };

  private saveData(inputData: any) {
    this.globalService.save<ApiResult>([inputData], controllerName).subscribe((data: ApiResult) => {
      this.success();
    }, () => {
      this.error()
    }, () => {
      this.globalService
        .getAll<ApiResult>(`${controllerName}/GetModuleApis/${this.selectedModuleId}`)
        .subscribe((all: ApiResult) => {
          this.selectedApi = all.resultData
        })
    });
  }


  removeHandler({dataItem}: { dataItem: any }) {

    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "api";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {
          this.success()
        }, error => {
          this.error();
        }, () => {
          this.globalService
            .getAll<ApiResult>(`${controllerName}/GetModuleApis/${this.selectedModuleId}`)
            .subscribe((all: ApiResult) => {
              this.selectedApi = all.resultData
            })
        });
      }
    });

  }

  protected readonly SimulatorState = SimulatorState;
}

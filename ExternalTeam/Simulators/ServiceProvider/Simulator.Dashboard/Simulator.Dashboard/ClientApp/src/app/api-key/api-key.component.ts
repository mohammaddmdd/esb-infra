import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {Component, OnInit, ViewChild} from "@angular/core";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {PageChangeEvent, GridComponent, GridDataResult, PageSizeItem} from "@progress/kendo-angular-grid";
import {ActivatedRoute, Router} from "@angular/router";
import {ApiKey, ApiKeyResult} from "../_models/apiKey";
import {ModuleState} from "../_models/enums/moduleState";
import {AreaResult} from "../_models/area";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";

declare var $: any;

const controllerName = "ApiKey";
const defaultItems: BreadCrumbItem[] = [
  {
    text: "Areas",
    title: "Areas",
  },
  {
    text: "Api keys",
  }
];

@Component({
  selector: 'app-api-key',
  templateUrl: './api-key.component.html',
  styleUrls: ['./api-key.component.css']
})


export class ApiKeyComponent implements OnInit {

  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<ApiKeyResult>,
    private globalAreaService: GlobalService<AreaResult>,
    private route: ActivatedRoute,
    private router: Router,
  ) {
    this.selectedAreaId = this.route.snapshot.params['id'];
  }

  selectedAreaId: number;
  currentUserRole = localStorage.getItem("role");

  public ngOnInit(): void {
    this.getResults();
    this.getAreas();
    this.view = this.globalService.pipe(map(data => {
      process(<any[]>data, this.gridState)
    }));

  }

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
      data: this.apiKeys.slice(this.skip, this.skip + this.pageSize),
      total: this.apiKeys.length,
    };
  }

  public gridState: State = {
    sort: [],
    skip: 0,
    take: 10,
  };
  public view: Observable<GridDataResult> | any;
  @ViewChild('grid') grid!: GridComponent;
  currentAreaName?: string;

  getResults() {
    let path = this.selectedAreaId != undefined ? `${controllerName}/GetApiKeysByAreaId/${this.selectedAreaId}` : controllerName;
    this.globalService?.getAll<ApiKeyResult>(path)?.subscribe((x: any) => {
      if (x.rsCode == 403)
        this.router.navigate(["../forbidden"]);
      this.res = x as any as ApiKeyResult;
      this.apiKeys = (x as any as ApiKeyResult).resultData;
      this.currentAreaName = this.res.resultData[0].areaName;
    }, error => {
      this.error()
    })
  }

  public items: BreadCrumbItem[] = [...defaultItems];

  public onItemClick(item: any): void {
    const index = this.items.findIndex((i) => i.text === item.text);
    const url = this.items
      .slice(0, index + 1)
      .map((i) => i.text?.toLowerCase());
    this.router.navigate(url);
  }

  apiKeys: ApiKey[] = [];
  res: ApiKeyResult = new ApiKeyResult();
  editedRowIndex: number | undefined = 0;
  formGroup: FormGroup | any;

  addHandler({sender}: { sender: any }): void {
    this.closeEditor(sender);
    this.formGroup = new FormGroup({
      value: new FormControl('', Validators.required),
      areaId: new FormControl('', [Validators.required]),
    });
  }

  createNewApiKey(): ApiKey {
    return new ApiKey();
  }

  areas: string[] = [];

  areaList: { [areaName: string]: number | undefined } = {};
  areaListByKey: { [id: number]: string | undefined } = {};

  getAreas() {
    this.globalAreaService?.getAll<AreaResult>("Area/GetAreaList")?.subscribe((x: any) => {
      let res = (x as any as AreaResult).resultData;

      for (let i = 0; i < res.length; i++) {
        this.areas[i] = res[i].name as string;
        let areaId = res[i].id as number;
        this.areaList[this.areas[i]] = res[i].id;
        this.areaListByKey[areaId] = res[i].name;
      }
    });
  }

  saveHandler({sender, rowIndex, formGroup, dataItem, isNew}:
                { sender: GridComponent, rowIndex: number, formGroup: FormGroup, dataItem: any, isNew: boolean }) {

    this.saveData(isNew ? formGroup.value : dataItem);
    sender.closeRow(rowIndex);
  }

  editHandler({sender, rowIndex, dataItem}: { sender: GridComponent, rowIndex: number, dataItem: any }) {
    this.formGroup = new FormGroup({
      'id': new FormControl(dataItem.id),
      'value': new FormControl(dataItem.name),
      'areaId': new FormControl(dataItem.areaName),
    });

    sender.editRow(rowIndex, this.formGroup);
  }


  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.value;
    deleteDialog.componentInstance.controllerName = "apiKey";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {

          this.success();
          this.globalService.getAll<ApiKeyResult>(controllerName).subscribe((all: ApiKeyResult) => {
            this.apiKeys = all.resultData
          });
        }, error => {
          this.error();
          this.globalService.getAll<ApiKeyResult>(controllerName).subscribe((all: ApiKeyResult) => {
            this.apiKeys = all.resultData
          })
        }, () => {
          this.globalService.getAll<ApiKeyResult>(controllerName).subscribe((all: ApiKeyResult) => {
            this.apiKeys = all.resultData
          })
        });
      }
    });
  }

  closeEditor(grid: { closeRow: (arg0: number | any) => void; }) {
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  saveData(inputData: any) {
    inputData.areaId = this.areaList[inputData.areaName];
    this.globalService.save<ApiKeyResult>([inputData], controllerName).subscribe((data: ApiKeyResult) => {
      this.success();
    }, () => {
      this.error()
    }, () => {
      this.globalService.getAll<ApiKeyResult>(controllerName).subscribe((all: ApiKeyResult) => {
        this.apiKeys = all?.resultData
      })
    });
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
    }, 2000);
  };
}


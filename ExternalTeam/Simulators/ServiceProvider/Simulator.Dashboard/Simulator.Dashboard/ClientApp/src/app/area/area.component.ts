import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {Component, OnInit, ViewChild} from "@angular/core";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {PageChangeEvent, GridComponent, GridDataResult, PageSizeItem} from "@progress/kendo-angular-grid";
import {Area, AreaResult} from "../_models/area";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {Router} from "@angular/router";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";

declare var $: any;

const controllerName = "Area";


@Component({
  selector: 'app-area',
  templateUrl: './area.component.html',
  styleUrls: ['./area.component.css'],
})


export class AreaComponent implements OnInit {

  constructor(
    private globalService: GlobalService<AreaResult>,
    private router: Router,
    private modalService: NgbModal
  ) {
  }

  currentUserRole = localStorage.getItem("role");

  public ngOnInit(): void {
    this.getResults();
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
      data: this.areas.slice(this.skip, this.skip + this.pageSize),
      total: this.areas.length,
    };
  }

  public gridState: State = {
    sort: [],
    skip: 0,
    take: 10,
  };
  public view: Observable<GridDataResult> | any;
  @ViewChild('grid') grid!: GridComponent;

  getResults() {
    this.globalService?.getAll<AreaResult>(controllerName)?.subscribe((x: any) => {
      if (x.rsCode == 403)
        this.router.navigate(["../forbidden"]);
      this.res = x as any as AreaResult;
      this.areas = (x as any as AreaResult).resultData;
    }, error => {
      this.error()
    })
  }

  areas: Area[] = [];
  res: AreaResult = new AreaResult();
  editedRowIndex: number | undefined = 0;
  formGroup: FormGroup | any;

  addHandler({sender}: { sender: any }): void {
    this.closeEditor(sender);
    this.formGroup = new FormGroup({
      'name': new FormControl('', Validators.required),
    });
  }

  createNewArea(): Area {
    return new Area();
  }


  saveHandler({sender, rowIndex, formGroup, dataItem, isNew}:
                { sender: GridComponent, rowIndex: number, formGroup: FormGroup, dataItem: any, isNew: boolean }) {
    this.saveData(isNew ? formGroup.value : dataItem);
    sender.closeRow(rowIndex);
  }

  editHandler({sender, rowIndex, dataItem}: { sender: GridComponent, rowIndex: number, dataItem: any }) {
    this.formGroup = new FormGroup({
      'id': new FormControl(dataItem.id),
      'name': new FormControl(dataItem.name),
    });

    sender.editRow(rowIndex, this.formGroup);
  }


  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "area";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {

          this.success()
        }, error => {
          this.error()
        }, () => {
          this.globalService.getAll<AreaResult>(controllerName).subscribe((all: AreaResult) => {
            this.areas = all.resultData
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
    this.globalService.save<AreaResult>([inputData], controllerName).subscribe((data: AreaResult) => {
      this.success();
    }, () => {
      this.error()
    }, () => {
      this.globalService.getAll<AreaResult>(controllerName).subscribe((all: AreaResult) => {
        this.areas = all?.resultData
      })
    });
  }

  routeApiKey(areaId: any) {
    let path = `/area/${areaId}`;
    this.router.navigateByUrl(path);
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

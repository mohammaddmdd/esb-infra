import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {Module, ModuleResult} from "../_models/module";
import {ModuleState} from "../_models/enums/moduleState";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {Component, OnInit, ViewChild} from "@angular/core";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {PageChangeEvent, GridComponent, GridDataResult, PageSizeItem, RowClassArgs} from "@progress/kendo-angular-grid";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";

declare var $: any;

const controllerName = "Module";
const defaultItems: BreadCrumbItem[] = [
  {
    text: "",
    title: "Modules",
    icon: "home",
  }
];

@Component({
  selector: 'app-module',
  templateUrl: './module.component.html',
  styleUrls: ['./module.component.css'],
})


export class ModuleComponent implements OnInit {

  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<ModuleResult>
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
      data: this.modules.slice(this.skip, this.skip + this.pageSize),
      total: this.modules.length,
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
    this.globalService?.getAll<ModuleResult>(controllerName)?.subscribe((x: any) => {
      this.res = x as any as ModuleResult;
      this.modules = (x as any as ModuleResult).resultData;
    }, error => {
      this.error()
    })
  }

  states = Object.keys(ModuleState);
  modules: Module[] = [];
  res: ModuleResult = new ModuleResult();
  editedRowIndex: number | undefined = 0;
  formGroup: FormGroup | any;

  addHandler({sender}: { sender: any }): void {
    this.closeEditor(sender);
    this.formGroup = new FormGroup({
      'name': new FormControl('', Validators.required),
      'state': new FormControl(ModuleState.Inactive, Validators.required),
      'description': new FormControl(''),
    });
  }

  createNewModule(): Module {
    return new Module();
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
      'description': new FormControl(dataItem.description),
      'state': new FormControl(dataItem.state),
    });

    sender.editRow(rowIndex, this.formGroup);
  }


  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "module";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {
          this.success()
        }, error => {
          this.error()
        }, () => {
          this.globalService.getAll<ModuleResult>(controllerName).subscribe((all: ModuleResult) => {
            this.modules = all.resultData
          })
        });
      }
    });

  }

  closeEditor(grid: { closeRow: (arg0: number | any) => void; }) {
    this.editedRowIndex = undefined;
    this.formGroup = undefined;
  }

  public items: BreadCrumbItem[] = [...defaultItems];

  private saveData(inputData: any) {
    this.globalService.save<ModuleResult>([inputData], controllerName).subscribe((data: ModuleResult) => {

      this.success();
      this.globalService.getAll<ModuleResult>(controllerName).subscribe((all: ModuleResult) => {
        this.modules = all?.resultData
      })
    }, () => {
      this.error();
      this.globalService.getAll<ModuleResult>(controllerName).subscribe((all: ModuleResult) => {
        this.modules = all?.resultData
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
  }

  refreshModules(item: any): void {
    if (item == "success") {
      this.getResults();
    }
  }

}

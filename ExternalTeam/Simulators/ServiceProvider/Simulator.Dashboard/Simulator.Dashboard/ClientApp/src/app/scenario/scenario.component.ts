import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {FormBuilder} from "@angular/forms";
import {Component, OnInit} from '@angular/core';
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {ActivatedRoute, Router} from "@angular/router";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {Scenario, ScenarioResult} from "../_models/scenario";
import {HttpStatusCode} from "../_models/enums/httpStatusCode";
import {SimulatorState} from "../_models/enums/simulator-state";
import {BreadCrumbItem} from "@progress/kendo-angular-navigation";
import {ScenarioModalComponent} from "../scenario-modal/scenario-modal.component";
import {GridDataResult, PageChangeEvent, PageSizeItem} from "@progress/kendo-angular-grid";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";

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
  },
  {
    text: "Scenarios",
    title: "Scenarios",
  }
];
const controllerName = "Scenario"

@Component({
  selector: 'app-scenario',
  templateUrl: './scenario.component.html',
  styleUrls: ['./scenario.component.css']
})
export class ScenarioComponent implements OnInit {
  constructor(private globalService: GlobalService<ScenarioResult>, private modalService: NgbModal,
              private route: ActivatedRoute,
              private fb: FormBuilder,
              private router: Router
  ) {
    this.selectedApiId = this.route.snapshot.params['id'];
    this.selectedModuleId = this.route.snapshot.params['moduleId'];
  }

  public ngOnInit(): void {
    this.view = this.globalService.pipe(map(data => {
      process(<any[]>data, this.gridState)
    }));
    this.getAllScenarios();
  }

  public isNew: boolean;
  selectedApiId: number = 0;
  selectedModuleId: number = 0;
  selectedScenario: Scenario[];
  public editDataItem?: Scenario;
  public view: Observable<GridDataResult> | any;
  httpStatusCodes = Object.keys(HttpStatusCode);
  gridState: State | any = {sort: [], skip: 0, take: 10,};

  public onStateChange(state: State) {
    this.gridState = state;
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


  public items: BreadCrumbItem[] = [...defaultItems];
  simulatorState = SimulatorState.Scenario;
  currentUserRole = localStorage.getItem("role");

  public pageChange({skip, take}: PageChangeEvent): void {
    this.skip = skip;
    this.pageSize = take;
    this.loadItems();
  }

  private loadItems(): void {
    this.view = {
      data: this.selectedScenario.slice(this.skip, this.skip + this.pageSize),
      total: this.selectedScenario.length,
    };
  }

  routeScenario(apiId: number, id: number, role: number) {
    let showBtn = this.currentUserRole == '0' || this.currentUserRole != '0' && role != 0 ? "1" : "0";
    localStorage.setItem("showBtnInCondition", showBtn);
    let path = `/modules/${this.selectedModuleId}/apis/${apiId}/scenarios/${id}`;
    this.router.navigateByUrl(path);
  }

  public addHandler() {
    this.isNew = true;
    this.editDataItem = new Scenario();
    const scenarioModal = this.modalService.open(ScenarioModalComponent);
    scenarioModal.componentInstance.model = new Scenario();
    scenarioModal.componentInstance.save.subscribe((res: any) => {

      let scenario = <Scenario>res;
      scenario.apiId = this.selectedApiId;
      this.saveData(scenario);
    });
  }


  public editHandler({dataItem}: { dataItem: any }) {
    this.editDataItem = dataItem;
    this.isNew = false;
    let showEdit = this.currentUserRole == '0' || this.currentUserRole != '0' && dataItem.role != 0;
    const scenarioModal = this.modalService.open(ScenarioModalComponent);
    scenarioModal.componentInstance.model = dataItem;
    scenarioModal.componentInstance.showBtn = showEdit;
    scenarioModal.componentInstance.save.subscribe((res: any) => {

      let scenario = <Scenario>res;
      res.moduleId = this.selectedModuleId;
      res.apiId = this.selectedApiId;
      this.saveData(scenario);
    });
  }

  public cancelHandler() {
    this.editDataItem = undefined;
  }

  public saveHandler(scenario: Event) {

    this.saveData(scenario);
    this.editDataItem = undefined;
  }

  public onItemClick(item: any): void {
    const index = this.items.findIndex((i) => i.text === item.text);
    const url = this.items
      .slice(0, index + 1)
      .map((i) => i.text?.toLowerCase());
    if (index === 1) {
      url[index] = this.selectedModuleId.toString()
    }
    this.router.navigate(url);
  }

  private getAllScenarios() {
    this.globalService?.getAll<ScenarioResult>
    (`${controllerName}/GetScenarios/${this.selectedApiId}`)?.subscribe(
      (allScenario: ScenarioResult) => {
        if (allScenario.isSuccess)
          this.selectedScenario = allScenario.resultData;
        else {
          if (allScenario.failureType == 4)
            this.router.navigate(["../forbidden"]);
        }
      },
      err => {
        this.error()
      }, () => {
      })
  }

  private saveData(inputData: any) {
    this.globalService.save<ScenarioResult>([inputData], controllerName).subscribe((data: ScenarioResult) => {

      this.success()
    }, error => {
      this.error();
    }, () => {
      this.getAllScenarios()
    });
  }

  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "scenario";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {
          this.success();
        }, error => {
          this.error()
        }, () => {
          this.getAllScenarios();
        });
      }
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

  hasError: boolean = false;
  unSuccessMessage: string = "Error!";

  error() {
    $(".notify").addClass("active");
    $("#notifyType").addClass("failure");

    this.hasError = true;
    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 2000);
  };

  downloadFile(scenarioId: number, scenarioName: string, moduleApiName: string) {

    this.globalService.getByIdItem<void>(controllerName + "/Export", scenarioId).subscribe((data: any) => {

      this.downloadPostmanFile(data, moduleApiName, scenarioName);
      this.success();
    }, err => {
      if (err.status == 404)
        this.unSuccessMessage = "Can not find any condition for scenario '" + scenarioName + "'";
      else
        this.unSuccessMessage = "Error!"
      this.error();
    });
  }

  downloadPostmanFile(data: any, apiName: string, scenarioName: string): void {
    const blob: Blob = new Blob([data], {type: 'application/json'});
    const fileName: string = apiName + "-" + scenarioName + ".postman_collection.json";
    const objectUrl: string = URL.createObjectURL(blob);
    const a: HTMLAnchorElement = document.createElement('a') as HTMLAnchorElement;
    a.href = objectUrl;
    a.download = fileName;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(objectUrl);
  }
}

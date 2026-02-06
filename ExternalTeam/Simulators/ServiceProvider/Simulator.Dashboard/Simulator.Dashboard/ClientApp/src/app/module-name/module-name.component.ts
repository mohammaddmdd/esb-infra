import {Scenario} from "../_models/scenario";
import {Api, ApiResult} from "../_models/api";
import {ActivatedRoute} from "@angular/router";
import {Component, Input, OnInit} from '@angular/core';
import {Module, ModuleResult} from "../_models/module";
import {GlobalService} from "../_services/global-service";
import {SimulatorState} from "../_models/enums/simulator-state";

@Component({
  selector: 'module-name',
  templateUrl: './module-name.component.html',
  styleUrls: ['./module-name.component.css']
})
export class ModuleNameComponent implements OnInit {

  constructor(private route: ActivatedRoute, private globalService: GlobalService<ModuleResult>) {
  }

  ngOnInit(): void {

    if (this.simulatorState === SimulatorState.Api)
      this.getModuleName()
    if (this.simulatorState === SimulatorState.Scenario)
      this.getModuleApiName()
    if (this.simulatorState === SimulatorState.Condition)
      this.getScenarioName()
  }

  @Input() simulatorState: SimulatorState;
  moduleName?: string;
  apiName?: string;
  scenarioName?: string;
  moduleId: number;
  apiId: number;
  scenarioId: number;
  isError: boolean = false;
  errorMessage: string = "";

  checkRouteIds() {
    if (this.simulatorState === SimulatorState.Api)
      this.moduleId = this.route.snapshot.params['id'];
    if (this.simulatorState === SimulatorState.Scenario) {
      this.moduleId = this.route.snapshot.params['moduleId'];
      this.apiId = this.route.snapshot.params['id'];
    }
    if (this.simulatorState === SimulatorState.Condition) {
      this.moduleId = this.route.snapshot.params['moduleId'];
      this.apiId = this.route.snapshot.params['apiId'];
      this.scenarioId = this.route.snapshot.params['id'];
    }
  }

  getModuleName() {
    this.checkRouteIds();
    let controllerName = "Module/GetModuleItem";
    this.globalService?.getById<ModuleResult>(controllerName, this.moduleId)?.subscribe((x: any) => {

      let resultData = (x as any as ModuleResult).resultData;
      this.moduleName = (resultData as Module).name;
    }, error => {
      this.errorHandler(error)
    })
  }

  getModuleApiName() {
    this.checkRouteIds();
    this.globalService?.getById<ModuleResult>("Module/GetModuleItem", this.moduleId)?.subscribe((x: any) => {

      let resultData = (x as any as ModuleResult).resultData;
      this.moduleName = (resultData as Module).name;
    }, error => {
      this.errorHandler(error)
    }, () => {

      this.globalService?.getById<ApiResult>("ModuleApi/GetModuleApiItem", this.apiId)?.subscribe((x: any) => {

        let resultData = x.resultData;
        this.apiName = `${(resultData as Api).name}`;
      }, error => {
        this.errorHandler(error)
      })
    })
  }

  getScenarioName() {
    this.checkRouteIds();
    this.globalService?.getById<ModuleResult>("Module/GetModuleItem", this.moduleId)?.subscribe((x: any) => {

      let resultData = (x as any as ModuleResult).resultData;
      this.moduleName = (resultData as Module).name;
    }, error => {
      this.errorHandler(error)
    }, () => {
      this.globalService?.getById<ApiResult>("ModuleApi/GetModuleApiItem", this.apiId)?.subscribe((x: any) => {

        let resultData = x.resultData;
        this.apiName = `${(resultData as Api).name}`;
      }, error => {
        this.errorHandler(error)
      }, () => {
        this.globalService?.getById<ModuleResult>("Scenario/GetScenarioItem", this.scenarioId)?.subscribe((x: any) => {

          let resultData = x.resultData;
          let scenarioItem = resultData as Scenario;
          localStorage.setItem("scenarioRoleId", scenarioItem.userRoleId);
          this.scenarioName = `${scenarioItem.name}`;
        }, error => {
          this.errorHandler(error)
        })
      })
    })
  }

  private errorHandler(message: string) {
    this.isError = true;
    this.errorMessage = message;
  }
}

import {Component, EventEmitter, OnInit, Output} from '@angular/core';
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {GlobalService} from "../_services/global-service";
import {ModuleResult} from "../_models/module";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {GenerateSimulator} from "../_models/generate-simulator";

const controllerName = "Module";

@Component({
  selector: 'app-generate-simulation',
  templateUrl: './generate-simulation.component.html',
  styleUrls: ['./generate-simulation.component.css']
})
export class GenerateSimulationComponent implements OnInit {

  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<ModuleResult>) {
  }

  isCheck: boolean;

  ngOnInit(): void {
  }

  public opened = false;

  public isShow = false;
  message: string = "";
  public generateSimulatorForm: FormGroup = new FormGroup({
    url: new FormControl('', Validators.required)
  })
  isEsb: boolean = true;

  @Output() generateSimulationEvent = new EventEmitter<string>();

  setIsEsb() {
    this.isEsb = true;
  }

  setIsThirdParty() {
    this.isEsb = false;
  }

  currentUrl: string;

  onSearch(e: Event): void {
    e.preventDefault();
    let formData = this.generateSimulatorForm.value;
    let methodName: string;
    if (this.isEsb)
      methodName = 'InquirySimulateEsb';
    else
      methodName = 'InquirySimulateThirdParty';
    this.currentUrl = formData.url;
    this.simulate(methodName, formData.url);
  }

  simulate(method: string, url: string) {
    let generateSimulator: GenerateSimulator = new GenerateSimulator();
    generateSimulator.path = url;
    this.globalService
      .post<ModuleResult>(`${controllerName}/${method}`, generateSimulator)?.subscribe((x: any) => {
      let moduleResult = x as unknown as ModuleResult;
      this.opened = true;
      this.manageAlert(moduleResult.rsCode);
      this.generateSimulationEvent.emit("success")
    }, error => {
      this.opened = true;
      this.manageAlert(error.error.rsCode, error.error.message)
    });
  }


  public close(status: string): void {
    console.log(`Dialog result: ${status}`);
    this.opened = false;
  }

  public generateAutomaticSimulation() {
    let methodName: string
    if (this.isEsb)
      methodName = "SimulateESB";
    else methodName = "SimulateThirdParty";
    this.close("pressed yes btn");
    this.simulate(methodName, this.currentUrl);
  }

  manageAlert(rsCode: number | any, msg?: string | any) {
    if (rsCode == 1) {
      this.isShow = false;
      this.message = `<p style="margin: 30px; text-align: center;">Operation is successful.</p>`;
    } else if (rsCode == 2) {
      this.isShow = true;
      this.message = msg != ""
        ? msg
        : '<p style="margin: 30px; text-align: center;">Simulated data already exist for this url</p>' +
        '<p style="margin: 30px; text-align: center;">Do you want to replace it?</p>';

    } else {
      this.isShow = false;
      this.message = msg != ""
        ? msg
        : `<p style="margin: 30px; text-align: center;">Operation is unsuccessful.</p>`;
    }
  }
}

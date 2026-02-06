import {Component, EventEmitter, HostListener, Input, OnInit, Output} from '@angular/core';
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {Scenario} from "../_models/scenario";

@Component({
  selector: 'app-scenario-modal',
  templateUrl: './scenario-modal.component.html',
  styleUrls: [ './scenario-modal.component.css'],
})
export class ScenarioModalComponent implements OnInit {

  ngOnInit(): void {
  }

  @Input() isNew = false;

  @Input() public showBtn: boolean;
  @Input()
  public set model(scenario: Scenario) {
    if (scenario.name === undefined) {
      this.isNew = true
      this.showBtn=true;
    }
    this.scenarioForm.reset(scenario);
    this.active = scenario !== undefined;
  }


  constructor(public activeModal: NgbActiveModal) {
  }

  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() save: EventEmitter<Scenario> = new EventEmitter();

  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }

  public active = true;
  public scenarioForm: FormGroup = new FormGroup({
    id: new FormControl(),
    name: new FormControl('', Validators.required),
    responseHeader: new FormControl(),
    httpStatusCode: new FormControl(),
    contentType: new FormControl(),
    state: new FormControl(),
    responseBody: new FormControl(),
    description: new FormControl(),
  });
  responseHeaderTitle=`Header sample --> {"key":"value"}`;
  responseBodyTitle=`Body sample --> {"cvv2":"123"} OR "cvv2":"123"`;
  public onSave(e: Event): void {
    e.preventDefault();
    this.save.emit(this.scenarioForm.value);
    this.active = false;
    this.activeModal.close();
  }

  contentTypes: Array<string> = [
    "text/css",
    "text/csv",
    "text/xml",
    "text/html",
    "text/plain",
    "text/javascript",
    "application/xml",
    "application/json",
    "application/javascript",
    "application/x-www-form-urlencoded"
  ];
  httpStatusCodes: Array<string> = [
    "Continue",
    "OK",
    "NoContent",
    "Ambiguous",
    "BadRequest",
    "Unauthorized",
    "RequestTimeout",
    "NotFound",
    "InternalServerError",
    "ServiceUnavailable",
  ]
  states: Array<string> = [
    "Inactive",
    "Active",
  ]

}

import {Component, Input, Output, EventEmitter, HostListener, OnInit} from '@angular/core';
import {Validators, FormGroup, FormControl} from '@angular/forms';
import {Api} from "../_models/api";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {GlobalService} from "../_services/global-service";
import {Template, TemplateResult} from "../_models/template";


declare var $: any;

@Component({
  selector: 'api-modal',
  styleUrls: ['./api-modal.component.css'],
  templateUrl: './api-modal.component.html',
})
export class ApiModalComponent implements OnInit {
  public active = true;
  @Input() isNew = false;
  @Input() public showItem: boolean;
  @Input() public isUseEncryption: boolean;
  @Input() public tempId: any;

  @Input()
  public set model(api: Api) {
    if (api.name === undefined) {
      this.isNew = true;
      this.showItem = true;
    }

    this.editForm.reset(api);
    this.active = api !== undefined;
  }
  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() save: EventEmitter<Api> = new EventEmitter();
  isChecked: boolean = false

  constructor(public activeModal: NgbActiveModal,
              private globalService: GlobalService<TemplateResult>) {
  }

  ngOnInit(): void {
    this.getTemplates();
    if (!this.isNew) {
      if (this.isUseEncryption) {
        this.checkedEncryption = true;
        this.isChecked = true
      }
    }

  }

  public editForm: FormGroup = new FormGroup({
    id: new FormControl(),
    name: new FormControl('', Validators.required),
    soapAction: new FormControl(),
    description: new FormControl(),
    path: new FormControl(''),
    timeOut: new FormControl(null),
    failedHeaders: new FormControl(),
    successHeaders: new FormControl(''),
    failedBody: new FormControl(''),
    successBody: new FormControl(''),
    contentType: new FormControl(),
    httpMethod: new FormControl('', Validators.required),
    executeMode: new FormControl('', Validators.required),
    successHttpStatusCode: new FormControl('', Validators.required),
    failedHttpStatusCode: new FormControl('', Validators.required),
    state: new FormControl("", [Validators.required]),
    uniqueIdentifier: new FormControl(''),
    template: new FormControl('', [Validators.required]),
    templateId: new FormControl(),
    generalKey: new FormControl(''),
    privateKey: new FormControl(''),
    privateKeyPem: new FormControl(''),
    publicKey: new FormControl(''),
    publicKeyPem: new FormControl(''),
  });

  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }
  checkedEncryption = false;

  public onSave(e: Event): void {
    e.preventDefault();
    this.editForm.value.templateId = this.editForm.value.template.value;
    this.save.emit(this.editForm.value);
    this.active = false;
    this.activeModal.close();
  }

  executeModes: Array<string> = [
    "Normal",
    "Success",
    "Failed",
    "Timeout",
    "Random"
  ];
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
  httpMethods: Array<string> = [
    "GET",
    "PUT",
    "POST",
    "HEAD",
    "PATCH",
    "DELETE",
    "OPTIONS",
  ]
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

  responseHeaderTitle = `Header sample --> {"key":"value"}`;

  responseBodyTitle = `Body sample --> {"cvv2":"123"} OR "cvv2":"123"`;


  useEncryptionChecked() {
    if (!this.checkedEncryption) {
      this.checkedEncryption = true;
    } else
      this.checkedEncryption = false;
  }

  templates: Array<{ text: string; value: number; inStock: boolean }> = [];
  public defaultItem: { text: string; value?: any; inStock: boolean } = {
    text: "Select item...",
    value: null,
    inStock: false
  };

  public itemDisabled(itemArgs: { dataItem: any; index: number }) {
    return !itemArgs.dataItem.inStock;
  }

  getTemplates() {
    this.globalService
      .getAll<TemplateResult>(`Template`)?.subscribe((x: any) => {
      let tempResult = x as unknown as TemplateResult;
      if (tempResult.isSuccess) {
        tempResult.resultData.forEach((item: Template) => {
          this.templates.push({text: item.name, value: item.id, inStock: true});
        });
      }


    }, error => {
    }, () => {
      if (!this.isNew) {
        this.mapTemplate(this.tempId);

      }
    })
  }

  mapTemplate(templateId: any) {
    let temp = this.templates.find(t => t.value === templateId);
    this.editForm.patchValue({
      template: {
        text: temp?.text,
        value: temp?.value,
        inStock: temp?.inStock
      }
    });
  }
}

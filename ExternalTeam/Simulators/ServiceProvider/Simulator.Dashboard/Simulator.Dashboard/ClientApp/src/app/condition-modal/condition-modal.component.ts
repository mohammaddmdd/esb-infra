import {Component, EventEmitter, HostListener, Input, OnInit, Output} from '@angular/core';
import {FormControl, FormGroup} from "@angular/forms";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {Condition} from "../_models/condition";
import {GlobalService} from "../_services/global-service";
import {Template, TemplateRes, TemplateResult} from "../_models/template";
import {ActivatedRoute} from "@angular/router";

@Component({
  selector: 'app-condition-modal',
  templateUrl: './condition-modal.component.html',
  styleUrls: ['./condition-modal.component.css']
})
export class ConditionModalComponent implements OnInit {
  constructor(
    public activeModal: NgbActiveModal,
    private globalService: GlobalService<TemplateResult>) {
  }

  ngOnInit(): void {
    if (this.data.operator === null
      && this.data.keyCell === null
      || this.data.operator === undefined
      && this.data.keyCell === undefined) {
      this.isNew = true;
      this.ignoreCase = true;
      this.isInclusive = true;
      // }
      // if (this.data.operator === undefined && this.data.keyCell === undefined) {
      //   this.isNew = true;
      //   this.ignoreCase = true;
      //   this.isInclusive = true;
    } else {
      debugger
      this.ignoreCase = this.data.ignoreCase;
      this.isInclusive = this.data.isInclusive;
      this.isNew = false;
      this.templateAreaValue = this.data.keyValue;
    }
    if (this.data.operator != null)
      this.isBraces = true
    else {
      this.checkKeyCell(this.data.keyCell);
      this.isBraces = false
    }
    this.checkStatementFormValidate();
    this.checkBraceFormValidate();
  }


  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }

  public active = true;
  public conditionForm: FormGroup = new FormGroup({
    id: new FormControl(),
    key: new FormControl(),
    description: new FormControl(),
    keyCell: new FormControl(),
    keyValue: new FormControl(),
    ignoreCase: new FormControl(),
    isInclusive: new FormControl(),
    operator: new FormControl(),
  });
  @Input() isNew: boolean;
  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() passEntry: EventEmitter<any> = new EventEmitter();
  @Input() public data: any;
  @Input() public currentUserRole: string;
  @Input() public dataRole: number;
  @Input() public selectedApiId: number;

  @Input()
  public set model(condition: Condition) {
    this.conditionForm.reset(condition);
    this.active = condition !== undefined;
  }

  keyValueTitle: string;

  public onSaveBrace(e: Event): void {
    e.preventDefault();
    let form = this.conditionForm.value;
    this.checkBrace(form);
    form.id = this.data.ID;
    this.passEntry.emit(form);
    this.active = false;
    this.activeModal.close();
  }


  public onSaveStatement(e: Event): void {
    e.preventDefault();
    let form = this.conditionForm.value;
    this.checkBrace(form);
    form.id = this.data.ID;
    form.ignoreCase = this.ignoreCase != null ? this.ignoreCase : false;
    form.isInclusive = this.isInclusive != null ? this.isInclusive : false;
    this.passEntry.emit(this.conditionForm.value);
    this.active = false;
    this.activeModal.close();
  }

  closeForm(): void {
    this.active = false;
    this.cancel.emit();
  }


  public keyCells: Array<string> = [
    "Body",
    "Header",
    "QueryString",
    "Template"
  ];
  public operators: Array<string> = [
    "OR",
    "AND",
  ];

  isBraces = true;
  ignoreCase = true;
  isInclusive = true;

  changeBraceState() {
    if (this.isNew) {

      this.checkBraceFormValidate()
    }
    this.isBraces = !this.isBraces;

  }

  changeItem(formData: FormGroup | any) {
    if (this.isNew) {
      formData.reset();
    } else {
      let form = this.conditionForm.value;
      if (!this.isBraces && form.keyCell != null && form.keyValue != null)
        this.checkStatementFormValidate()
      if (this.isBraces && form.operator != null)
        this.checkBraceFormValidate()
    }
    formData.id = this.data.ID;
  }

  changeIgnore() {
    this.ignoreCase = !this.ignoreCase;
  }

  changeInclusive() {
    this.isInclusive = !this.isInclusive;
  }

  private checkBrace(form: any) {
    if (!this.isBraces) {
      form.operator = null;
    } else {
      form.ignoreCase = null;
      form.isInclusive = null;
      form.keyValue = null;
      form.keyCell = null;
    }
  }

  private checkKeyCell(data: string) {
    if (data === "Header")
      this.keyValueTitle = 'Header sample --> {"key":"value"}';
    if (data === "Body")
      this.keyValueTitle = 'Body sample --> {"cvv2":"123"} OR "cvv2":"123"';
    if (data === "QueryString")
      this.keyValueTitle = 'QueryString sample --> cardNumber=123 OR  cardNumber=123&cvv2=456';
  }

  onValueChange(data: string) {
    this.checkBraceFormValidate();
    this.checkKeyCell(data);
    if (data == "Template") {
      this.isTemplate = true;
      this.getRelatedTemplate();
    } else {
      this.isTemplate = false;
      this.isShowBeautify = false;
      this.templateAreaValue = "";
    }
  }


  checkStatementFormValidate() {
    let form = this.conditionForm.value;
    return !(!this.isBraces && form.keyCell != null && form.keyValue != null && form.keyValue != "");

  }

  checkBraceFormValidate() {
    let form = this.conditionForm.value;
    return !(this.isBraces && form.operator != null);
  }

  changeOperator(data: any) {
    if (data.dataItem != null)
      this.checkBraceFormValidate();
  }

  public templateAreaValue: string | any = "";

  getRelatedTemplate() {
    this.globalService
      .getById<TemplateRes>(`Template/GetByModuleApiId`, this.selectedApiId)?.subscribe((x: any) => {

      let tempResult = x as unknown as TemplateRes;
      if (tempResult.isSuccess) {
        this.templateAreaValue = tempResult.resultData.content
      }
    })
  }

  isShowBeautify = false;
  isTemplate: boolean = false;

  onBeautify() {
    this.isShowBeautify = true;
    this.beautifyString(this.templateAreaValue);
  }

  beautifyString(body: any) {
    try {
      this.data = JSON.parse(body);
    } catch (e) {
      this.data = 'JSON Data is not valid';
    }
  }
}



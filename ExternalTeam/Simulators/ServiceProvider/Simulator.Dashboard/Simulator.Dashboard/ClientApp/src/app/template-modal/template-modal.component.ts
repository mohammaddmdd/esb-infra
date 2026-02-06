import {Component, Input, Output, EventEmitter, HostListener, OnInit} from '@angular/core';
import {Validators, FormGroup, FormControl} from '@angular/forms';
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {GlobalService} from "../_services/global-service";
import {Template, TemplateResult} from "../_models/template";

@Component({
  selector: 'app-template-modal',
  templateUrl: './template-modal.component.html',
  styleUrls: ['./template-modal.component.css']
})
export class TemplateModalComponent implements OnInit {
  public active = true;
  @Input() isNew: boolean;
  @Input() public showItem: boolean;

  @Input()
  public set model(template: Template) {
    this.templateForm.reset(template);
  }

  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() save: EventEmitter<Template> = new EventEmitter();

  constructor(public activeModal: NgbActiveModal) {
  }

  ngOnInit(): void {
  }

  public templateForm: FormGroup = new FormGroup({
    id: new FormControl(),
    name: new FormControl('', Validators.required),
    kind: new FormControl('', Validators.required),
    content: new FormControl(''),
  });

  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }

  public onSave(e: Event): void {
    e.preventDefault();
    this.save.emit(this.templateForm.value);
    this.active = false;
    this.activeModal.close();
  }
}

import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {Component, Output, EventEmitter, HostListener, OnInit} from '@angular/core';
import {Validators, FormGroup, FormControl} from '@angular/forms';
import {User} from "../_models/user";

@Component({
  selector: 'app-password-modal',
  templateUrl: './password-modal.component.html',
  styleUrls: ['./password-modal.component.css']
})
export class PasswordModalComponent {
  constructor(public activeModal: NgbActiveModal) {
  }

  public active = true;
  public passForm: FormGroup = new FormGroup({
    id: new FormControl(),
    currentPassword: new FormControl('', Validators.required),
    newPassword: new FormControl('', Validators.required)
  });

  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() save: EventEmitter<User> = new EventEmitter();

  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }

  public onSave(e: Event): void {
    e.preventDefault();
    this.save.emit(this.passForm.value);
    this.active = false;
    this.activeModal.close();
  }

}


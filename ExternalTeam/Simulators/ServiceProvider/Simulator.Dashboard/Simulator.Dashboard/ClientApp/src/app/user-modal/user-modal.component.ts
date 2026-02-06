import {Component, EventEmitter, HostListener, Input, OnInit, Output} from '@angular/core';
import {FormControl, FormGroup, Validators} from '@angular/forms';
import {User, UserResult} from "../_models/user";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {RestrictedRoleType, RoleType} from "../_models/enums/roleType";
import {StateType} from "../_models/enums/stateType";
import {AreaResult} from "../_models/area";
import {GlobalService} from "../_services/global-service";


declare var $: any;


@Component({
  selector: 'user-modal',
  styleUrls: ['./user-modal.component.css'],
  templateUrl: './user-modal.component.html',
})

export class UserModalComponent implements OnInit {
  constructor(public activeModal: NgbActiveModal, private globalService: GlobalService<AreaResult>) {
  }

  ngOnInit(): void {
  }

  isSuperAdmin = localStorage.getItem("role") == '0';
  isAdmin = localStorage.getItem("role") == '1';
  public active = true;

  @Input() isNew = false;

  @Input() areas: string[];

  @Input()
  public set model(user: User) {
    this.formModel = user;

    this.editForm.reset(user);
    if (user.firstName === undefined || user.id == 0)
      this.isNew = true

    this.active = user !== undefined;
  }

  roles = this.getRoles();
  states = Object.keys(StateType);
  @Output() cancel: EventEmitter<any> = new EventEmitter();
  @Output() save: EventEmitter<any> = new EventEmitter();

  public getRoles() {
    if (localStorage.getItem("role") == "0")
      return Object.keys(RoleType);
    else if (localStorage.getItem("role") == "1")
      return Object.keys(RestrictedRoleType);
    else
      return ['User'];
  }

  @HostListener('window:popstate', ['$event'])
  dismissModal() {
    this.activeModal.close();
  }

  formModel: User;
  public editForm: FormGroup = new FormGroup({
    id: new FormControl(),
    firstName: new FormControl('', Validators.required),
    lastName: new FormControl('', Validators.required),
    description: new FormControl(),
    mobileNumber: new FormControl(''),
    state: new FormControl(StateType.Active, this.isAdmin || this.isSuperAdmin ? [Validators.required] : []),
    role: new FormControl(RoleType.User, this.isAdmin || this.isSuperAdmin ? [Validators.required] : []),
    areaId: new FormControl('', this.isAdmin || this.isSuperAdmin ? [Validators.required] : []),
    userName: new FormControl('', this.isAdmin || this.isSuperAdmin ? [Validators.required] : []),
    password: new FormControl('', (this.isAdmin || this.isSuperAdmin) && this.isNew ? [Validators.required] : []),
  });

  public onSave(e: Event): void {
    e.preventDefault();
    let val = <User>this.editForm.value;
    this.save.emit(val);
    this.active = false;
    this.activeModal.close();
  }

}

import {Component, EventEmitter, Input, OnInit, Output} from '@angular/core';
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {Template} from "../_models/template";

@Component({
  selector: 'app-delete-dialog',
  templateUrl: './delete-dialog.component.html',
  styleUrls: ['./delete-dialog.component.css']
})
export class DeleteDialogComponent implements OnInit {

  constructor(public activeModal: NgbActiveModal) { }

  ngOnInit(): void {
  }
  @Input() public recordName: string;
  @Input() public controllerName: string;
  @Output() confirm: EventEmitter<boolean> = new EventEmitter();
  confirmDelete(){
    this.confirm.emit(true);
    this.activeModal.close();
  }
  close(){
    this.activeModal.close();
  }
}

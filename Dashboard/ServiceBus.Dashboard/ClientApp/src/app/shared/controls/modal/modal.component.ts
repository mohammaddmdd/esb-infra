import { Component, OnInit, EventEmitter, Output } from "@angular/core";
import { SharedDataService } from "../../../shared/sharedData.service";

@Component({
  selector: 'esb-modal',
  templateUrl: './modal.component.html',
  styleUrls: ['./modal.component.css']
})
export class ModalComponent implements OnInit {

  public message: any;
  @Output('onModalYesConfirmClicked') public onModalYesConfirmClicked = new EventEmitter<any>();
  @Output('onModalNoConfirmClicked') public onModalNoConfirmClicked = new EventEmitter<any>();

  constructor(private sharedData: SharedDataService) { }

  ngOnInit(): void {
    this.sharedData.currentData.subscribe(data => {
      this.message = data;
    });
  }

  onYesConfirmClicked() {
    this.onModalYesConfirmClicked.emit();
  }

  onNoConfirmClicked() {
    this.onModalNoConfirmClicked.emit();
  }
}

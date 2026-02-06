import { Component, Input, OnInit } from "@angular/core";
import { ProblemDetail } from "../../models/problemDetail.model";


@Component({
  selector: 'esb-serverMessageViewer',
  templateUrl: './serverMessageViewer.component.html'
})
export class ServerMessageViewerComponent implements OnInit {

  @Input('problemDetail') problemDetail: ProblemDetail;
  @Input('rowIndex') rowIndex: number = -1;
  @Input('listName') listName: string = '';
  @Input('errorProperty') property: string;
  @Input('serverErrorCss') serverErrorCss: string;



  ngOnInit(): void {
   
  }
}

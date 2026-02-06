import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { NotifierModel } from "../../models/notifier.model";
import { ApiWithState } from "../../models/module/api/apiwithstate";
import { ApiService } from "../../../ESB/Components/modules/modulesApi/api.service";

@Component({
  selector: 'esb-apiViewer',
  templateUrl: './apiViewer.component.html'
})
export class ApiViewerComponent implements OnInit, OnDestroy {

  public apiModel: ApiWithState = new ApiWithState();
  @Input('apiId') apiId: number;
  @Input('notifier') subject;

  constructor(private apiService: ApiService) {
  }

  ngOnInit(): void {

    this.apiService.getApiByApiId(this.apiId).subscribe(
      (response) => {
        this.apiModel = response;
        let notifierModel: NotifierModel = new NotifierModel(true, response);
        this.subject.next(notifierModel);
      },
      (error) => {
        let notifierModel: NotifierModel = new NotifierModel(false, error);
        this.subject.next(notifierModel);
      });
  }

  ngOnDestroy(): void {
    this.subject.complete();
  }
}

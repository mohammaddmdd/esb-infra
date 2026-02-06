import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { NotifierModel } from "../../models/notifier.model";
import { ApiStepModel } from "../../models/module/api/apiStep/apiStepModel";
import { ApiStepService } from "../../../ESB/Components/modules/modulesApi/apiSteps/apiStep.service";

@Component({
  selector: 'esb-stepViewer',
  templateUrl: './stepViewer.component.html'
})
export class StepViewerComponent implements OnInit, OnDestroy {

  public apiStepModel: ApiStepModel = new ApiStepModel();
  @Input('apiStepId') stepId: string;
  @Input('notifier') subject;

  constructor(private apiStepService: ApiStepService) {
  }

  ngOnInit(): void {
    this.apiStepService.getApiStep(this.stepId).subscribe(
      (response) => {
        this.apiStepModel = response;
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

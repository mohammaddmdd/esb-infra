import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { SubscriptionModel } from "../../models/subscription/subscription.model";
import { NotifierModel } from "../../models/notifier.model";
import { SubscriptionManagement } from "../../../ESB/Components/subscription/subscription.management";

@Component({
  selector: 'esb-SubscriptionViewer',
  templateUrl: './subscriptionViewer.component.html'
})
export class SubscriptionViewerComponent implements OnInit, OnDestroy {

  public subscriptionModel: SubscriptionModel = new SubscriptionModel();
  @Input('subscriptionId') subscriptionId: number;
  @Input('notifier') subject;

  constructor(private subscriptionManager: SubscriptionManagement) {
  }

  ngOnInit(): void {
    this.subscriptionManager.getSubscription(this.subscriptionId).subscribe(
      (data) => {
        this.subscriptionModel = data;
        let notifierModel: NotifierModel = new NotifierModel(true, this.subscriptionModel);
        this.subject.next(notifierModel);
      },
      (error) => {
        let notifierModel: NotifierModel = new NotifierModel(false, error);
        this.subject.next(notifierModel);
      }
    );
  }

  ngOnDestroy(): void {
    this.subject.complete();
  }
}

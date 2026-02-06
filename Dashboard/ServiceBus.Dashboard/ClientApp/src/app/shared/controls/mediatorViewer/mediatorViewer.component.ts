import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { handleException } from "../../common/utility";
import { ToastrService } from "ngx-toastr";
import { Subject } from "rxjs";
import { NotifierModel } from "../../models/notifier.model";
import { ZoneTypeEnum } from "../../models/enum/zoneType.enum";
import { MediatorViewModel } from "../../models/mediator/mediatorView.model";
import { MediatorManagment } from "../../../ESB/Components/mediators/mediator.management";

@Component({
  selector: 'esb-mediatoriViewer',
  templateUrl: './mediatorViewer.component.html'
})
export class MediatorViewerComponent implements OnInit, OnDestroy {

  public mediatorModel: MediatorViewModel = new MediatorViewModel();
  @Input('mediatorId') mediatorId: string;
  @Input('notifier') subject;

  constructor(private mediatorManager: MediatorManagment, private zoneTypeEnum: ZoneTypeEnum) {
  }

  ngOnInit(): void {

    this.mediatorManager.getMediator(this.mediatorId).subscribe(
      (response) => {
        this.mediatorModel = response;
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

  public getZoneTypeName(zone: string): string {
    return this.zoneTypeEnum.getZoneNameById(zone);
  }
}

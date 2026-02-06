import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { handleException } from "../../common/utility";
import { ToastrService } from "ngx-toastr";
import { Subject } from "rxjs";
import { NotifierModel } from "../../models/notifier.model";
import { ModuleStatusEnum } from "../../models/enum/modulestatus.enum";
import { ModuleViewModel } from "../../models/module/moduleView.model";
import { ModuleManagment } from "../../../ESB/Components/modules/module.management";

@Component({
  selector: 'esb-moduleViewer',
  templateUrl: './moduleViewer.component.html'
})
export class ModuleViewerComponent implements OnInit, OnDestroy {

  public moduleModel: ModuleViewModel = new ModuleViewModel();
  @Input('moduleId') moduleId: number;
  @Input('notifier') subject;

  constructor(private moduleManager: ModuleManagment) {
  }

  ngOnInit(): void {

    this.moduleManager.getModule(this.moduleId).subscribe(
      (response) => {
        this.moduleModel = response;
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

  isModuleRestful(module: ModuleViewModel): boolean {
    return module.moduleType == ModuleStatusEnum.Restful;
  }

  public getModuleTypeName(id: number): string {
    return ModuleStatusEnum.getModuleTypeNameById(id);
  }
}

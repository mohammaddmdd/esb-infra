import { Component, OnInit } from "@angular/core";
import { BaseComponent } from "../../../../shared/base.component";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { WorkflowService } from "../workflow.service";

declare function insertAtCursorById(elementId: string, elementIdOfValu: string);

@Component({
    selector: 'app-workflow-overviewComponent',
    templateUrl: './overview.component.html',
    styleUrls: ['./modal.component.css'],
    host: { '(window:keydown)': 'hotkeys($event)' }
})
export class WorkflowOverviewComponent extends BaseComponent implements OnInit {
    public componentName: string = "WorkflowOverview";
   
    constructor(private workflowService: WorkflowService, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
        private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
        super(toasterPara, languageManagerParameter);
    }

    ngOnInit(): void {
       
    }

    public getIsComponentDirty(): boolean {
        return false;
    }
}

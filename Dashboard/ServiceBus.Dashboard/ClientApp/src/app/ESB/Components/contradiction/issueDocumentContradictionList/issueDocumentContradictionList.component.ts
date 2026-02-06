import { Component, OnInit, ViewChild } from "@angular/core";
import { Router, ActivatedRoute } from "@angular/router";
import { NgForm } from "@angular/forms";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../shared/base.component";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { process, State } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ContradictionInputModel, ContradictionModel } from "../../../../shared/models/contradiction/contradiction.model";
import { ContradictionalService } from "../contradiction.service";
import * as moment from 'jalali-moment';
import { handleException, validateForm, datePickerConfig, cloneObject, saveState, setState } from "../../../../shared/common/utility";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { saveAs as importedSaveAs } from "file-saver";

@Component({
    selector: 'app-issueDocumentContradictionList',
    host: { '(window:keydown)': 'hotkeys($event)' },
    templateUrl: './issueDocumentContradictionList.component.html'
})
export class IssueDocumentContradictionListComponent extends BaseComponent implements OnInit {
    public componentName: string = "ssueDocumentContradictionList";
    public getIsComponentDirty(): boolean {
        return false;
    }

    private userAccessList: UserAccess = new UserAccess();
    public gridData: any[];
    public kendoConsts: KendoConsts = new KendoConsts();
    public contradictionList: ContradictionModel[] = [];
    public fromDateTxt: string;
    public toDateTxt: string;
    datePickerConfig: any
    public state: State = {
        skip: 0,
        take: this.kendoConsts.defaultTakeCount,
        filter: {
            logic: 'and',
            filters: []
        }
    };
    public selectableSettings: SelectableSettings;
    public selectedGridIds: string[] = [];

    constructor(private sharedData: SharedDataService, private router: Router, private route: ActivatedRoute,
        private toasterPara: ToastrService, private contradictionalService: ContradictionalService, private translateServiceParameter: LanguageManagerService, private jalaliPipe: JalaliPipe) {
        super(toasterPara, translateServiceParameter);
        this.setSelectableSettings();
    }

    ngOnInit() {
        this.sharedData.currentUserAccessData.subscribe(data => {
            this.userAccessList = data;
            if (this.userAccessList.isAdmin !== undefined)
                this.CheckAccess();
            else
                this.GetUserAccessList();
        });
        this.getIssueDocumentTradictionList();
        this.datePickerConfig = datePickerConfig;
    }

    GetUserAccessList() {
        super.setIsLoading(true);
        this.sharedData.getUserAccessList().subscribe(
            (response) => {
                this.userAccessList = null;
                if (response) {
                    this.userAccessList = response;
                    this.CheckAccess();
                }
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }

    CheckAccess() {
        // if (!this.userAccessList.isAdmin) {
        //   if (this.userAccessList.actions.length > 0) {
        //     //this.ManageAccesses();
        //   }
        // } else {
        //   this.HasSearchAccess = true;
        //   this.HasUpdateAccess = true;
        //   this.HasDeleteAccess = true;
        // }
    }

    public dataStateChange(state): void {
        this.state = state;
        this.gridData = process(cloneObject(this.contradictionList), this.state) as any;
    }

    onPreviewSubmit(form: NgForm) {
        let isFormValid: boolean = validateForm(form);
        //This essential because DateTimePicker not work properly for 1399-06-31
        isFormValid = true;
        //
        if (isFormValid) {
            this.getIssueDocumentTradictionList();
        }
    }

    getIssueDocumentTradictionList() {
        let fromDate: Date = null;
        let toDate: Date = null;
        if (this.fromDateTxt) {
            if (!moment.utc(this.fromDateTxt, 'jYYYY-jMM-jDD').isValid()) {
                super.getToastr().error("فرمت تاریخ شروع نامعتبر است.", "");
                return;
            }
            else
                fromDate = new Date(moment.utc(this.fromDateTxt, 'jYYYY-jMM-jDD').toISOString());
        }


        if (this.toDateTxt) {
            if (!moment.utc(this.toDateTxt, 'jYYYY-jMM-jDD').isValid()) {
                super.getToastr().error("فرمت تاریخ پایان نامعتبر است.", "");
                return;
            }
            else
                toDate = new Date(moment.utc(this.toDateTxt, 'jYYYY-jMM-jDD').toISOString());
        }

        if (fromDate && toDate && fromDate > toDate) {
            super.getToastr().error("تاریخ شروع بزرگتر از تاریخ خاتمه است.", "");
            return;
        }

        let filterModel: ContradictionInputModel = new ContradictionInputModel();
        filterModel.fromDate = fromDate ? fromDate : null;
        filterModel.toDate = toDate ? toDate : null;
        //toDateString()

        super.setIsLoading(true);
        this.contradictionalService.getIssueDocumentContradictionals(filterModel).subscribe(
            (response) => {
                this.contradictionList = null;
                this.contradictionList = response;
                this.dataStateChange(this.state);
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }

    public setSelectableSettings(): void {
        this.selectableSettings = {
            checkboxOnly: false,
            mode: 'multiple'
        };
    }

    public onSelectedKeysChange(e) {

    }

    public onInquiry() {
        if (this.selectedGridIds.length == 0) {
            super.getToastr().warning("حداقل یک سطر باید انتخاب گردد", "");
            return;
        }

        super.setIsLoading(true);
        this.contradictionalService.getIssueDocumentInquiry(this.selectedGridIds).subscribe(
            (response: Blob) => {
                if (response == null || response.size == 0)
                    super.getToastr().success("عملیات با موفقیت انجام شد", "");
                else {
                    let thefile = new Blob([response], { type: response.type })
                    this.selectedGridIds = [];
                    importedSaveAs(response, "Transactions.xlsx");
                    super.getToastr().error("عملیات انجام گردید. نتیجه(آیتم های به خطا خورده) در قالب فایل اکسل دانلود گردید.", "");
                }
                
                this.selectedGridIds = [];
                super.setIsLoading(false);
                this.getIssueDocumentTradictionList();
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }
}

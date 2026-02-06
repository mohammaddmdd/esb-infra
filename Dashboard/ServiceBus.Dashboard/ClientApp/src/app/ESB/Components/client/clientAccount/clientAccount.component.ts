import { OnInit, Component, Output } from "@angular/core";
import { ToastrService } from "ngx-toastr";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { ClientManagment } from "../client.management";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { cloneObject, handleException, validateForm, saveState, setState, ipRangeCalculation } from "../../../../shared/common/utility";
import { process, State } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { Subscription } from "rxjs";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ClientAccountModel } from "../../../../shared/models/client/clientAccount.model";

@Component({
    selector: 'app-clientAccount',
    host: { '(window:keydown)': 'hotkeys($event)' },
    templateUrl: './clientAccount.component.html'
})
export class ClientAccountComponent extends BaseComponent implements OnInit {
    public componentName: string = "clientAccounts";
    private userAccessList: UserAccess = new UserAccess();
    public HasCreateAccess = false;
    public HasUpdateAccess = false;
    public HasDeleteAccess = false;
    public displayDeleteConfirmationBox: boolean;
    public routeSubscription: Subscription;
    private clientId: number;
    public clientAccountList: ClientAccountModel[];
    public problemDetailClientAccount: ProblemDetail;
    public problemDetailEditClientAccount: ProblemDetail;
    public kendoConsts: KendoConsts = new KendoConsts();
    public gridData: any[];
    private editedRowIndex: number;
    public formGroup: FormGroup;
    private grid;
    public clientAccountDeleteId: number;
    public clientAccountInsertModel: ClientAccountModel = new ClientAccountModel();
    public clientAccountUpdateModel: ClientAccountModel = new ClientAccountModel();


    public state: State = {
        skip: 0,
        take: this.kendoConsts.defaultTakeCount,
        filter: {
            logic: 'and',
            filters: []
        }
    };

    public getIsComponentDirty(): boolean {
        return false;
    }

    constructor(private clientManager: ClientManagment, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
        private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
        super(toasterPara, languageManagerParameter);
    }

    ngOnInit() {
        this.sharedService.currentUserAccessData.subscribe(data => {
            this.userAccessList = data;
            if (this.userAccessList.isAdmin !== undefined)
                this.CheckAccess();
            else
                this.GetUserAccessList();
        });

        this.clientAccountList = null;
        this.displayDeleteConfirmationBox = false;

        this.routeSubscription = this.route.params
            .subscribe((param: Params) => {
                this.clientId = param['clientId'];

            });

        this.getClientAccountList();
        setState(this);
    }

    CheckAccess() {
        if (!this.userAccessList.isAdmin) {
            if (this.userAccessList.actions.length > 0) {
                this.ManageAccesses();
            }
        } else {
            this.HasCreateAccess = true;
            this.HasUpdateAccess = true;
            this.HasDeleteAccess = true;
        }
    }

    ManageAccesses() {
        var actions = this.userAccessList.actions.map(a => a.id);
        if (actions.indexOf("AddClientAccount") > -1)
            this.HasCreateAccess = true;

        if (actions.indexOf("UpdateClientAccount") > -1)
            this.HasUpdateAccess = true;

        if (actions.indexOf("DeleteClientAccount") > -1)
            this.HasDeleteAccess = true;
    }

    GetUserAccessList() {
        super.setIsLoading(true);
        this.sharedService.getUserAccessList().subscribe(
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

    getClientAccountList() {
        super.setIsLoading(true);
        this.clientManager.getClientAccountList(this.clientId).subscribe(
            (response) => {
                this.clientAccountList = null;
                if (response) {
                    this.clientAccountList = response;
                    this.loadItems();
                }
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }

    private loadItems(): void {
        this.resetProblemDetails();
        this.dataStateChange(this.state);
    }

    resetProblemDetails() {
        this.problemDetailClientAccount = null;
        this.problemDetailEditClientAccount = null;
    }

    public dataStateChange(state): void {
        this.state = state;
        saveState(this);
        this.gridData = process(cloneObject(this.clientAccountList), this.state) as any;
    }

    public pageChange(event: PageChangeEvent): void {
        this.state.skip = event.skip;
        this.loadItems();
    }

    private closeCurrentRow(sender) {
        if (this.editedRowIndex >= 0) {
            sender.closeRow(this.editedRowIndex);
            this.editedRowIndex = undefined;
            this.formGroup = undefined;
            this.loadItems();
        }
    }

    onClientAccountSubmit(form: NgForm) {
        this.resetProblemDetails();
        let isEditMode = super.checkEditMode(this.editedRowIndex);
        if (!isEditMode) {
            this.saveClientAccount(form);
        }
    }

    onNoConfirmClicked() {
        this.clientAccountDeleteId = null;
        this.displayDeleteConfirmationBox = false;
    }

    onYesConfirmClicked() {
        this.deleteClientAccount();
    }

    deleteClientAccount() {
        super.setIsLoading(true);
        this.clientManager.deleteClientAccount(this.clientAccountDeleteId).subscribe(
            (response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.displayDeleteConfirmationBox = false;
                this.clientAccountDeleteId = null;
                this.getClientAccountList();
                super.setIsLoading(false);
            },
            (error: Response) => {
                handleException(error, super.getToastr());
                this.displayDeleteConfirmationBox = false;
                super.setIsLoading(false);
            }
        );
    }

    createFormGroup = dataItem =>
        new FormGroup({
            'rowNumber': new FormControl(dataItem.rowNumber),
            'id': new FormControl(dataItem.id),
            'clientId': new FormControl(dataItem.clientId),
            'accountNo': new FormControl(dataItem.accountNo),
            'isEnabled': new FormControl(dataItem.isEnabled)
        });

    public editHandler({ sender, rowIndex, dataItem }) {
        let isEditMode = super.checkEditMode(this.editedRowIndex);
        if (!isEditMode) {
            this.closeCurrentRow(sender);
            this.formGroup = this.createFormGroup(dataItem);
            this.editedRowIndex = rowIndex;
            sender.editRow(rowIndex, null);
            this.grid = sender;
        }
    }

    public cancelHandler({ sender, rowIndex }) {
        this.closeCurrentRow(sender);
    }

    public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
        this.problemDetailClientAccount = null;
        let isFormValid = (dataItem.accountNo != "") && (dataItem.clientId != 0);
        if (isFormValid) {
            super.setIsLoading(true);
            this.clientManager.UpdateClientAccount(dataItem)
                .subscribe(
                    (response) => {
                        this.getClientAccountList();
                        super.getToastr().success("عملیات ویرایش با موفقیت انجام شد.", "");
                        this.closeCurrentRow(sender);
                        super.setIsLoading(false);
                    },
                    (error) => {
                        this.problemDetailEditClientAccount = handleException(error, super.getToastr());
                        if (this.problemDetailClientAccount == null)
                            this.closeCurrentRow(sender);
                        super.setIsLoading(false);
                    }
                );
        }

    }

    public removeHandler({ dataItem }): void {
        let isEditMode = super.checkEditMode(this.editedRowIndex);
        if (!isEditMode) {

            this.resetProblemDetails();
            this.displayDeleteConfirmationBox = true;
            this.sharedService.putData('آیا از حذف شماره حساب ' + dataItem.accountNo + ' اطمینان دارید؟ ');
            this.clientAccountDeleteId = dataItem.id;
        }
    }

    saveClientAccount(form: NgForm) {

        if (this.clientAccountInsertModel.accountNo == '') {
            super.getToastr().error("لطفا شماره حساب وارد نمایید.", "");
            return;
        }

        super.setIsLoading(true);
        this.clientAccountInsertModel.clientId = this.clientId;
        this.clientManager.addClientAccount(this.clientAccountInsertModel)
            .subscribe(
                (response) => {
                    this.getClientAccountList();
                    form.reset();
                    this.clientAccountInsertModel = new ClientAccountModel();
                    super.getToastr().success("عملیات ثبت با موفقیت انجام شد", "");
                    super.setIsLoading(false);
                },
                (error) => {
                    this.problemDetailClientAccount = handleException(error, super.getToastr());
                    super.setIsLoading(false);
                }
            );
    }



}
import { Component, OnInit } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { Subscription } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { QueueExecutorZoneModel } from "../../../../shared/models/queueExecutorZone/QueueExecutorZone.model";
import { process, State } from "@progress/kendo-data-query";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { cloneObject, handleException, saveState, setState } from "../../../../shared/common/utility";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { CacheToolPatternModel, KeysAndDataResult, KeyWithData } from "../../../../shared/models/cacheTools/cacheTools.model";
import { SelectableSettings } from '@progress/kendo-angular-grid';
import { FileObjectStorageService } from '../fileObjectStorage.service';
import { FileObjectModel } from "../../../../shared/models/fileObject/fileObject.model";
import { saveAs as importedSaveAs } from "file-saver";

@Component({
    selector: 'app-fileObjectListComponent',
    templateUrl: './fileObjectList.component.html',
    styleUrls: ['./modal.component.css'],
    host: { '(window:keydown)': 'hotkeys($event)' }
})
export class FileObjectListComponent extends BaseComponent implements OnInit {
    public componentName: string = "FileObjectList";

    private userAccessList: UserAccess = new UserAccess();
    public HasDeleteAccess = false;
    public displayDeleteConfirmationBox: boolean;
    public routeSubscription: Subscription;
    public fileObjectModelQuery: FileObjectModel = new FileObjectModel();
    public fileObjects: FileObjectModel[] = [];
    public pathOfObjects: string[] = [];
    public versionOfObjects: string[] = [];
    public kendoConsts: KendoConsts = new KendoConsts();
    public gridData: any[];
    private editedRowIndex: number;
    public formGroup: FormGroup;
    private grid;
    public selectedKeys: number[] = [];
    public showDataDialog: boolean = false;
    public deleteItemKeys: number[] = [];

    public state: State = {
        skip: 0,
        take: this.kendoConsts.defaultTakeCount,
        filter: {
            logic: 'and',
            filters: []
        }
    };

    public selectableSettings: SelectableSettings;

    constructor(private fileObjectStorage: FileObjectStorageService, private router: Router, private toasterPara: ToastrService, private route: ActivatedRoute,
        private sharedService: SharedDataService, languageManagerParameter: LanguageManagerService) {
        super(toasterPara, languageManagerParameter);
        this.setSelectableSettings();
    }

    ngOnInit(): void {
        this.sharedService.currentUserAccessData.subscribe(data => {
            this.userAccessList = data;
            if (this.userAccessList.isAdmin !== undefined)
                this.CheckAccess();
            else
                this.GetUserAccessList();
        });

        this.displayDeleteConfirmationBox = false;

        setState(this);

        this.fileObjectStorage.getVersions().subscribe(
            (response) => {
                if (response) {
                    this.versionOfObjects = response;
                }
            },
            (error) => {
                handleException(error, super.getToastr());
            }
        );

        this.fileObjectStorage.getPaths().subscribe(
            (response) => {
                if (response) {
                    this.pathOfObjects = response;
                }
            },
            (error) => {
                handleException(error, super.getToastr());
            }
        );

    }

    public getIsComponentDirty(): boolean {
        return false;
    }

    CheckAccess() {
        if (!this.userAccessList.isAdmin) {
            if (this.userAccessList.actions.length > 0) {
                this.ManageAccesses();
            }
        } else {
            this.HasDeleteAccess = true;
        }
    }
    ManageAccesses() {
        var actions = this.userAccessList.actions.map(a => a.id);
        if (actions.indexOf("DelKeys") > -1)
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

    getFileList() {
        super.setIsLoading(true);
        this.selectedKeys = [];
        this.fileObjectStorage.getFiles(this.fileObjectModelQuery.filename, this.fileObjectModelQuery.path, this.fileObjectModelQuery.versionFile).subscribe(
            (response) => {
                this.fileObjects = [];
                if (response) {
                    this.fileObjects = response;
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
        // this.problemDetailExecutorZone = null;
        // this.problemDetailEditExecutorZone = null;
    }

    public dataStateChange(state): void {
        this.state = state;
        saveState(this);
        // this.cacheKeysResult.keyWithData.forEach(m => {

        // })
        this.gridData = process(cloneObject(this.fileObjects), this.state) as any;
    }

    public pageChange(event: PageChangeEvent): void {
        this.state.skip = event.skip;
        this.loadItems();
    }


    OnGetKeysByPatternList(form: NgForm) {
        this.resetProblemDetails();
        let isEditMode = super.checkEditMode(this.editedRowIndex);
        if (!isEditMode) {
            this.getFileList();
        }
    }

    onNoConfirmClicked() {
        this.selectedKeys = [];
        this.deleteItemKeys = [];
        this.displayDeleteConfirmationBox = false;
    }

    onYesConfirmClicked() {
        super.setIsLoading(true);
        this.fileObjectStorage.removeFiles(this.deleteItemKeys).subscribe(
            (response: Blob) => {
                super.getToastr().success("آیتم(ها) حذف شد", "");
                this.selectedKeys = [];
                this.deleteItemKeys = [];
                this.displayDeleteConfirmationBox = false;
                this.getFileList();
                super.setIsLoading(false);
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }

    public setSelectableSettings(): void {
        this.selectableSettings = {
            checkboxOnly: false,
            mode: 'multiple'
        };
    }

    public onSelectedKeysChange(e) {
        console.table(this.selectedKeys);
    }

    public removeHandler(isAll: boolean): void {
        if (!isAll && this.selectedKeys.length == 0) {
            super.getToastr().warning("حداقل یک سطر باید انتخاب گردد", "");
            return;
        }

        if (isAll) {
            let isEditMode = super.checkEditMode(this.editedRowIndex);
            if (!isEditMode) {
                this.resetProblemDetails();
                this.displayDeleteConfirmationBox = true;
                // if (this.cacheKeysResult && this.cacheKeysResult.keys && this.cacheKeysResult.keys.length > 0)
                //     this.selectedKeys = this.cacheKeysResult.keys;
                this.sharedService.putData('آیا از حذف همه کلید های فیلتر شده اطمینان دارید؟');
            }
        }
        else {
            let isEditMode = super.checkEditMode(this.editedRowIndex);
            if (!isEditMode) {
                this.resetProblemDetails();
                this.displayDeleteConfirmationBox = true;
                this.sharedService.putData('آیا از حذف کلید های انتخابی اطمینان دارید؟');
            }
        }


    }

    openDataViewModal(item: KeyWithData) {
        this.showDataDialog = true;

        if (item.value) {
            let jsonObject = JSON.parse(item.value);
            //this.cacheValueJson = JSON.stringify(jsonObject, null, 2);
        }
        else {
            super.setIsLoading(true);
            let input: CacheToolPatternModel = new CacheToolPatternModel();
            input.isFetchData = true;
            input.pattern = item.key;
            // this.cacheToolsService.getKeysByPattern(input).subscribe(
            //     (response) => {
            //         if (response) {
            //             let dataF: KeysAndDataResult = response;
            //             let jsonObject = JSON.parse(dataF.keyWithData[0].value);
            //             this.cacheValueJson = JSON.stringify(jsonObject, null, 2);
            //         }
            //         super.setIsLoading(false);
            //     },
            //     (error) => {
            //         handleException(error, super.getToastr());
            //         super.setIsLoading(false);
            //     }
            // );
        }
    }

    onCloseDataViewModalClicked() {
        this.showDataDialog = false;
    }

    downloadItems() {
        super.setIsLoading(true);
        this.fileObjectStorage.downloadItems(this.selectedKeys).subscribe(
            (response: Blob) => {
                super.getToastr().success("فایل جهت ایمپورت دانلود شد", "");
                importedSaveAs(response, "mediators.zip");
                super.setIsLoading(false);
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }

    downloadAllItems() {
        super.setIsLoading(true);
        let keys = this.fileObjects.map(m => m.id);
        this.fileObjectStorage.downloadItems(keys).subscribe(
            (response: Blob) => {
                super.getToastr().success("فایل جهت ایمپورت دانلود شد", "");
                importedSaveAs(response, "mediators.zip");
                super.setIsLoading(false);
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }

    downloadItemsToQuery() {
        super.setIsLoading(true);
        this.fileObjectStorage.downloadItemsToQuery(this.selectedKeys).subscribe(
            (response: Blob) => {
                super.getToastr().success("فایل کوئری دانلود شد", "");
                importedSaveAs(response, "mediators.sql");
                super.setIsLoading(false);
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }

    downloadAllItemsToQuery() {
        super.setIsLoading(true);
        let keys = this.fileObjects.map(m => m.id);
        this.fileObjectStorage.downloadItemsToQuery(keys).subscribe(
            (response: Blob) => {
                super.getToastr().success("فایل کوئری دانلود شد", "");
                importedSaveAs(response, "mediators.sql");
                super.setIsLoading(false);
            },
            (error) => {
                super.setIsLoading(false);
                handleException(error, super.getToastr());
            });
    }

    removeItems() {
        if (this.selectedKeys.length == 0) {
            super.getToastr().error("آیتمی انتخاب نشده است", "");
            this.displayDeleteConfirmationBox = false;
        }
        else {
            this.deleteItemKeys = this.selectedKeys;
            this.displayDeleteConfirmationBox = true;
            this.sharedService.putData('آیا از حذف آیتم(های) انتخابی اطمینان دارید؟');
        }
    }

    removeAllItems() {
        if (this.fileObjects.map(m => m.id).length == 0) {
            super.getToastr().error("آیتمی جهت حذف وجود ندارد", "");
            this.displayDeleteConfirmationBox = false;
        }
        else {
            this.deleteItemKeys = this.fileObjects.map(m => m.id);
            this.displayDeleteConfirmationBox = true;
            this.sharedService.putData('آیا از حذف تمام آیتم های گرید اطمینان دارید؟');
        }

    }
}

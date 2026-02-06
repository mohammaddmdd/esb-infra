import { Component, Input, OnInit, OnDestroy } from "@angular/core";
import { FormControl, FormGroup, NgForm } from "@angular/forms";
import { ActivatedRoute, Params, Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { BaseComponent } from "../../../../../shared/base.component";
import { cloneObject, handleException, saveState, setState, validateForm } from "../../../../../shared/common/utility";
import { ModuleApiProp } from "../../../../../shared/models/module/api/ModuleApiProp";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { ApiStepService } from "../apiSteps/apiStep.service";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { Subject, Subscription } from "rxjs";
import 'rxjs/add/operator/filter';

@Component({
    selector: 'esb-module-api-params',
    templateUrl: './moduleApiParams.component.html',
    styleUrls: ['./moduleApiParams.component.css']
})
export class ApiModuleParamsComponent extends BaseComponent implements OnInit, OnDestroy {

  public componentName: string = "ApiModuleParams";

    public ModuleApiPropList: ModuleApiProp[] = [];
    public ModuleApiPropOperation: ModuleApiProp = new ModuleApiProp();
    public isEditModeState: boolean = false;
    public displayDeleteConfirmationBox: boolean = false;
    public deleteItemKey: string;
    public moduleApiId: string;
    public propDataValue: string;
    public deleteWithoutConfirm: boolean = false;

    constructor(
        private toasterPara: ToastrService,
        private translateServiceParameter: LanguageManagerService,
        private route: ActivatedRoute,
        private apiStepService: ApiStepService) {
        super(toasterPara, translateServiceParameter);

    }

    public getIsComponentDirty(): boolean {
        return false;
    }

    ngOnInit(): void {
        this.route.params
            .subscribe((param: Params) => {
                this.moduleApiId = param['apiid'];
                this.fetchData();
            });
    }

    ngOnDestroy(): void {
        // this.subject.complete();
    }

    public fetchData() {
        this.apiStepService.GetModuleApiProps(this.moduleApiId).subscribe(
            (response) => {
                this.ModuleApiPropList = response;
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }

    public onShowItemModuleApiParam(item: ModuleApiProp) {
        //const nitem = item;
        this.ModuleApiPropOperation = new ModuleApiProp(item.id, item.name, item.defaultValue, item.description);
        //this.ModuleApiPropOperation = item;
        this.isEditModeState = true;
    }

    public onSaveModuleApiParam() {
        if (this.isEditModeState) {
            super.setIsLoading(true);
            if (this.ModuleApiPropOperation.temp.length > 0) {
                this.ModuleApiPropOperation.name = this.ModuleApiPropOperation.temp;
            }
            this.apiStepService.updateModuleApiProp(this.moduleApiId, this.ModuleApiPropOperation).subscribe(
                (response) => {
                    super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                    this.ModuleApiPropOperation = new ModuleApiProp();
                    this.isEditModeState = false;
                    super.setIsLoading(false);
                    this.fetchData();
                },
                (error: Response) => {
                    handleException(error, super.getToastr());
                    this.displayDeleteConfirmationBox = false;
                    super.setIsLoading(false);
                }
            );
        }
        else {
            super.setIsLoading(true);
            this.ModuleApiPropOperation.id = null;
            this.apiStepService.addModuleApiProp(this.moduleApiId, this.ModuleApiPropOperation).subscribe(
                (response) => {
                    super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                    this.ModuleApiPropOperation = new ModuleApiProp();
                    this.isEditModeState = false;
                    super.setIsLoading(false);
                    this.fetchData();
                },
                (error: Response) => {
                    handleException(error, super.getToastr());
                    this.displayDeleteConfirmationBox = false;
                    super.setIsLoading(false);
                }
            );
        }
    }

    public onSaveModuleApiParamData() {
        if (this.isEditModeState) {
            super.getToastr().error("در حالت ویرایش امکان ثبت وجود ندارد", "");
        }
        else {
            super.setIsLoading(true);
            this.ModuleApiPropOperation.id = null;
            this.ModuleApiPropOperation.defaultValue = null;
            this.ModuleApiPropOperation.description = null;
            this.ModuleApiPropOperation.name = this.propDataValue;
            this.apiStepService.addModuleApiProp(this.moduleApiId, this.ModuleApiPropOperation).subscribe(
                (response) => {
                    super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                    this.ModuleApiPropOperation = new ModuleApiProp();
                    this.propDataValue = null;
                    this.isEditModeState = false;
                    super.setIsLoading(false);
                    this.fetchData();
                },
                (error: Response) => {
                    handleException(error, super.getToastr());
                    this.displayDeleteConfirmationBox = false;
                    super.setIsLoading(false);
                }
            );
        }
    }

    public onDeleteModuleApiParam(id: string) {
        this.deleteItemKey = id;
        if (this.deleteWithoutConfirm) {
            this.onYesConfirmClicked();
        }
        else {
            this.displayDeleteConfirmationBox = true;
        }
    }

    public onYesConfirmClicked() {
        super.setIsLoading(true);
        this.apiStepService.deleteModuleApiProp(this.moduleApiId, this.deleteItemKey).subscribe(
            (response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.displayDeleteConfirmationBox = false;
                this.deleteItemKey = null;
                super.setIsLoading(false);
                this.fetchData();
            },
            (error: Response) => {
                handleException(error, super.getToastr());
                this.displayDeleteConfirmationBox = false;
                super.setIsLoading(false);
            }
        );
    }

    public onNoConfirmClicked() {
        this.displayDeleteConfirmationBox = false;
        this.deleteItemKey = null;
    }

    public onCancelEditModuleApiParam() {
        this.isEditModeState = false;
        this.ModuleApiPropOperation = new ModuleApiProp();
    }

    selectedFile: any;
    outUpdatePutFileContent(event) {

        //moduleApiProp.name = value;
        this.selectedFile = event.target.files[0];
        const reader = new FileReader();
        reader.onload = (e) => {
            const text = reader.result.toString().trim();
            this.propDataValue = text;
        }
        reader.readAsText(this.selectedFile);
    }


}

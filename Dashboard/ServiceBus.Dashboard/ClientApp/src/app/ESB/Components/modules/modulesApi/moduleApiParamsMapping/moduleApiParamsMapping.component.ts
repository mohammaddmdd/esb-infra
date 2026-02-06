import { Component, Input, OnInit, OnDestroy, OnChanges, SimpleChanges, Output, EventEmitter } from "@angular/core";
import { e } from "@angular/core/src/render3";
import { ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Observable, Subject, Subscription } from "rxjs";
import { BaseComponent } from "../../../../../shared/base.component";
import { handleException } from "../../../../../shared/common/utility";
import { EnumModel } from "../../../../../shared/models/enum.model";
import { MediatorStepEnum } from "../../../../../shared/models/enum/apiStepTypes.enum";
import { ModuleApiBodyContentTypeEnum } from "../../../../../shared/models/enum/moduleApiBodyContentType.enum";
import { ModuleApiParamValuePlaceEnum } from "../../../../../shared/models/enum/moduleApiParamValuePlace.enum";
import { ApiAppSettingViewModel } from "../../../../../shared/models/module/api/apiAppSetting/apiAppSettingView.model";
import { ModuleApiProp } from "../../../../../shared/models/module/api/ModuleApiProp";
import { ModuleApiPropMapping, ModuleApiPropMappingForTest } from "../../../../../shared/models/module/api/ModuleApiPropMapping";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { AppSettingManagment } from "../../../appSettings/appSetting.management";
import { ModuleManagment } from "../../module.management";
import { ApiStepService } from "../apiSteps/apiStep.service";

@Component({
    selector: 'esb-module-api-params-mapping',
    templateUrl: './moduleApiParamsMapping.component.html',
    styleUrls: ['./moduleApiParamsMapping.component.css']
})
export class ModuleApiParamsMappingComponent extends BaseComponent implements OnInit, OnDestroy {
    public componentName: string = "ModuleApiParamsMapping";

    // @Input('selectedStepId') selectedStepId: string[] = [];
    @Input('selectedStepId') selectedStepId: Observable<string>;
    //@Output('apiStepSelectChaner') apiStepSelectChaner: Function()
    @Output('apiStepSelectChanger') apiStepSelectChanger: EventEmitter<any> = new EventEmitter();

    onApiStepSelectChanger(apiStepId): void {
        this.apiStepSelectChanger.emit([apiStepId]);
    }

    private _selectedStepId: string;
    private subs: Subscription[] = [];


    public ModuleApiPropMappingList: ModuleApiPropMapping[] = [];
    public ModuleApiPropMappingOperation: ModuleApiPropMapping = new ModuleApiPropMapping();
    public isEditModeState: boolean = false;
    public displayDeleteConfirmationBox: boolean = false;
    public displayTestPlayConfirmationBox: boolean = false;
    public deleteItemKey: string;
    public selectedForTestItemKey: string;
    public moduleApiId: string;
    public ModuleApiParamList: EnumModel[] = [];
    public ModuleApiParamValuePlaceList: EnumModel[] = [];
    public ModuleApiBodyContentTypeList: EnumModel[] = [];
    public IsInsertStepState: boolean = true;
    public InputDataForTest: string;
    public testDataResult: string = '';
    public apiAppSettingList: ApiAppSettingViewModel[];

    constructor(
        private toasterPara: ToastrService,
        private translateServiceParameter: LanguageManagerService,
        private apiStepService: ApiStepService,
        private moduleManager: ModuleManagment,
        private route: ActivatedRoute) {
        super(toasterPara, translateServiceParameter);
    }

    public getIsComponentDirty(): boolean {
        return false;
    }

    // ngOnChanges(changes: SimpleChanges) {
    //     
    //     console.log(changes['selectedStepId']);
    // }



    ngOnInit(): void {
        this.ModuleApiParamValuePlaceList = ModuleApiParamValuePlaceEnum.getEnumList();
        this.ModuleApiBodyContentTypeList = ModuleApiBodyContentTypeEnum.getEnumList();

        this.route.params.subscribe((param: Params) => {
            this.moduleApiId = param['apiid'];
            this.apiStepService.GetModuleApiProps(this.moduleApiId).subscribe(
                (response) => {
                    var enumlist = null;
                    if (response) {
                        let apiprops: ModuleApiProp[] = response;
                        for (let index = 0; index < apiprops.length; index++) {
                            if (index == 0)
                                enumlist = [new EnumModel(index, apiprops[index].name)];
                            else
                                enumlist.push(new EnumModel(index, apiprops[index].name));
                        }
                        this.ModuleApiParamList = enumlist;
                    }
                },
                (error) => {
                    handleException(error, super.getToastr());
                    super.setIsLoading(false);
                }
            );

            this.getApiAppSettingList(this.moduleApiId);
        });

        let sub = this.selectedStepId.subscribe((data) => {
            console.log('data is');
            console.log(data);
            this.isEditModeState = false;
            this._selectedStepId = data;
            this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
            if (data == undefined || data == null) {
                this.ModuleApiPropMappingList = [];
                this.IsInsertStepState = true;
            }
            else {
                this.IsInsertStepState = false;
                this.fetchData(this.moduleApiId, data);
            }
        });
        this.subs.push(sub);
    }

    ngOnDestroy(): void {
        // this.subject.complete();
        //this.selectedStepId.unsubscribe();
        this.subs.forEach((s) => s.unsubscribe());
    }

    public onShowItemModuleApiParam(item: ModuleApiPropMapping) {
        this.ModuleApiPropMappingOperation = new ModuleApiPropMapping(item.id, item.valuePlace, item.propName, item.propValuePaths, item.contentType, item.moduleApiStepId, item.moduleApiStepName); item;
        this.isEditModeState = true;
    }

    public onSaveModuleApiParam() {
        super.setIsLoading(true);
        this.ModuleApiPropMappingOperation.moduleApiStepId = this._selectedStepId;
        if (this.IsInsertStepState) {
            this.apiStepService.addModuleApiPropMapping(this.moduleApiId, this.ModuleApiPropMappingOperation)
                .subscribe((response) => {
                    super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                    this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
                    this.isEditModeState = false;
                    super.setIsLoading(false);
                    this.fetchData(this.moduleApiId, response.moduleApiStepId);
                    this.onApiStepSelectChanger(response.moduleApiStepId);
                },
                    (error) => {
                        handleException(error, super.getToastr());
                        super.setIsLoading(false);
                    });
        }
        else {
            if (this.isEditModeState) {
                this.apiStepService.updateModuleApiPropMapping(this.moduleApiId, this.ModuleApiPropMappingOperation)
                    .subscribe((response) => {
                        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                        this.isEditModeState = false;
                        super.setIsLoading(false);
                        this.fetchData(this.moduleApiId, this._selectedStepId);
                        this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
                        this.onApiStepSelectChanger(response.moduleApiStepId);
                    }, (error) => {
                        handleException(error, super.getToastr());
                        super.setIsLoading(false);
                    });
            }
            else {
                this.apiStepService.addModuleApiPropMapping(this.moduleApiId, this.ModuleApiPropMappingOperation)
                    .subscribe((response) => {
                        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                        this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
                        this.isEditModeState = false;
                        super.setIsLoading(false);
                        this.fetchData(this.moduleApiId, response.moduleApiStepId);
                        this.onApiStepSelectChanger(response.moduleApiStepId);
                    }, (error) => {
                        handleException(error, super.getToastr());
                        super.setIsLoading(false);
                    });
            }
        }
    }

    public fetchData(moduleApiId, apiStepId) {
        super.setIsLoading(true);
        this.apiStepService.GetModuleApiPropMappings(moduleApiId, apiStepId)
            .subscribe((response) => {
                this.ModuleApiPropMappingList = response;
                super.setIsLoading(false);
            },
                (error) => {
                    handleException(error, super.getToastr());
                    super.setIsLoading(false);
                });
    }

    public onDeleteModuleApiParam(id: string) {
        this.deleteItemKey = id;
        this.displayDeleteConfirmationBox = true;
    }

    public onYesConfirmClicked() {
        super.setIsLoading(true);
        this.apiStepService.deleteModuleApiPropMapping(this.moduleApiId, this.deleteItemKey)
            .subscribe((response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
                this.isEditModeState = false;
                this.displayDeleteConfirmationBox = false;
                this.deleteItemKey = null;
                super.setIsLoading(false);
                this.fetchData(this.moduleApiId, this._selectedStepId);
            },
                (error) => {
                    handleException(error, super.getToastr());
                    super.setIsLoading(false);
                });
    }

    public onNoConfirmClicked() {
        this.displayDeleteConfirmationBox = false;
        this.deleteItemKey = null;
    }

    public onCancelEditModuleApiParam() {
        this.isEditModeState = false;
        this.ModuleApiPropMappingOperation = new ModuleApiPropMapping();
    }

    public onTestPlayModuleApiParam(id: string) {
        this.selectedForTestItemKey = id;
        this.displayTestPlayConfirmationBox = true;
    }

    public onTestClicked() {
        super.setIsLoading(true);
        this.testDataResult = '';
        let _req = new ModuleApiPropMappingForTest();
        _req.moduleApiPropMapping = this.ModuleApiPropMappingList.find(m => m.id == this.selectedForTestItemKey);
        _req.InputData = this.InputDataForTest;
        this.apiStepService.testModuleApiPropMapping(this.moduleApiId, _req)
            .subscribe((response) => {
                this.testDataResult = response;
                super.setIsLoading(false);
            },
                (error) => {
                    handleException(error, super.getToastr());
                    super.setIsLoading(false);
                });
    }

    public onCancelTest() {
        this.selectedForTestItemKey = null;
        this.displayTestPlayConfirmationBox = false;
        this.InputDataForTest = '';
        this.testDataResult = '';
    }

    getApiAppSettingList(apiId: string) {
        super.setIsLoading(true);
        this.moduleManager.getApiAppSettingList(apiId).subscribe(
            (response) => {
                this.apiAppSettingList = null;
                if (response) {
                    this.apiAppSettingList = response;
                }
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }
}

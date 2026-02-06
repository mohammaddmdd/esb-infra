import { Component, Input, OnInit, OnDestroy, OnChanges, SimpleChanges, Output, EventEmitter } from "@angular/core";
import { e } from "@angular/core/src/render3";
import { ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Observable, Subject, Subscription } from "rxjs";
import { BaseComponent } from "../../../../../shared/base.component";
import { handleException } from "../../../../../shared/common/utility";
import { EnumModel } from "../../../../../shared/models/enum.model";
import { AcknowledgementModeEnum } from "../../../../../shared/models/enum/acknowledgementMode.enum";
import { MediatorStepEnum } from "../../../../../shared/models/enum/apiStepTypes.enum";
import { ModuleApiBodyContentTypeEnum } from "../../../../../shared/models/enum/moduleApiBodyContentType.enum";
import { ModuleApiDataDecisionKind } from "../../../../../shared/models/enum/ModuleApiDataDecisionKind.enum";
import { ModuleApiDataMappingAreaEnum } from "../../../../../shared/models/enum/moduleApiDataMappingArea.enum";
import { ModuleApiDecisionConditionType } from "../../../../../shared/models/enum/ModuleApiDecisionConditionType.enum";
import { ModuleApiParamDataType } from "../../../../../shared/models/enum/ModuleApiParamDataType.enum";
import { ModuleApiParamValuePlaceEnum } from "../../../../../shared/models/enum/moduleApiParamValuePlace.enum";
import { ModuleApiDecisionMapping } from "../../../../../shared/models/module/api/ModuleApiDecisionMapping";
import { ModuleApiProp } from "../../../../../shared/models/module/api/ModuleApiProp";
import { ModuleApiPropMapping } from "../../../../../shared/models/module/api/ModuleApiPropMapping";
import { ModuleApiDataMapping, ModuleApiDataMappingHeader } from "../../../../../shared/models/module/api/ModuleApiِDataMapping";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { ApiStepService } from "../apiSteps/apiStep.service";

@Component({
    selector: 'esb-module-api-decision',
    templateUrl: './moduleApiDecision.component.html',
    styleUrls: ['./moduleApiDecision.component.css']
})
export class ModuleApiDecisionComponent extends BaseComponent implements OnInit, OnDestroy {

    public componentName: string = "ModuleApiDecision";

    @Input('selectedStepId') selectedStepId: Observable<string>;
    @Output('apiStepSelectChanger') apiStepSelectChanger: EventEmitter<any> = new EventEmitter();

    onApiStepSelectChanger(apiStepId): void {
        this.apiStepSelectChanger.emit([apiStepId]);
    }

    private _selectedStepId: string;
    private subs: Subscription[] = [];

    public ModuleApiDecisionMappingOperation: ModuleApiDecisionMapping = new ModuleApiDecisionMapping();
    public ModuleApiDecisionMappingList: ModuleApiDecisionMapping[] = [];
    public moduleApiId: string;
    public ModuleApiParamList: EnumModel[] = [];
    public ModuleApiDataDecisionKindList: EnumModel[] = [];
    public ModuleApiBodyContentTypeList: EnumModel[] = [];
    public ModuleApiParamDataTypeList: EnumModel[] = [];
    public ModuleApiDecisionConditionType: EnumModel[] = [];
    public IsInsertStepState: boolean = true;
    public isEditModeState: boolean = false;
    public displayDeleteConfirmationBox: boolean = false;
    public deleteItemKey: string;
    
    constructor(
        private toasterPara: ToastrService,
        private translateServiceParameter: LanguageManagerService,
        private apiStepService: ApiStepService,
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
        this.ModuleApiDataDecisionKindList = ModuleApiDataDecisionKind.getEnumList();
        this.ModuleApiBodyContentTypeList = ModuleApiBodyContentTypeEnum.getEnumList();
        this.ModuleApiParamDataTypeList = ModuleApiParamDataType.getEnumList();
        this.ModuleApiDecisionConditionType = ModuleApiDecisionConditionType.getEnumList();
        

        // this.ModuleApiDecisionMappingList.push(new ModuleApiDecisionMapping('1',1,'ip','String','Equal','192.168.1.1',5,'Goto','','',null,'',0));
        // this.ModuleApiDecisionMappingList.push(new ModuleApiDecisionMapping('5',2,'ip','String','Equal','192.168.1.1',null,'Return','{id:4}','application/json',500,'',0));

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

        });

        let sub = this.selectedStepId.subscribe((data) => {
            console.log('data is');
            console.log(data);

            this.isEditModeState = false;
            this._selectedStepId = data;
            this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
            if (data == undefined || data == null) {
                this.ModuleApiDecisionMappingList = [];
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
        this.subs.forEach((s) => s.unsubscribe());
    }

    public onSaveModuleApiDecisionMapping() {
        super.setIsLoading(true);
        this.ModuleApiDecisionMappingOperation.moduleApiStepId = this._selectedStepId;
        if (this.IsInsertStepState) {
            this.apiStepService.addModuleApiDecisionMapping(this.moduleApiId, this.ModuleApiDecisionMappingOperation)
                .subscribe((response) => {
                    super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                    this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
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
                this.apiStepService.updateModuleApiDecisionMapping(this.moduleApiId, this.ModuleApiDecisionMappingOperation)
                    .subscribe((response) => {
                        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                        this.isEditModeState = false;
                        super.setIsLoading(false);
                        this.fetchData(this.moduleApiId, this._selectedStepId);
                        this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
                        this.onApiStepSelectChanger(response.moduleApiStepId);
                    }, (error) => {
                        handleException(error, super.getToastr());
                        super.setIsLoading(false);
                    });
            }
            else {
                this.apiStepService.addModuleApiDecisionMapping(this.moduleApiId, this.ModuleApiDecisionMappingOperation)
                    .subscribe((response) => {
                        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                        this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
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

    public addSelectedParamToInput() {
        if (this.ModuleApiDecisionMappingOperation.tempParam)
            this.ModuleApiDecisionMappingOperation.value += this.ModuleApiDecisionMappingOperation.tempParam;
    }

    public fetchData(moduleApiId, apiStepId) {
        super.setIsLoading(true);
        this.apiStepService.getModuleApiDecisionMappings(moduleApiId, apiStepId)
            .subscribe((response) => {
                this.ModuleApiDecisionMappingList = response;
                super.setIsLoading(false);
            }, (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            });
    }

    public onShowItemModuleApiDecisionMappings(item: ModuleApiDecisionMapping) {
        this.ModuleApiDecisionMappingOperation = item;
        this.isEditModeState = true;
    }

    public onDeleteModuleApiDecisionMappings(id: string) {
        this.deleteItemKey = id;
        this.displayDeleteConfirmationBox = true;
    }

    public onYesConfirmClicked() {
        super.setIsLoading(true);
        this.apiStepService.deleteModuleApiDecisionMapping(this.moduleApiId, this.deleteItemKey)
            .subscribe((response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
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

    public onCancelEditModuleApiDecisionMappings() {
        this.isEditModeState = false;
        this.ModuleApiDecisionMappingOperation = new ModuleApiDecisionMapping();
    }

}

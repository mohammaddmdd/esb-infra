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
import { ModuleApiDataMappingAreaEnum } from "../../../../../shared/models/enum/moduleApiDataMappingArea.enum";
import { ModuleApiParamValuePlaceEnum } from "../../../../../shared/models/enum/moduleApiParamValuePlace.enum";
import { ModuleApiProp } from "../../../../../shared/models/module/api/ModuleApiProp";
import { ModuleApiPropMapping } from "../../../../../shared/models/module/api/ModuleApiPropMapping";
import { ModuleApiDataMapping, ModuleApiDataMappingHeader } from "../../../../../shared/models/module/api/ModuleApiِDataMapping";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { ApiStepService } from "../apiSteps/apiStep.service";

declare function insertAtCursorById(elementId: string, elementIdOfValu: string);

@Component({
    selector: 'esb-module-api-data-mapping',
    templateUrl: './moduleApiDataMapping.component.html',
    styleUrls: ['./moduleApiDataMapping.component.css'],
})
export class ModuleApiDataMappingComponent extends BaseComponent implements OnInit, OnDestroy {

    public componentName: string = "ModuleApiDataMapping";

    @Input('selectedStepId') selectedStepId: Observable<string>;
    @Output('apiStepSelectChanger') apiStepSelectChanger: EventEmitter<any> = new EventEmitter();

    onApiStepSelectChanger(apiStepId): void {
        this.apiStepSelectChanger.emit([apiStepId]);
    }

    private _selectedStepId: string;
    private subs: Subscription[] = [];

    public ModuleApiDataMappingOperation: ModuleApiDataMapping = new ModuleApiDataMapping();
    public moduleApiId: string;
    public ModuleApiParamList: EnumModel[] = [];
    public ModuleApiDataMappingAreaList: EnumModel[] = [];
    public ModuleApiBodyContentTypeList: EnumModel[] = [];
    //public ModuleApiDataMappingHeaders: ModuleApiDataMappingHeader[] = [];
    public ModuleApiDataMappingHeader: ModuleApiDataMappingHeader = new ModuleApiDataMappingHeader();
    public ModuleApiDataMappingEncodeParam: ModuleApiDataMappingHeader = new ModuleApiDataMappingHeader();
    public dbRequestMapping = {};
    public queueRequestMapping = {};
    public acknowledgementModeList: EnumModel[];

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
        this.ModuleApiDataMappingAreaList = ModuleApiDataMappingAreaEnum.getEnumList();
        this.ModuleApiBodyContentTypeList = ModuleApiBodyContentTypeEnum.getEnumList();
        this.acknowledgementModeList = AcknowledgementModeEnum.getAcknowledgementModeList();

        this.route.params.subscribe((param: Params) => {
            this.moduleApiId = param['apiid'];
            this.apiStepService.GetModuleApiProps(this.moduleApiId).subscribe(
                (response) => {
                    var enumlist = null;
                    if (response) {
                        let apiprops: ModuleApiProp[] = response;
                        for (let index = 0; index < apiprops.length; index++) {
                            if (index == 0)
                                enumlist = [new EnumModel(index, '@(' + apiprops[index].name + ')')];
                            else
                                enumlist.push(new EnumModel(index, '@(' + apiprops[index].name + ')'));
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
            this._selectedStepId = data;
            this.ModuleApiDataMappingOperation = new ModuleApiDataMapping();
            if (data) {
                this.fetchData(this.moduleApiId, data);
            }
        });
        this.subs.push(sub);
    }

    ngOnDestroy(): void {
        this.subs.forEach((s) => s.unsubscribe());
    }

    public onSaveModuleApiDataMapping() {
        super.setIsLoading(true); 
        this.ModuleApiDataMappingOperation.moduleApiStepId = this._selectedStepId;

        if (this.ModuleApiDataMappingOperation.mappingArea == 'DbRequest')
            this.ModuleApiDataMappingOperation.content = JSON.stringify(this.dbRequestMapping);
        if (this.ModuleApiDataMappingOperation.mappingArea == 'QueueRequest')
            this.ModuleApiDataMappingOperation.content = JSON.stringify(this.queueRequestMapping);

        this.apiStepService.saveModuleApiDataMapping(this.moduleApiId, this.ModuleApiDataMappingOperation)
            .subscribe((response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.ModuleApiDataMappingOperation = response;

                if (this.ModuleApiDataMappingOperation.mappingArea == 'DbRequest')
                    this.dbRequestMapping = JSON.parse(this.ModuleApiDataMappingOperation.content);
                if (this.ModuleApiDataMappingOperation.mappingArea == 'QueueRequest')
                    this.queueRequestMapping = JSON.parse(this.ModuleApiDataMappingOperation.content);

                super.setIsLoading(false);

                this.onApiStepSelectChanger(response.moduleApiStepId);
            }, (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            });
    }

    public addSelectedParamToInput() {
        var newContent = insertAtCursorById('txt_content_api_step', 'prop_value_api_step');
        this.ModuleApiDataMappingOperation.content = newContent;
        //this.ModuleApiDataMappingOperation.content += this.ModuleApiDataMappingOperation.tempParam;
    }

    public fetchData(moduleApiId, apiStepId) {
        super.setIsLoading(true);
        this.apiStepService.getModuleApiDataMapping(moduleApiId, apiStepId)
            .subscribe((response) => {
                this.ModuleApiDataMappingOperation = response; 
                if (this.ModuleApiDataMappingOperation.mappingArea == 'DbRequest')
                    this.dbRequestMapping = JSON.parse(this.ModuleApiDataMappingOperation.content);
                if (this.ModuleApiDataMappingOperation.mappingArea == 'QueueRequest')
                    this.queueRequestMapping = JSON.parse(this.ModuleApiDataMappingOperation.content);
                super.setIsLoading(false);
            }, (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            });
    }

    public onAddHeader() {

        if (!this.ModuleApiDataMappingOperation.headers)
            this.ModuleApiDataMappingOperation.headers = [];

        if(this.ModuleApiDataMappingHeader && this.ModuleApiDataMappingHeader.key)
            this.ModuleApiDataMappingOperation.headers.push(this.ModuleApiDataMappingHeader);
        else
            super.getToastr().warning("کلید اجباری است", "");

        this.ModuleApiDataMappingHeader = new ModuleApiDataMappingHeader();
    }

    public onDelHeader(item: ModuleApiDataMappingHeader) {
        let index = this.ModuleApiDataMappingOperation.headers.indexOf(item);
        if (index >= 0)
            this.ModuleApiDataMappingOperation.headers.splice(index, 1);
    }

    public onAddEncodeParam() {
        if (!this.ModuleApiDataMappingOperation.encodeParams)
            this.ModuleApiDataMappingOperation.encodeParams = [];
        
        if(this.ModuleApiDataMappingEncodeParam && this.ModuleApiDataMappingEncodeParam.key)
            this.ModuleApiDataMappingOperation.encodeParams.push(this.ModuleApiDataMappingEncodeParam);
        else
            super.getToastr().warning("کلید اجباری است", "");

        this.ModuleApiDataMappingEncodeParam = new ModuleApiDataMappingHeader();
    }

    public onDelEncodeParam(item: ModuleApiDataMappingHeader) {
        let index = this.ModuleApiDataMappingOperation.encodeParams.indexOf(item);
        if (index >= 0)
            this.ModuleApiDataMappingOperation.encodeParams.splice(index, 1);
    }

}

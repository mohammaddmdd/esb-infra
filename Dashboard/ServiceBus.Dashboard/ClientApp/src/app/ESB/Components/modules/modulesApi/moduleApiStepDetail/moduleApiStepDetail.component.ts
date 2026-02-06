import { Component, Input, OnInit, OnDestroy, OnChanges, SimpleChanges, Output, EventEmitter } from "@angular/core";
import { ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { Observable, Subject, Subscription } from "rxjs";
import { BaseComponent } from "../../../../../shared/base.component";
import { handleException } from "../../../../../shared/common/utility";
import { EndpointViewModel } from "../../../../../shared/models/endpoint/endpointView.model";
import { EnumModel } from "../../../../../shared/models/enum.model";
import { MediatorStepEnum, StepRunningEnum } from "../../../../../shared/models/enum/apiStepTypes.enum";
import { CryptographyAlgorithmEnum } from "../../../../../shared/models/enum/cryptographyAlgorithm.enum";
import { SendAckBeforeProcessEnum } from "../../../../../shared/models/enum/sendAckBeforeProcess.enum";
import { ZoneTypeEnum } from "../../../../../shared/models/enum/zoneType.enum";
import { ApiStepModel } from "../../../../../shared/models/module/api/apiStep/apiStepModel";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { EndpointManagment } from "../../../endpoints/endpoint.management";
import { ApiStepService } from "../apiSteps/apiStep.service";


@Component({
    selector: 'esb-module-api-step-detail',
    templateUrl: './moduleApiStepDetail.component.html',
    styleUrls: ['./moduleApiStepDetail.component.css']
})
export class ModuleApiStepDetailComponent extends BaseComponent implements OnInit, OnDestroy {
    public componentName: string = "ModuleApiStepDetail";

    @Input('selectedStepId') selectedStepId: Observable<string>;
    @Output('apiStepSelectChanger') apiStepSelectChanger: EventEmitter<any> = new EventEmitter();

    onApiStepSelectChanger(apiStepId): void {
        this.apiStepSelectChanger.emit([apiStepId]);
    }

    private _selectedStepId: string;
    private subs: Subscription[] = [];

    public ModuleApiStepItem: ApiStepModel = new ApiStepModel();
    public moduleApiId: string;

    public cryptographyAlgorithmList: EnumModel[] = [];
    public zoneTypeList: string[];
    public MediatorStepEnum: MediatorStepEnum[];
    public StepRunningEnum: StepRunningEnum[];
    public endpointList: EndpointViewModel[];
    public sendAckBeforeProcessUIList: EnumModel[];
 
    constructor(
        private toasterPara: ToastrService,
        private translateServiceParameter: LanguageManagerService,
        private apiStepService: ApiStepService,
        private zoneTypeEnum: ZoneTypeEnum,
        private endpointManagment: EndpointManagment,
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
      this.cryptographyAlgorithmList = CryptographyAlgorithmEnum.getCryptographyAlgorithmList();
      this.sendAckBeforeProcessUIList = SendAckBeforeProcessEnum.getSendAckBeforeProcessList();
        this.zoneTypeList = this.zoneTypeEnum.getZoneTypeList();
        this.MediatorStepEnum = MediatorStepEnum.getMethodTypeList();
        this.StepRunningEnum = StepRunningEnum.getMethodTypeList();

        this.getEndpointList();

        this.route.params.subscribe((param: Params) => {
            this.moduleApiId = param['apiid'];
        });

        let sub = this.selectedStepId.subscribe((data) => {
            console.log('data is');
            console.log(data);
            this._selectedStepId = data;
            //this.ModuleApiDataMappingOperation = new ModuleApiDataMapping();
            if (data) {
                this.fetchData(this.moduleApiId, data);
            }
            else {
                this.ModuleApiStepItem = new ApiStepModel();
            }

        });
        this.subs.push(sub);
    }

    ngOnDestroy(): void {
        this.subs.forEach((s) => s.unsubscribe());
    }

    getEndpointList() {
        super.setIsLoading(true);
        this.endpointManagment.getEndpointList().subscribe(
            (response) => {
                this.endpointList = null;
                if (response) {
                    this.endpointList = response;
                    //this.endpointListFiltered = this.endpointList;
                }
                super.setIsLoading(false);
            },
            (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            }
        );
    }

    public onSaveModuleApiDataMapping() {
        super.setIsLoading(true);
        this.apiStepService.updateApiStep(this.moduleApiId, this.ModuleApiStepItem)
            .subscribe((response) => {
                super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
                this.ModuleApiStepItem = response;
                super.setIsLoading(false);

                this.onApiStepSelectChanger(response.guid);
            }, (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            });
    }

    public fetchData(moduleApiId, apiStepId) {
        super.setIsLoading(true);
        this.apiStepService.getApiStepList(moduleApiId)
            .subscribe((response) => {
                let item = response.find(m => m.guid == apiStepId);
                this.ModuleApiStepItem = item;
                super.setIsLoading(false);
            }, (error) => {
                handleException(error, super.getToastr());
                super.setIsLoading(false);
            });
    }

}

import { OnInit, Component } from "@angular/core";
import { Router } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { EnumValues } from "enum-values";
import { BaseComponent } from "../../../shared/base.component";
import { handleException, generateRowNumber, setState, saveState } from "../../../shared/common/utility";
import { MethodTypeEnum } from "../../../shared/models/enum/httpmethodtype.enum";
import { LanguageManagerService } from "../../../shared/services/languageManager.service";
import { esbStatusModel, esbStatusItem } from "../../../shared/models/esbStatus/esbStatus.model";
import { EsbStatusService } from "./esbStatus.service";
import { JalaliPipe } from "../../../shared/pipes/jalaliDate.pipe";
import { FormGroup, FormControl, Validators } from "@angular/forms";
import { State, process } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../shared/common/kendoConsts";

@Component({
  selector: 'esbStatus',
  templateUrl: './esbStatus.component.html'
})
export class EsbStatusComponent extends BaseComponent implements OnInit {
  public componentName: string = "EsbStatus"; 
  public kendoConsts: KendoConsts = new KendoConsts();
  esbStatusModel: esbStatusModel;
  esbStatusItems: esbStatusItem[];
  lastTimeUpdate: string = "";

  constructor(
    private esbStatusService: EsbStatusService,
    private _router: Router,
    private toasterPara: ToastrService,
    private jalaliPipe: JalaliPipe,
    translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }



  ngOnInit(): void {
    setState(this);

  }



  //////////////////////////////////////


  public gridData: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.dataStateChange(this.state);
  }



  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    this.gridData = process(this.esbStatusItems, this.state) as any;
  }
  //////////////////////////////////////

  getEsbStatuses(): void {
    this.lastTimeUpdate = "";
    super.setIsLoading(true);
    this.esbStatusService.getEsbStatus().subscribe(
      (response) => {
        if (response) {
          this.esbStatusModel = response;
          this.esbStatusItems = this.esbStatusModel.esbStatusItems;
          this.esbStatusItems.forEach(item => {
            if (item.data) {
              item.dataString = JSON.stringify(item.data)
            }
          });
          generateRowNumber(this.esbStatusItems);
          this.loadItems();
          this.lastTimeUpdate = this.jalaliPipe.transform(new Date().toLocaleString(), 'تاریخ YYYY/MM/DD ، ساعت HH:mm');

        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }


  public getIsComponentDirty(): boolean {
    return false;
  }

}



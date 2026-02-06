import { OnInit, Component } from "@angular/core";
import { Router, ActivatedRoute } from "@angular/router";
import { BaseComponent } from "../../../../shared/base.component";
import { handleException, validateForm, datePickerConfig, generateRowNumberAny} from "../../../../shared/common/utility";
import { ToastrService } from "ngx-toastr";
import * as moment from 'jalali-moment';
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { NgForm } from "@angular/forms";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { State, process } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SubscriptionApiPriceViewModel } from "../../../../shared/models/invoice/subscriptionApiPriceView.model";
import { CreateSubscriptionApiPriceModel } from "../../../../shared/models/invoice/createSubscriptionApiPrice.model";
import { SubscriptionService } from "../../subscription/subscription.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'pricecreate',
  templateUrl: './priceCreate.component.html'
})
export class PriceCreateComponent extends BaseComponent implements OnInit {
  public componentName: string = "PriceCreate";
  public kendoConsts: KendoConsts = new KendoConsts();
  prices: SubscriptionApiPriceViewModel[];

  displayDeleteConfirmationBox: boolean = false;
  subscriptionApiId: number;
  fromDate: string;
  priceViewMode: PriceViewModel = new PriceViewModel();
  priceIdForDelete: number;
  createModel: CreateSubscriptionApiPriceModel;
  datePickerConfig: any;
  public HasDeleteAccess = false;
  public userAccessList: UserAccess = new UserAccess();


  constructor(
    private _subscriptionService: SubscriptionService,
    private _router: Router,
    private _route: ActivatedRoute,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    translateServiceParameter: LanguageManagerService,
    private jalaliPipe: JalaliPipe) {
    super(toasterPara, translateServiceParameter);
    this.subscriptionApiId = +this._route.snapshot.paramMap.get('id');
  }


  ////////////////////////////////////////////////////////////////////////////////

  GetUserAccessList() {
    super.setIsLoading(true);
    this.sharedDataService.getUserAccessList().subscribe(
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
  if (actions.indexOf("DeleteSubscriptionApiPrice") > -1)
    this.HasDeleteAccess = true;
}
  ngOnInit(): void {

    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });

    this.displayDeleteConfirmationBox = false;
    super.setIsLoading(true);
    this._subscriptionService.getSubscriptionApiPrices(this.subscriptionApiId).subscribe(
      (response) => {
        if (response) {
          this.prices = <SubscriptionApiPriceViewModel[]>response;
          this.prices.forEach(item => {
            item.fromDateText = this.jalaliPipe.transform(item.fromDate);
          }); 
          this.loadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );


    super.setIsLoading(true);
    this._subscriptionService.getSubscriptionApiMasterInfo(this.subscriptionApiId).subscribe(
      (response) => {
        if (response) {
          this.priceViewMode.customerName = response.customerName;
          this.priceViewMode.clientName = response.clientName;
          this.priceViewMode.moduleName = response.moduleName;
          this.priceViewMode.serviceName = response.moduleApiName;
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );


    this.createModel = {
      subscriptionApiId : this.subscriptionApiId,
      fromDate : new Date(),
      price : 0
    }
    this.datePickerConfig = datePickerConfig;

  }


  //////////////////////////////////////

  public gridData: any[];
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

  public removeHandler({ dataItem }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.displayDeleteConfirmationBox = true;
      let fromDateString = this.jalaliPipe.transform(dataItem.fromDate, 'YYYY/MM/DD');
      let message = "آیا از حذف قیمت از تاریخ  " + " <p class='direction'> " + fromDateString + " </p> " + " اطمینان دارید؟ ";
      this.sharedDataService.putData(message);
      this.priceIdForDelete = dataItem.id;
    }

  }

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    generateRowNumberAny(this.prices);
    this.gridData = process(this.prices, this.state) as any;
  }
  //////////////////////////////////////


  createPrice(form: NgForm): void {
    let isFormValid: boolean = validateForm(form);

    //This essential because DateTimePicker not work properly for 1399-06-31
    if (!this.createModel.price || !this.fromDate) {
      super.getToastr().error(" اطلاعت پر نشده است.", "");
      return;
    }

    if (!moment.utc(this.fromDate, 'jYYYY-jMM-jDD').isValid()) {
      super.getToastr().error("فرمت تاریخ نامعتبر است.", "");
      return;
    }
    isFormValid = true;
    //

    if (isFormValid) {
      this.createModel.fromDate = new Date(moment.utc(this.fromDate, 'jYYYY-jMM-jDD').toISOString());
      super.setIsLoading(true);
      this._subscriptionService.createSubscriptionApiPrice(this.createModel).subscribe(
        (response) => {
          if (response) {
            super.getToastr().success("عملیات ثبت قیمت با موفقیت انجام شد.", "");
          }
          this.ngOnInit();
          form.reset();
          super.setIsLoading(false);
        },
        (error) => {
          handleException(error, super.getToastr());
          super.setIsLoading(false);
        }
      );
    }
  }

  //onDeletePrice(price: SubscriptionApiPriceDTO): void {
  //  this.displayDeleteConfirmationBox = true;
  //  let fromDateString = this.jalaliPipe.transform(price.fromDate, 'YYYY/MM/DD');
  //  let message = "آیا از حذف قیمت از تاریخ  " + " <p class='direction'> " + fromDateString + " </p> " + " اطمینان دارید؟ ";
  //  this.sharedDataService.putData(message);
  //  this.priceIdForDelete = price.id;
  //}

  deletePrice(priceId: number): void {

    super.setIsLoading(true);
    this._subscriptionService.deleteSubscriptionApiPrice(priceId).subscribe(
      (response) => {
        super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
        this.displayDeleteConfirmationBox = false;
        this.ngOnInit();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        this.displayDeleteConfirmationBox = false;
        super.setIsLoading(false);
      }
    );
  }


  onNoConfirmClicked() {
    this.priceIdForDelete = 0;
    this.displayDeleteConfirmationBox = false;
  }

  onYesConfirmClicked() {
    this.deletePrice(this.priceIdForDelete);
  }


  public getIsComponentDirty(): boolean {
    return false;
  }
}

export class PriceViewModel {
  customerName: string;
  clientName: string;
  moduleName: string;
  serviceName: string;
}

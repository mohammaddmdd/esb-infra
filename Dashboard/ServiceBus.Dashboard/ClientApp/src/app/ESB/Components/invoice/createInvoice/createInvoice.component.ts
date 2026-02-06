import { Component, OnInit } from "@angular/core";
import { Router, ActivatedRoute } from "@angular/router";
import { FormsModule, NgForm, FormGroup, FormControl } from '@angular/forms';
import { ToastrService } from "ngx-toastr";
import { ECalendarValue } from "ng2-jalali-date-picker";
import * as moment from 'jalali-moment';
import { forEach } from "@angular/router/src/utils/collection";
import { Subject } from "rxjs";
import { BaseComponent } from "../../../../shared/base.component";
import { EnumModel } from "../../../../shared/models/enum.model";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { handleException, validateForm, datePickerConfig, generateRowNumberAny, saveState, setState, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { InvoiceStatePipe } from "../../../../shared/pipes/invoiceState.pipe";
import { State, process } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { InvoiceItemWithPrice } from "../invoiceItemWithPrice";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { ClientModel } from "../../../../shared/models/client/client.model";
import { CustomerModel } from "../../../../shared/models/customer/customer.model";
import { InvoiceModel } from "../../../../shared/models/invoice/invoice.model";
import { InvoiceItemModel } from "../../../../shared/models/invoice/invoiceItem.model";
import { CustomerService } from "../../customer/customer.service";
import { InvoiceService } from "../Invoice.service";
import { InvoiceStateEnum } from "../../../../shared/models/enum/invoiceStatus.enum";
import { CreateInvoiceModel } from "../../../../shared/models/invoice/createInvoice.model";
import { ClientManagment } from "../../client/client.management";
import { SetInvoiceStateModel } from "../../../../shared/models/invoice/setInvoiceState.model";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";



@Component({
  selector: 'create-invoice',
  templateUrl: './createInvoice.component.html'
})
export class CreateInvoiceComponent extends BaseComponent implements OnInit {

  public componentName: string = "CreateInvoice";
  public kendoConsts: KendoConsts = new KendoConsts();
  invoicePreviewViewModel: InvoicePreviewViewModel = new InvoicePreviewViewModel();
  invoice: InvoiceModel;
  invoiceItems: InvoiceItemModel[] = null;
  customers: CustomerModel[];
  public customerListFiltered: CustomerModel[];
  public selectedCustomer: CustomerModel = new CustomerModel();
  clients: ClientModel[];
  public clientListFiltered: ClientModel[];
  public selectedClient: ClientModel = new ClientModel();
  invoiceStates: EnumModel[];
  customersUpdated = new Subject<any>();
  clientsUpdated = new Subject<any>();
  public HasShowPreviewAccess = false;
  public HasGetInvoiceAccess = false;
  public HasSetStateAccess = false;
  private userAccessList: UserAccess = new UserAccess();
  public globalValue: string;
  myIntervalId: any;

  
  calculatedPrice: number;
  totalPrice: number;
  _discountPercent: number;
  agreedPrice: number;
  datePickerConfig: any


  get discountPercent(): number {
    return this._discountPercent;
  }

  set discountPercent(value: number) {
    this._discountPercent = value;
    this.calculateInvoicePrice();
  }


  constructor(private _invoiceService: InvoiceService,
    private _customerService: CustomerService,
    private _clientManagment: ClientManagment,
    private _router: Router,
    private toasterPara: ToastrService,
    private sharedDataService: SharedDataService,
    private translateServiceParameter: LanguageManagerService,
    private _route: ActivatedRoute,
    private jalaliPipe: JalaliPipe) {
    super(toasterPara, translateServiceParameter);

  }

  ngOnInit(): void {
    this.sharedDataService.currentUserAccessData.subscribe(data => {
      this.userAccessList = data;
      if (this.userAccessList.isAdmin !== undefined)
        this.CheckAccess();
      else
        this.GetUserAccessList();
    });
    this.invoicePreviewViewModel.invoiceId = +this._route.snapshot.paramMap.get('id');
    this.initInvoice();
    setState(this);
    this.handleClientFilter("");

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
      this.HasShowPreviewAccess = true;
      this.HasGetInvoiceAccess = true;
      this.HasSetStateAccess = true;
    }
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("GetInvoice") > -1)
      this.HasGetInvoiceAccess = true;

    if (actions.indexOf("ShowPreview") > -1)
      this.HasShowPreviewAccess = true;
    if (actions.indexOf("SetInvoiceState") > -1)
      this.HasSetStateAccess = true;
  }

  initInvoice(): void {
    this.invoicePreviewViewModel.isEdit = this.invoicePreviewViewModel.invoiceId > 0;
    this.invoicePreviewViewModel.canSave = true;
    if (this.invoicePreviewViewModel.isEdit) {
      this.getInvoice(this.invoicePreviewViewModel.invoiceId);
    }
    else {
      this.getCustomers();
      this.customersUpdated.subscribe((id: number) => {
        this.getClients(id);
      });
    }

    this.invoiceStates = this.getinvoiceStates();
    this.datePickerConfig = datePickerConfig;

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
    let invoiceItemWithPrice = InvoiceItemWithPrice.fillInvoiceItemWithPrice(this.invoiceItems, this.jalaliPipe);
    generateRowNumberAny(invoiceItemWithPrice);
    this.gridData = process(invoiceItemWithPrice, this.state) as any;
  }
  //////////////////////////////////////



  getinvoiceStates() {
    let list: EnumModel[] = [];
    let invoiceStatePipe = new InvoiceStatePipe();
    list.push(new EnumModel(InvoiceStateEnum.WaitingForPayment, invoiceStatePipe.transform(InvoiceStateEnum.WaitingForPayment)));
    list.push(new EnumModel(InvoiceStateEnum.Cancel, invoiceStatePipe.transform(InvoiceStateEnum.Cancel)));
    return list;
  }


  getCustomers() {
    super.setIsLoading(true);
    this._customerService.getCustomers().subscribe(
      (response) => {
        this.customers = null;
        if (response) {
          this.customers = response;
          if (this.customers.length > 0 && this.invoicePreviewViewModel.isEdit) {
            this.invoicePreviewViewModel.customerId = this.customers[0].id;
            this.customersUpdated.next(this.customers[0].id);
          }
        }
        this.customerListFiltered = this.customers;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  getInvoice(invoiceId: number) {
    super.setIsLoading(true);

    this._invoiceService.getInvoice(invoiceId).subscribe(
      (response) => {
        this.invoiceItems = null;
        if (response) {
          this.invoice = response;
          if (this.invoice != null) {
            this.invoiceChange();
          }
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

  changeCustomer(customerId: number): void {
    //this.getClients(customerId);
    this.clients = null;
    this.clientListFiltered = null;
    this.selectedClient = null
    if (this.selectedCustomer != undefined)
      //this.getClients(this.selectedCustomer.id);
      this.getPagedClientList("");
  }

  getClients(customerId: number) {
    super.setIsLoading(true);
    this._clientManagment.getClientListByCustomerId(customerId).subscribe(
      (response) => {
        if (response) {
          this.clients = response;

          if (response.length > 0) {
            this.invoicePreviewViewModel.clientId = this.clients[0].id;
            this.selectedClient = this.clients[0]; 
          }
          this.clientsUpdated.next();
        }
        this.clientListFiltered = this.clients;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }



  invoiceChange(): void {
    this.invoicePreviewViewModel.fromDate = new Date(this.invoice.fromDate).toISOString().slice(0, 10);
    this.invoicePreviewViewModel.toDate = new Date(this.invoice.toDate).toISOString().slice(0, 10);
    this.invoicePreviewViewModel.invoiceState = this.invoice.invoiceState as number;
    this.invoicePreviewViewModel.canSave = this.invoice.invoiceState == InvoiceStateEnum.WaitingForPayment;
    this.invoiceItems = this.invoice.items
    this.loadItems();
    this.discountPercent = this.invoice.discount;
    this.calculateTotalPrice(this.invoiceItems);
    this.agreedPrice = this.invoice.agreedCost;
    this.getCustomers();
    super.setIsLoading(true);
    this.customersUpdated.subscribe(
      () => {
        this.invoicePreviewViewModel.customerId = this.invoice.customerId;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );



    this.getClients(this.invoice.customerId);
    super.setIsLoading(true);
    this.clientsUpdated.subscribe(
      () => {
        this.invoicePreviewViewModel.clientId = this.invoice.clientId;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );


  }

  invoicePreview(): void {
    //This essential because DateTimePicker not work properly for 1399-06-31

    this.invoicePreviewViewModel.customerId = null;
    if (this.selectedCustomer != undefined && this.selectedCustomer.id != undefined)
      this.invoicePreviewViewModel.customerId = this.selectedCustomer.id;

    this.invoicePreviewViewModel.clientId = null;
    if (this.selectedClient != null &&  this.selectedClient != undefined && this.selectedClient.id != undefined)
      this.invoicePreviewViewModel.clientId = this.selectedClient.id;

    if (!this.invoicePreviewViewModel.toDate || !this.invoicePreviewViewModel.fromDate ||
      !this.invoicePreviewViewModel.clientId || !this.invoicePreviewViewModel.customerId) {
      super.getToastr().error(" اطلاعت پر نشده است.", "");
      return;
    }

    if (!moment.utc(this.invoicePreviewViewModel.toDate, 'jYYYY-jMM-jDD').isValid() ||
      !moment.utc(this.invoicePreviewViewModel.fromDate, 'jYYYY-jMM-jDD').isValid()) {
      super.getToastr().error("فرمت تاریخ نامعتبر است.", "");
      return;
    }
    //

    let fromDate: Date = new Date(moment.utc(this.invoicePreviewViewModel.fromDate, 'jYYYY-jMM-jDD').toISOString());
    let toDate: Date = new Date(moment.utc(this.invoicePreviewViewModel.toDate, 'jYYYY-jMM-jDD').toISOString());
    if (fromDate > toDate) {
      super.getToastr().error("تاریخ شروع بزرگتر از تاریخ خاتمه است.", "");
      return;
    }

    super.setIsLoading(true);
    this._invoiceService.showPreview(this.invoicePreviewViewModel.clientId, fromDate, toDate).subscribe(
      (response) => {
        if (response) {
          this.fillInvoiceItems(response)
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );

  }

  showPreInvoice(): void {
    this._router.navigate(['/preInvoice', this.invoicePreviewViewModel.invoiceId])

  }

  fillInvoiceItems(invoiceItems) {
    this.invoiceItems = invoiceItems;
    this.loadItems();
    this.agreedPrice = undefined;
    this._discountPercent = 0;
    this.calculateTotalPrice(invoiceItems);

  }


  calculateTotalPrice(items: InvoiceItemModel[]): void {
    let sum: number = 0;
    if (items != null) {
      for (var i = 0; i < items.length; i++) {
        for (var j = 0; j < items[i].prices.length; j++) {
          sum = sum + (items[i].prices[j].count * items[i].prices[j].price);
        }
      }
    }
    this.totalPrice = sum;
    this.calculateInvoicePrice();
  }

  calculateInvoicePrice(): void {

    this.calculatedPrice = this.totalPrice;

    if (this.discountPercent != undefined && this.discountPercent > 0 && this.discountPercent <= 100)
      this.calculatedPrice = this.calculatedPrice - (this.calculatedPrice * this.discountPercent / 100);

    this.agreedPrice = this.calculatedPrice;
  }

  createInvoice(): void {

  }


  onInvoiceSubmit(form: NgForm) {

    let isFormValid: boolean = validateForm(form);
    if (this.invoicePreviewViewModel.isEdit)
      this.updateInvoice(form);
    else
      if (isFormValid) {
        this.saveInvoice(form);
      }
  }

  onPreviewSubmit(form: NgForm) {
    this.fillInvoiceItems(null);
    let isFormValid: boolean = validateForm(form);
    //This essential because DateTimePicker not work properly for 1399-06-31
    isFormValid = true;
    //
    if (isFormValid) {
      this.invoicePreview();
    }

  }



  saveInvoice(form: NgForm) {


    if (this.invoiceItems == null || (this.invoiceItems != null && this.invoiceItems.length == 0)) {
      super.getToastr().error("جزئیات فاکتور آماده سازی نشده است", "");
      return;
    }

    if (this.discountPercent == undefined && this.agreedPrice == undefined) {
      super.getToastr().error("درصد تخفیف یا قیمت توافقی را وارد کنید", "");
      return;
    }


    if (this.agreedPrice > this.totalPrice) {
      super.getToastr().error("مبلغ توافق بزرگتر از مبلغ کل است", "");
      return;
    }


    super.setIsLoading(true);
    let createInvoiceModel: CreateInvoiceModel = new CreateInvoiceModel();
    createInvoiceModel.agreedCost = this.agreedPrice;
    createInvoiceModel.discount = this.discountPercent;
    createInvoiceModel.clientId = this.invoicePreviewViewModel.clientId;
    createInvoiceModel.fromDate = new Date(moment.utc(this.invoicePreviewViewModel.fromDate, 'jYYYY-jMM-jDD').toISOString().slice(0, 10));
    createInvoiceModel.toDate = new Date(moment.utc(this.invoicePreviewViewModel.toDate, 'jYYYY-jMM-jDD').toISOString().slice(0, 10));
    if (createInvoiceModel.agreedCost == undefined)
      createInvoiceModel.agreedCost = this.calculatedPrice;

    super.setIsLoading(true);
    this._invoiceService.createInvoice(createInvoiceModel).subscribe(
      (response) => {
        if (response) {
          super.getToastr().success("عملیات ثبت صورتحساب با موفقیت انجام شد.", "");
          this.invoicePreviewViewModel.invoiceId = response;
          this.initInvoice();
          form.reset();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }



  updateInvoice(form: NgForm) {
    if (this.invoicePreviewViewModel.invoiceState == InvoiceStateEnum.WaitingForPayment) {
      super.getToastr().error("وضعیت تغییر داده نشده است.", "");
      return;
    }

    super.setIsLoading(true);
    let setInvoiceStateModel: SetInvoiceStateModel = new SetInvoiceStateModel();
    setInvoiceStateModel.state = this.invoicePreviewViewModel.invoiceState;


    super.setIsLoading(true);
    this._invoiceService.setInvoiceState(this.invoicePreviewViewModel.invoiceId, setInvoiceStateModel).subscribe(
      (response) => {
        super.getToastr().success("عملیات تغییر وضعیت صورتحساب با موفقیت انجام شد.", "");
        this.initInvoice();
        form.reset();
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  handleCustomerFilter(value) {
    this.customerListFiltered = this.customers.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  handleClientFilter(value) {
    //this.clientListFiltered = this.clients.filter((s) => s.name.toLowerCase().indexOf(value.toLowerCase()) !== -1);
    this.globalValue = value;
    this.clientListFiltered = [];
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
    this.myIntervalId = setInterval(() => {
      this.myFunction();
    }, 1000);

  }

  getPagedClientList(value: string) {
    //super.setIsLoading(true);
    var queryString = "$top=10&$orderby=name";
    if (!isNullOrWhiteSpace(value))
      queryString += "&$filter=(contains(name,%27" + value + "%27))";
    this._clientManagment.searchPagedClientList(null, null, queryString, this.selectedCustomer.id, null).subscribe(
      (response) => {
        this.clients = response.items;
        this.clientListFiltered = this.clients;
        if (this.clients.length > 0) {
          this.invoicePreviewViewModel.clientId = this.clients[0].id;
          this.selectedClient = this.clients[0];
        }
        this.clientsUpdated.next();

        //super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        //super.setIsLoading(false);
      }
    );
  }

  myFunction() {
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
    this.getPagedClientList(this.globalValue);
  }

  ngOnDestroy() {
    if (this.myIntervalId) {
      clearInterval(this.myIntervalId);
    }
  }

}


export class InvoicePreviewViewModel {
  invoiceId: number;
  customerId: number;
  clientId: number;
  fromDate: string;
  toDate: string;
  isEdit: boolean;
  canSave: boolean;
  invoiceState: number;
}




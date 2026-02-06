import { Component, OnInit } from "@angular/core";
import { Router } from "@angular/router";
import { searchViewModel } from "./searchViewModel";
import { BaseComponent } from '../../../../shared/base.component';
import { ToastrService } from "ngx-toastr";
import { handleException, validateForm, nSwaggHandleException, generateRowNumber, generateRowNumberAny, saveState, setState, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { NgForm, FormGroup, FormControl, Validators } from "@angular/forms";
import { CustomerViewModel } from "../../../../shared/models/customer/customerView.model";
import { CustomerManagment } from "../../customer/customer.management";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { State, process } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { InvoiceViewModel } from "../../../../shared/models/invoice/invoiceView.model";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { formatNumber, NumberPipe } from "@progress/kendo-angular-intl";
import { CustomerModel } from "../../../../shared/models/customer/customer.model";
import { ClientModel } from "../../../../shared/models/client/client.model";
import { InvoiceService } from "../Invoice.service";
import { CustomerService } from "../../customer/customer.service";
import { ClientService } from "../../client/client.service";
import { ClientManagment } from "../../client/client.management";
import { InvoiceStateEnum } from "../../../../shared/models/enum/invoiceStatus.enum";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";


@Component({
  selector: 'invoicelist',
  templateUrl: './invoiceList.component.html'
})
export class InvoiceListComponent extends BaseComponent implements OnInit {

  public componentName: string = "InvoiceList";
  public invoices: InvoiceViewModel[];
  customers: CustomerModel[];
  public customerListFiltered: CustomerModel[];
  public selectedCustomer: CustomerModel = new CustomerModel();
  clients: ClientModel[];
  public clientListFiltered: ClientModel[];
  public selectedClient: ClientModel = new ClientModel();
  public globalValue: string;
  myIntervalId: any;

  customerId: number = 0;

  public tempInvoiceList: InvoiceViewModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();
  public HasInvoiceDetailAccess = false;
  public HasCreateInvoiceAccess = false;
  private userAccessList: UserAccess = new UserAccess();

  constructor(private customerManager: CustomerManagment,
    private _invoiceService: InvoiceService,
    private _customerService: CustomerService,
    private sharedDataService: SharedDataService,
    private _clientManagment: ClientManagment,
    private _router: Router,
    private toasterPara: ToastrService,
    translateServiceParameter: LanguageManagerService,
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

    this.customerId = 0;
    this.getCustomers();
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
      this.HasCreateInvoiceAccess = true;
      this.HasInvoiceDetailAccess = true;
    }
  }

  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateInvoice") > -1)
      this.HasCreateInvoiceAccess = true;

    if (actions.indexOf("GetInvoice") > -1)
      this.HasInvoiceDetailAccess = true;
  }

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
    this.gridData = process(this.invoices, this.state) as any;
  }
  //////////////////////////////////////

  getInvoiceStateName(invoiceState: InvoiceStateEnum) {
    switch (invoiceState) {
      case InvoiceStateEnum.WaitingForPayment:
        return 'منتظر برای پرداخت';
      case InvoiceStateEnum.Cancel:
        return 'لغو شده';
      case InvoiceStateEnum.Paid:
        return 'پرداخت شده';
      default:
        return 'نامشخص';
    }
  }


  getCustomers() {
    super.setIsLoading(true);
    this._customerService.getCustomers().subscribe(
      (response) => {
        this.customers = null;
        if (response) {
          this.customers = response;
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

  getClients(customerId: number) {
    super.setIsLoading(true);
    this._clientManagment.getClientListByCustomerId(customerId).subscribe(
      (response) => {
        this.clients = null;
        if (response) {
          this.clients = response;
          this.selectedClient = null;
          if (this.clients.length > 0) {
            this.selectedClient = this.clients[0];
          }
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

  customerChange(customerId: number): void {
    //this.getClients(customerId);
    this.clients = null;
    this.clientListFiltered = null;
    this.selectedClient = null;
    if (this.selectedCustomer != undefined) {
      //this.getClients(this.selectedCustomer.id);
      this.getPagedClientList("");
    }

  }

  clientChange(clientId: number): void {

  }

  getInvoices(): void {

    let clientId = 0;
    if (this.selectedClient != undefined && this.selectedClient.id != undefined)
      clientId = this.selectedClient.id;

    super.setIsLoading(true);
    this._invoiceService.getInvoices(clientId.toString()).subscribe(//this.searchViewModel.clientId.toString()).subscribe(
      (response) => {
        this.invoices = null;
        if (response) {
          this.invoices = <InvoiceViewModel[]>response;
          this.invoices.forEach(item => {
            item.invoiceStateText = this.getInvoiceStateName(item.invoiceState);
            item.fromDateText = this.jalaliPipe.transform(item.fromDate);
            item.toDateText = this.jalaliPipe.transform(item.toDate);
            item.totalCostText = formatNumber(item.totalCost);
          });
          generateRowNumberAny(this.invoices);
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

  invoiceDeatil(invoiceId: number) {
    this._router.navigate(['/invoices', invoiceId]);

  }

  createInvoice() {
    this._router.navigate(['/invoices', 0]);
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

  

  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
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
          this.selectedClient = this.clients[0];
        }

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

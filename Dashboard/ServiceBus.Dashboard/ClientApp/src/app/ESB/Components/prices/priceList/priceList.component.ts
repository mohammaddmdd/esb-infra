import { OnInit, Component } from "@angular/core";
import { Router } from "@angular/router";
import { BaseComponent } from "../../../../shared/base.component";
import { ToastrService } from "ngx-toastr";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { MethodTypeEnum } from "../../../../shared/models/enum/httpmethodtype.enum";
import { EnumValues } from "enum-values";
import { handleException, generateRowNumberAny, saveState, setState, isNullOrWhiteSpace } from "../../../../shared/common/utility";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { process, State } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { SubscriptionApiModuleView } from "../../../../shared/models/subscription/api/subscriptionApiModuleView.model";
import { CustomerModel } from "../../../../shared/models/customer/customer.model";
import { ClientModel } from "../../../../shared/models/client/client.model";
import { SubscriptionModel } from "../../../../shared/models/subscription/subscription.model";
import { CustomerService } from "../../customer/customer.service";
import { ClientManagment } from "../../client/client.management";
import { SubscriptionManagement } from "../../subscription/subscription.management";
import { SubscriptionApiModelViewModel } from "../../../../shared/models/subscription/api/subscriptionApiModelView.model";
import { SubscriptionAndModuleApiViewModel } from "../../../../shared/models/subscription/api/subscriptionAndModuleApiView.model";
import { SubscriptionService } from "../../subscription/subscription.service";
import { ActionModel } from "../../../../shared/models/role/action.model";
import { SharedDataService } from "../../../../shared/sharedData.service";
import { UserAccess } from "../../../../shared/models/role/userAccess.model";

@Component({
  selector: 'pricelist',
  templateUrl: './priceList.component.html'
})
export class PriceListComponent extends BaseComponent implements OnInit {

  public componentName: string = "PriceList";
  public kendoConsts: KendoConsts = new KendoConsts();
  apis: SubscriptionApiModuleView[];
  searchViewModel: searchViewModel = new searchViewModel();
  customers: CustomerModel[];
  public customerListFiltered: CustomerModel[];
  public selectedCustomer: CustomerModel = new CustomerModel();

  customerId: number = 0;
  public HasCreatePriceAccess = false;
  private userAccessList: UserAccess = new UserAccess();
  clients: ClientModel[];
  public clientListFiltered: ClientModel[];
  public selectedClient: ClientModel = new ClientModel();

  subscriptions: SubscriptionModel[];
  public subscriptionListFiltered: SubscriptionModel[];
  public selectedSubscription: SubscriptionModel = new SubscriptionModel();
  public globalValue: string;
  myIntervalId: any;


  constructor(
    private _customerService: CustomerService,
    private _clientService: ClientManagment,
    private _subscriptionService: SubscriptionService,
    private _router: Router,
    private sharedDataService: SharedDataService,
    private toasterPara: ToastrService,
    translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }
  ManageAccesses() {
    var actions = this.userAccessList.actions.map(a => a.id);
    if (actions.indexOf("CreateSubscriptionApiPrice") > -1)
      this.HasCreatePriceAccess = true;
  }

  customerChange(customerId: number): void {
    this.clients = null;
    this.clientListFiltered = null;
    this.selectedClient = null;
    this.subscriptions = null;
    this.subscriptionListFiltered = null;
    this.selectedSubscription = null;
    this.apis = null;
    if (!(this.selectedCustomer != undefined && this.selectedCustomer.id != undefined))
      return;
    else
      customerId = this.selectedCustomer.id;

    //this.getClientList(this.selectedCustomer.id)
    this.getPagedClientList("");

  }

  getClientList(customerId: number) {
    super.setIsLoading(true);
    this._clientService.getClientListByCustomerId(customerId).subscribe(
      (response) => {
        this.searchViewModel.subscriptionId = 0;
        if (response) {
          this.clients = response;
          if (this.clients.length > 0) {
            this.selectedClient = this.clients[0];
            this.clientChange(this.clients[0].id);
          }
        }
        this.clientListFiltered = this.clients
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  clientChange(clientId: number): void {
    this.subscriptions = null;
    this.subscriptionListFiltered = null;
    this.selectedSubscription = null;
    this.apis = null;
    if (!(this.selectedClient != undefined && this.selectedClient.id != undefined))
      return;
    else
      clientId = this.selectedClient.id;

    super.setIsLoading(true);
    this._subscriptionService.getSubscriptions(clientId).subscribe(
      (response) => {
        this.searchViewModel.subscriptionId = 0;
        if (response) {
          this.subscriptions = response;
          if (this.subscriptions.length > 0) {
            this.searchViewModel.subscriptionId = this.subscriptions[0].subscriptionId;
            this.selectedSubscription = this.subscriptions[0];
          }
        }
        this.subscriptionListFiltered = this.subscriptions;
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );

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
    super.setIsLoading(true);
    this._customerService.getCustomers().subscribe(
      (response) => {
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
      this.HasCreatePriceAccess = true;
    }
  }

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

  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    saveState(this);
    generateRowNumberAny(this.apis);
    this.gridData = process(this.apis, this.state) as any;
  }
  //////////////////////////////////////


  getApis(): void {
    this.searchViewModel.subscriptionId = 0;
    if (this.selectedSubscription != undefined && this.selectedSubscription.subscriptionId != undefined)
      this.searchViewModel.subscriptionId = this.selectedSubscription.subscriptionId;

    super.setIsLoading(true);
    this._subscriptionService.getSubscriptionApis(this.searchViewModel.subscriptionId).subscribe(
      (apis) => {
        if (apis) {
          this.apis = <SubscriptionApiModuleView[]>apis;
          this.apis.forEach(item => {
            item.methodTypeText = this.getMethodTypeName(item.methodType as number);
          })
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

  pricing(subscriptionApiId: number): void {
    this._router.navigate(['/prices/' + subscriptionApiId]);
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

  getMethodTypeName(id: number) {
    return EnumValues.getNameFromValue(MethodTypeEnum, Number(id));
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

  handleSubscriptionFilter(value) {
    this.subscriptionListFiltered = this.subscriptions.filter((s) => s.moduleName.toLowerCase().indexOf(value.toLowerCase()) !== -1);
  }

  getPagedClientList(value: string) {
    //super.setIsLoading(true);
    var queryString = "$top=10&$orderby=name";
    if (!isNullOrWhiteSpace(value))
      queryString += "&$filter=(contains(name,%27" + value + "%27))";
    this._clientService.searchPagedClientList(null, null, queryString, this.selectedCustomer.id, null).subscribe(
      (response) => {
        this.clients = response.items;
        this.clientListFiltered = this.clients;
        if (this.clients.length > 0) {
          this.selectedClient = this.clients[0];
          this.clientChange(this.clients[0].id);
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

export class searchViewModel {
  public subscriptionId: number = 0;
}


import { Component, OnInit } from "@angular/core";
import { Router, ActivatedRoute } from "@angular/router";
import { BaseComponent } from '../../../../shared/base.component';
import { ToastrService } from "ngx-toastr";
import { handleException, validateForm, nSwaggHandleException, generateRowNumberAny } from "../../../../shared/common/utility";
import { NgForm } from "@angular/forms";
import { CustomerViewModel } from "../../../../shared/models/customer/customerView.model";
import { CustomerManagment } from "../../customer/customer.management";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { InvoicePreviewViewModel } from "../createInvoice/createInvoice.component";
import { JalaliPipe } from "../../../../shared/pipes/jalaliDate.pipe";
import { InvoiceStatePipe } from "../../../../shared/pipes/invoiceState.pipe";
import { State, process } from "@progress/kendo-data-query";
import { PageChangeEvent } from "@progress/kendo-angular-grid";
import { InvoiceItemWithPrice } from "../invoiceItemWithPrice";
import { KendoConsts } from "../../../../shared/common/kendoConsts";
import { InvoiceModel } from "../../../../shared/models/invoice/invoice.model";
import { InvoiceService } from "../Invoice.service";
import { ClientManagment } from "../../client/client.management";


@Component({
  selector: 'preview-invoice',
  templateUrl: './preInvoice.component.html'
})
export class PreInvoiceComponent extends BaseComponent implements OnInit {
  public componentName: string = "PreInvoice";

  invoiceId: number = 0;
  calculatedPrice: number = 0;
  invoice: InvoiceModel = new InvoiceModel();

  public tempInvoiceList: InvoiceModel[];
  public searchInput: string;
  public kendoConsts: KendoConsts = new KendoConsts();

  constructor(private customerManager: CustomerManagment,
    private clientManagment: ClientManagment,
    private _invoiceService: InvoiceService,
    private _router: Router,
    private toasterPara: ToastrService,
    translateServiceParameter: LanguageManagerService,
    private _route: ActivatedRoute,
    private jalaliPipe: JalaliPipe) {
    super(toasterPara, translateServiceParameter);
  }


  ngOnInit(): void {
    this.invoiceId = +this._route.snapshot.paramMap.get('id');
    this.getInvoice(this.invoiceId);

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


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    let invoiceItemWithPrice = InvoiceItemWithPrice.fillInvoiceItemWithPrice(this.invoice.items, this.jalaliPipe);
    generateRowNumberAny(invoiceItemWithPrice);
    this.gridData = process(invoiceItemWithPrice, this.state) as any;
  }
  //////////////////////////////////////


  doPrint(): void {
    //this.doPrint1();
    this.doPrint2();
  }


  doPrint1(): void {
    var printPage = document.getElementById("printSectionId").innerHTML;
    var newwindow = window.open("", "result", "status=1,width=650,height=400,scrollbars=yes,menubar=yes");
    newwindow.document.open("text/html", "replace");
    newwindow.document.write("<html><head>" +
      "<title>صورتحساب</title></head><body>");
    newwindow.document.write(printPage);
    newwindow.document.write("</body></html>");
    newwindow.document.write("<script> document.onreadystatechange = function(){   if(document.readyState=='loaded' || document.readyState=='complete') window.print(); } <" + "/script>");
    newwindow.document.close();
  }

  doPrint2(): void {
    // get the content of html element that you want to print
    var innerContents = document.getElementById("printSectionId").innerHTML;
    // open a popup window to draw your html
    var popupWinindow = window.open('', '_blank', 'width=600,height=700,scrollbars=no,menubar=no,toolbar=no,location=no,status=no,titlebar=no');
    popupWinindow.document.open();
    var styles = '"styles.css"; "../node_modules/bootstrap/dist/css/bootstrap.min.css"; "assets/css/toastr.css"; "assets/css/StyleESBServiceBusDashboard.css"';
    // embed your css file and CDN css file into head, embed html content into body
    popupWinindow.document.write("<html><head>" +
      //"<link href='style.css' type='text/css'  />" +
      //"<link href='../node_modules/bootstrap/dist/css/bootstrap.min.css'  type='text/css'/>" +
      //"<link href='assets/css/toastr.css' type='text/css'/>" +
      "<link href='../assets/css/StyleESBServiceBusDashboard.css' rel='stylesheet' type='text/css'/>" +
      "</head><body class='print-lable-preFactor' onload='window.print()'>" + innerContents + "</html>");
    //popupWinindow.document.write('<html><head><link rel="stylesheet" type="text/css" href="style.css" /><link rel="stylesheet" href=styles /></head><body onload="window.print()">' + innerContents + '</html>');
    popupWinindow.document.write("<script> document.onreadystatechange = function(){   if(document.readyState=='loaded' || document.readyState=='complete') window.print(); } <" + "/script>");
    popupWinindow.document.close();

  }



  getInvoice(invoiceId: number): void {
    super.setIsLoading(true);
    this._invoiceService.getInvoice(invoiceId).subscribe(
      (response) => {
        this.invoice = null;
        if (response) {
          this.invoice = response;
          //this.invoice.customerName = this.customerManager.getCustomer(this.invoice.customerId).name;
          //this.invoice.clientName = this.clientManagment.getClientListByCustomerId(this.invoice.customerId).this.invoice.clientId).
          this.loadItems();
          this.calculatedPrice = this.invoice.totalCost - (this.invoice.totalCost * this.invoice.discount / 100);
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




  onPageChange(event) {
    super.getPaginationConfig().config.currentPage = event;
  }

}

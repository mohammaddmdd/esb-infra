import { InvoiceItemModel } from "../../../shared/models/invoice/invoiceItem.model";
import { formatNumber } from "@progress/kendo-angular-intl";
import { JalaliPipe } from "../../../shared/pipes/jalaliDate.pipe";

export class InvoiceItemWithPrice {
  moduleName: string;
  apiName: string;
  fromDate: Date;
  toDate: Date;
  price: number;
  count: number;
  fromDateText: string;
  toDateText: string;
  priceText: string;
  priceTotalText: string;

  static fillInvoiceItemWithPrice(invoiceItems: InvoiceItemModel[], jalaliPipe: JalaliPipe): InvoiceItemWithPrice[] {
    let result: InvoiceItemWithPrice[] = [];
    if (invoiceItems) {
      for (var i = 0; i < invoiceItems.length; i++) {
        for (var j = 0; j < invoiceItems[i].prices.length; j++) {
          let item = new InvoiceItemWithPrice();
          item.apiName = invoiceItems[i].apiName;
          item.moduleName = invoiceItems[i].moduleName;
          item.count = invoiceItems[i].prices[j].count;
          item.price = invoiceItems[i].prices[j].price;
          item.fromDate = invoiceItems[i].prices[j].fromDate;
          item.toDate = invoiceItems[i].prices[j].toDate;
          item.fromDateText = jalaliPipe.transform(item.fromDate);
          item.toDateText = jalaliPipe.transform(item.toDateText);
          item.priceText = formatNumber(item.price);
          item.priceTotalText = formatNumber(item.price * item.count);
          result.push(item);
        }
      }
    }
    return result;
  }

}

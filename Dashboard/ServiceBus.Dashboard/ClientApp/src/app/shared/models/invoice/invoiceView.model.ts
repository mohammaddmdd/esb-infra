import { InvoiceModel } from "./invoice.model";

export class InvoiceViewModel extends InvoiceModel {
  public invoiceStateText?: string;
  public fromDateText?: string;
  public toDateText?: string;
  public totalCostText?: string;
}

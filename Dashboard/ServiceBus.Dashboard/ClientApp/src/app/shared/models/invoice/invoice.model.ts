import { InvoiceStateEnum } from "../enum/invoiceStatus.enum";
import { InvoiceItemModel } from "./invoiceItem.model";

export class InvoiceModel  {
  id: number;
  clientId: number;
  clientName: string;
  customerId: number;
  customerName: string;
  agreedCost: number;
  discount: number;
  fromDate: string;
  toDate: string;
  invoiceState: InvoiceStateEnum;
  totalCost: number;
  discountPercentage: number;
  relatedInvoiceId: number;
  items: InvoiceItemModel[];
}

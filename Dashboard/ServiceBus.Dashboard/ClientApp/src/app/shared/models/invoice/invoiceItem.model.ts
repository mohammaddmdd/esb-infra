import { InvoiceItemPricesModel } from "./invoiceItemPrices.model";

export class InvoiceItemModel  {
  public id: number;
  public name: string;
  public registerDate: Date;
  public isEnabled: boolean;
  public subscriptionApiId: number;
  public apiName?: string | undefined;
  public moduleApiId: number;
  public moduleId: number;
  public moduleName?: string | undefined;
  public prices?: InvoiceItemPricesModel[] | undefined;

}

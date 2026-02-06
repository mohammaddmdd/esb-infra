import { Pipe, PipeTransform } from "@angular/core";
import { InvoiceStateEnum } from "../models/enum/invoiceStatus.enum";

@Pipe({
  name: 'invoiceStatePipe'
})
export class InvoiceStatePipe implements PipeTransform {
  transform(value: InvoiceStateEnum): string {
    switch (value) {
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
}


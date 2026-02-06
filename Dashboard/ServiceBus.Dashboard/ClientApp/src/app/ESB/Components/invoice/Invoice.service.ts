import { Http, Response, RequestOptions, Headers, URLSearchParams } from "@angular/http";
import { Injectable } from "@angular/core";
import { Subject } from 'rxjs/Subject';
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { forEach } from "@angular/router/src/utils/collection";
import { HttpClient } from "@angular/common/http";
import { InvoiceModel } from "../../../shared/models/invoice/invoice.model";
import { CreateInvoiceModel } from "../../../shared/models/invoice/createInvoice.model";
import { SetInvoiceStateModel } from "../../../shared/models/invoice/setInvoiceState.model";
import { InvoiceItemModel } from "../../../shared/models/invoice/invoiceItem.model";


@Injectable()
export class InvoiceService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  }

  getInvoices(clientId: string): Observable<InvoiceModel[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Invoices?clientId=' + clientId)
      .map(
        (response: any) => {
          const data: InvoiceModel[] = response;
          return data;
        }
      );
  }

  getInvoice(invoiceId: number): Observable<InvoiceModel | null> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Invoices/' + invoiceId)
      .map(
        (response: any) => {
          const data: InvoiceModel = response;
          return data;
        }
      );
  }

  createInvoice(model: CreateInvoiceModel | null): Observable<number> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Invoices', model)
      .map((response: any) => {
        const data: number = response;
        return data;
      }
      );
  }

  setInvoiceState(invoiceId: number, model: SetInvoiceStateModel | null): Observable<void> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Invoices/' + invoiceId + '/SetState', model)
      .map((response: any) => {
        return response;
      }
      );

  }

  showPreview(clientId: number, from: Date, to: Date): Observable<InvoiceItemModel[]> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/Invoices/preview/' + clientId + '/' + from.toDateString() + '/' + to.toDateString())
      .map((response: any) => {
        const data: InvoiceItemModel[] = response;
        return data;
      }
      );
  }

}

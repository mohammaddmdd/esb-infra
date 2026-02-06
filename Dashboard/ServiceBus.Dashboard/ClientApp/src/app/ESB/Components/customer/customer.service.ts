import { Http, Response, RequestOptions, Headers, URLSearchParams } from "@angular/http";
import { Injectable } from "@angular/core";
import { Subject } from 'rxjs/Subject';
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { CustomerModel } from "../../../shared/models/customer/customer.model";
import { CustomerClientModel } from "../../../shared/models/customerclient.model";
import { AddCustomerModel } from "../../../shared/models/customer/addCustomer.model";
import { UpdateCustomerModel } from "../../../shared/models/customer/updateCustomer.model";
import { HttpClient} from "@angular/common/http";


@Injectable()
export class CustomerService extends BaseService {

  constructor(private httpClient: HttpClient) {
    super();
  } 

  getCustomers(): Observable<any> {
    return this.httpClient.get<CustomerModel[]>(super.getApplicationServiceUrl() + '/api/customers')
      .map(
          (response: any) => {
          const data: CustomerModel[] = response;
              data.sort(function (a, b) {
                  if (a.name < b.name) { return -1; }
                  if (a.name > b.name) { return 1; }
                  return 0;
              });   
          return data;
        }
      );
  }

  getCustomerById(id: number): Observable<any> {
    return this.httpClient.get(super.getApplicationServiceUrl() + '/api/customers/' + id)
      .map((response: any) => {
        const data: CustomerClientModel = response;
          return data;
        }
      );
  }

  insertCustomer(customerModel: AddCustomerModel): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/customers', customerModel)
      .map((response: any) => {
        const data: CustomerModel = response;
          return data;
        }
      );
  }

  updateCustomer(customerModel: UpdateCustomerModel): Observable<any> {
    return this.httpClient.put(super.getApplicationServiceUrl() + '/api/customers', customerModel)
      .map((response: any) => {
        const data: CustomerModel = response;
          return data;
        }
      );
  }

  deleteCustomer(customerId: number): Observable<any> {
    return this.httpClient.delete(super.getApplicationServiceUrl() + '/api/customers/' + customerId);
  }
}

import { Injectable } from "@angular/core";
import { CustomerService } from "./customer.service";
import { Observable } from "rxjs/Observable";
import { JalaliPipe } from "../../../shared/pipes/jalaliDate.pipe";
import { CustomerViewModel } from "../../../shared/models/customer/customerView.model";
import { isListEmpty, sortByIdDescending, generateRowNumber } from "../../../shared/common/utility";
import { CustomerModel } from "../../../shared/models/customer/customer.model";
import { UpdateCustomerModel } from "../../../shared/models/customer/updateCustomer.model";

@Injectable()
export class CustomerManagment {

  constructor(private customerService: CustomerService, private jalaliPipe: JalaliPipe) {
  }

  public getCustomerList(): Observable<CustomerViewModel[]> {
    return this.customerService.getCustomers().map((response) => {
      let customerList: CustomerViewModel[] = response;
      if (!isListEmpty(customerList)) {
        sortByIdDescending(customerList);

        customerList.forEach(item => {
          item.isEditMode = false;
          item.persianRegisteredDate = this.jalaliPipe.transform(item.registerDate, 'تاریخ YYYY/MM/DD ، ساعت HH:mm');
        });

        generateRowNumber(customerList);
      }
      return customerList;
    });
  }

  public getCustomer(id: number): Observable<CustomerViewModel> {
    return this.customerService.getCustomerById(id).map((response) => {
      let customerViewModel: CustomerViewModel = response;
      if (customerViewModel)
        customerViewModel.isEditMode = false;
      return customerViewModel;
    });
  }

  public insertCustomer(customerViewModel: CustomerViewModel): Observable<CustomerViewModel> {

    let customerModel: CustomerModel = customerViewModel;
    return this.customerService.insertCustomer(customerModel)
      .map((response) => {
        let customerViewModel: CustomerViewModel = response;
        if (customerViewModel)
          customerViewModel.isEditMode = false;
        return customerViewModel;
      });
  }

  public updateCustomer(customerModel: CustomerViewModel): Observable<CustomerViewModel> {

    let updateCustomerModel: UpdateCustomerModel = new UpdateCustomerModel(customerModel.id, customerModel.name, customerModel.isEnabled);
    return this.customerService.updateCustomer(updateCustomerModel)
      .map((response) => {
        let customerViewModel: CustomerViewModel = response;
        if (customerViewModel)
          customerViewModel.isEditMode = false;
        return customerViewModel;
      });
  }

  public deleteCustomer(customerId: number): Observable<any> {
    return this.customerService.deleteCustomer(customerId).map((response) => {
      return true;
    });
  }
}

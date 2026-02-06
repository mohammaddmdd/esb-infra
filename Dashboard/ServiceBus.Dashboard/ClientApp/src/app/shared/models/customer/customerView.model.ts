import { CustomerModel } from "./customer.model";

export class CustomerViewModel extends CustomerModel {
  public isEditMode: boolean;
  public persianRegisteredDate: string;
}

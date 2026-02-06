import { BaseModel } from "./../base.Model";

export class CustomerModel extends BaseModel {
  public name: string;
  public registerDate: Date;
  public isEnabled: boolean;
}

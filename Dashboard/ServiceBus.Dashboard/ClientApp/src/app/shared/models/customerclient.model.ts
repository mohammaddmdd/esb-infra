import { ClientModel } from "./client/client.model";

export class CustomerClientModel {
  id: number;
  name?: string | undefined;
  registerDate: Date;
  isEnabled: boolean;
  clients?: ClientModel[] | undefined;
}

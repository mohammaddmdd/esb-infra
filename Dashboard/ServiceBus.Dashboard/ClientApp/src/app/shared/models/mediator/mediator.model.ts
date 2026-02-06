import { BaseModel } from "../base.Model";

export class MediatorModel extends BaseModel {
  public guid: string;
  public skipProviderErrors: boolean;
  public name: string;
  public nameSpace: string;
  public attachPath: string;
  public reversible: boolean;
  public zone: string;
  public requestTimeout: number;
  public endpointAddressId: string;
  public endpointAddressName: string;
  public mediatorType: number;
  public usingVersion: string;
}

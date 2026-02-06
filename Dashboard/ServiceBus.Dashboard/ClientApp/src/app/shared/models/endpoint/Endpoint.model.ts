import { BaseModel } from "../base.Model";

export class EndpointModel extends BaseModel {
  public guid: string;
  public name: string;
  public address: string;
  public thumbPrint: string;
  public includeCertificate: boolean;
}

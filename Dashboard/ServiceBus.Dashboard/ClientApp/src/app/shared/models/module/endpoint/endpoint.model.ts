import { BaseModel } from "../../base.Model";

export class EndpointModel extends BaseModel {
  public url: string;
  public certificate: any;
  public sslPolicy: number;
  public hasCertificate: boolean;
  public isCertificateDeleted: boolean;
}

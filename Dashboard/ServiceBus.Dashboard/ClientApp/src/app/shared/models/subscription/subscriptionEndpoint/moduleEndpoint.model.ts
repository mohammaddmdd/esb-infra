import { BaseModel } from "../../base.Model";

export class ModuleEndpointModel extends BaseModel{
  public url: string;
  public sslPolicy: number;
  public hasCertificate: boolean;
}

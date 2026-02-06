import { BaseModel } from "../base.Model";

export class ClientModel extends BaseModel {
  public name?: string;
  public apiKey: string;
  public publicKey?: string;
  public isEnabled: boolean;
  public cryptographyResponsePublicKey?: string;
  public nickname?: string;
  public password?: string;
  public passwordMain?: string;
  public mobileNumber: string;
  public cifStaticPassword: string;
  public cifStaticPasswordMain: string;
  public basicAuthUsername: string;
  public basicAuthPassword: string;
  public basicAuthPasswordMain: string;
  public basicAuthGateIndex: string;
  public basicAuthGateType: string;
}

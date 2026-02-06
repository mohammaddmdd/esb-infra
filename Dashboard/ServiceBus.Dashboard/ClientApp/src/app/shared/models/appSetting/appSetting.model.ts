import { BaseModel } from "../base.Model";

export class AppSettingModel extends BaseModel {
  public guid: string;
  public key: string;
  public value: string;
  public group: string;
  public description: string;
  public isEncrypted: boolean;
  public configType: number;
}

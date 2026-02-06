export class AddOrUpdateAppSettingModel {
  public key: string;
  public value: string;
  public group: string;
  public description: string;
  public isEncrypted: boolean;
  public configType: number;
}

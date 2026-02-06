import { EsbConnectionTypeEnum } from "../enum/esbConnectionType.enum";

export class AddOrUpdateModuleModel {
  public name: string;
  public moduleSection: string;
  public moduleType: number;
  public isEnabled: boolean;
  public authenticationSchema: string;
  public soapTargetNamespace: string;
  public esbConnectionType: EsbConnectionTypeEnum;
}

import { BaseModel } from "../base.Model";
import { EsbConnectionTypeEnum } from "../enum/esbConnectionType.enum";

export class ModuleModel extends BaseModel {
  public id: number;
  public name: string;
  public moduleType: number;
  public moduleSection: string;
  public isEnabled: boolean;
  public authenticationSchema: string;
  public soapTargetNamespace: string;
  public esbConnectionType: EsbConnectionTypeEnum;
  public hasWsdl: boolean;
}

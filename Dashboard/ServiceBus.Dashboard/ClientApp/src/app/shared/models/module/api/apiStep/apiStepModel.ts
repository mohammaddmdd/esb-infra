import { BaseModel } from "../../../base.Model";

export class ApiStepModel extends BaseModel {

  public guid: string;
  public mediatorId: string;
  public stepSkipProviderErrors: boolean;
  public stepName: string;
  public stepNameSpace: string;
  public stepAttachPath: string;
  public stepReversible: boolean;
  public stepZone: string;
  public stepRequestTimeout: number;
  public stepEndpointAddressId: string;
  public stepEndpointAddressName: string;
  public useSimulator: string;
  public step: string;
  public persistEndpointReq: boolean;
  public isIgnoreCookie: boolean;
  public cryptographyAlgorithm: number;
  public isActive: boolean;
  public mediatorStepKind: number;
  public stepRunningKind: number;
  public usingVersion: string;
  public sendAckBeforeProcess: boolean;
  public sendAckBeforeProcessUI: number;
  public useHttpRequestQueue: boolean;
}

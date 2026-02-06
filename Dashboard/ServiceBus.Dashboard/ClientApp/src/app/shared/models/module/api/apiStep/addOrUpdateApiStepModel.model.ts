export class AddOrUpdateApiStepModel {
  public mediatorId: string;
  public stepSkipProviderErrors: boolean;
  public stepName: string;
  public stepNameSpace: string;
  public stepAttachPath: string;
  public stepReversible: boolean;
  public stepZone: string;
  public stepRequestTimeout: number;
  public stepEndpointAddressId: string;
  public useSimulator: string;
  public persistEndpointReq: boolean;
  public isIgnoreCookie: boolean;
  public cryptographyAlgorithm: number;
  public isActive: boolean;
  public usingVersion: string;
  public sendAckBeforeProcess: boolean;
  public sendAckBeforeProcessUI: number;
}

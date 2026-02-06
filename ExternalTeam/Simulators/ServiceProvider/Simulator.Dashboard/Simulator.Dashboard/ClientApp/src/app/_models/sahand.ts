export class SahandFormData {
  public sahandPublicPem?: string
  public sahandUsername?: string
  public sahandUrl?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public hostName?: string
  public cardNumber?: string
  public amount?: string
  public terminalTypeCode?: string
  public action?: string
  public cardAcceptorUrl?: string
  public cardAcceptorEmail?: string
  public cardAcceptorTel?: string
  public acceptorTerminalId?: string
  public cardAcceptorName?: string
  public trace?: string
  public acquire?: string
  public mcc?: string
  public cardAcceptorId?: string
  public otpRequesterId?: string
}
export class SahandFormInputData {
  public sahandPublicPem?: string
  public sahandUrl?: string
  public sahandUsername?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public hostName?: string
  public inputData?: string
}
export class SahandRequest {
  public sahandPublicPem?: string
  public sahandUrl?: string
  public sahandUsername?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public hostName?: string
  public inputData?: string
}

export class InputData {
  public trace?: string
  public cardNumber?: string
  public amount?: string
  public acquire?: string
  public terminalTypeCode?: string
  public mcc?: string
  public cardAcceptorId?: string
  public cardAcceptorName?: string
  public cardAcceptorUrl?: string
  public cardAcceptorEmail?: string
  public cardAcceptorTel?: string
  public action?: string
  public acceptorTerminalId?: string
  public otpRequesterId?: string
  public payeeCard?: string
}

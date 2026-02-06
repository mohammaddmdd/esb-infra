export class HarimFormData {
  public harimPublicPem?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public harimUsername?: string
  public harimUrl?: string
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
export class HarimFormInputData {
  public harimPublicPem?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public harimUrl?: string
  public harimUsername?: string
  public hostName?: string
  public inputData?: string
}
export class HarimRequest {
  public harimPublicPem?: string
  public privateKeyXml?: string
  public sharedSecret?: string
  public harimUrl?: string
  public harimUsername?: string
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

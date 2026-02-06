import { BaseModel } from "../base.Model";
import { AcknowledgementModeEnum } from "../enum/acknowledgementMode.enum";
import { AcknowledgementStrategyEnum } from "../enum/acknowledgementStrategy.enum";
import { MessageDeliveryModeEnum } from "../enum/messageDeliveryMode.enum";

export class AMQueueModel extends BaseModel {
  public guid: string;
  public inBondQueueName: string;
  public outBondQueueName: string;
  public correllationName: string;
  public inEndPointAddress: string;
  public outEndPointAddress: string;
  public concurrentConsumerCount: number = 1;
  public enabled: boolean;
  public inUserName: string;
  public inPassword: string;
  public outUserName: string;
  public outPassword: string;
  public msgDeliveryMode: MessageDeliveryModeEnum;
  public acknowledgementMode: AcknowledgementModeEnum;
  public acknowledgementStrategy: AcknowledgementStrategyEnum;
  public maxIncomingRequestCount: number = 100;
  public maxIncomingRequestCheckingInterval: number = 100;
  public isBatch: boolean;
  public maxCount: number = 1;
  public maxTime: number = 1;
  public enableDlqConsumer: boolean;
  
}

import { AcknowledgementModeEnum } from "../enum/acknowledgementMode.enum";
import { AcknowledgementStrategyEnum } from "../enum/acknowledgementStrategy.enum";
import { MessageDeliveryModeEnum } from "../enum/messageDeliveryMode.enum";

export class AddOrUpdateAMQueueModel {
  public inBondQueueName: string;
  public outBondQueueName: string;
  public correllationName: string;
  public inEndPointAddress: string;
  public outEndPointAddress: string;
  public concurrentConsumerCount: number;
  public enabled: boolean;
  public inUserName: string;
  public inPassword: string;
  public outUserName: string;
  public outPassword: string;
  public msgDeliveryMode: MessageDeliveryModeEnum;
  public acknowledgementMode: AcknowledgementModeEnum;
  public acknowledgementStrategy: AcknowledgementStrategyEnum;
  public maxIncomingRequestCount: number;
  public maxIncomingRequestCheckingInterval: number;
  public isBatch: boolean;
  public maxCount: number;
  public maxTime: number;
  public enableDlqConsumer: boolean;

}

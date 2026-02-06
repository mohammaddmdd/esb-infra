import { AMQueueModel } from "./aMQueue.model";

export class AMQueueViewModel extends AMQueueModel {
  public isEditMode: boolean;
  public messageDeliveryModeText: string;
  public acknowledgementModeText: string;
  public acknowledgementStrategyText: string;
}

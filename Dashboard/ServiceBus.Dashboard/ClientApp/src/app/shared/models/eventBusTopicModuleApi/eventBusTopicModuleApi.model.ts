import { BaseModel } from "../base.Model";
import { AcknowledgementStrategyEnum } from "../enum/acknowledgementStrategy.enum";
import { ProcessStrategyEnum } from "../enum/processStrategy.enum";

export class EventBusTopicModuleApiModel extends BaseModel{
  public Id: string;
  public moduleApiId: number;
  public eventBusTopicId: string;
  public wrapperMediatorId: string;
  public isActive: boolean;
  public moduleId: number;
  public moduleName: string;
  public apiId: number;
  public apiName: string;
  public acknowledgementStrategy: AcknowledgementStrategyEnum;
  public processStrategy: ProcessStrategyEnum;
  public maxConcurrentRequest: number;
  public isBatch: boolean;
  public maxBatchTime: number;
  public maxBatchCount: number;
  public groupId: string;
}

import { HttpMethodTypeEnum } from "./httpMethodType.enum";

export class SubscriptionApiModuleInfoModel {
  public id: number;
  public name?: string | undefined;
  public path?: string | undefined;
  public operationId?: string | undefined;
  public isEnabled: boolean;
  public methodType: HttpMethodTypeEnum;
  public currentPrice: number;

}


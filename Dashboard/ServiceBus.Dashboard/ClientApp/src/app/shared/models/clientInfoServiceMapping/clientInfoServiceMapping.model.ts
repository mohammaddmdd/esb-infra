import { BaseModel } from "../base.Model";

export class ClientInfoServiceMappingModel extends BaseModel{
  public clientInfoServiceMappingId: number;
  public moduleId: number;
  public moduleName: string;
  public apiId: number;
  public apiName: string;
  public esbApiId: string;
  public clientInfoServiceId: string;

}

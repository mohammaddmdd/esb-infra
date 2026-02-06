import { BaseModel } from "../../../base.Model";
import { AppSettingModel } from "../../../appSetting/appSetting.model";

export class ApiAppSettingModel extends BaseModel {

  public appSettingId: string;
  public apiId: string;
  public appSetting: AppSettingModel;

}

import { BaseModel } from "../../../base.Model";
import { ApiCacheItemInputAssembly } from "./apiCacheItemInputAssembly";

export class ApiCacheItemModel extends BaseModel {

  public guid: string;
  public inputSelectorString: string;
  public inputs: Array<ApiCacheItemInputAssembly>;

}

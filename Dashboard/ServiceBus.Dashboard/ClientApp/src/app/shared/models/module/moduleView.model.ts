import { ModuleModel } from "./module.model";

export class ModuleViewModel extends ModuleModel {
  public isEditMode: boolean;
  public moduleTypeText: string;
  public authenticationSchemaText: string;
  public esbConnectionTypeText: string;
}

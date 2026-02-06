import {ModuleState} from "./enums/moduleState";

export class ModuleResult {
  failureType?:number
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: Module[] = []
}

export class Module {
  public id?: number;
  public name?: string;
  public state?: ModuleState = ModuleState.Active;
  public description?: string;
}



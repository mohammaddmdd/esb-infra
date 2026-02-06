import { MethodTypeEnum } from "../../enum/httpmethodtype.enum";
import { BaseModel } from "../../base.Model";


export class ApiCompare extends BaseModel  {
  moduleApiId: number;
  operationId: string;
  oldApi: ApiImport;
  oldApiString: string | undefined;
  newApi: ApiImport;
  newApiString: string | undefined;
  state: number;
  soapItemsChanged: boolean;
  soapTargetNamespace: string;
}

export class ApiImport extends BaseModel  {
  name: string;
  path: string;
  operationId: string;
  soapAction: string;
  method: MethodTypeEnum;
  soapElementReplaces: SoapItemReplace[];
}

export class SoapItemReplace extends BaseModel {
  itemRoute: string;
  replaceName: string;
}

export class ApiCompareSelect extends ApiCompare {
  isSelected: boolean;
  isFound: boolean;
  stateText?: string;
}

import {KeyCell} from "./enums/keyCell";
import {Operator} from "./enums/operator";
import {Api} from "./api";

export class ConditionResult {
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  failureType?: number
  public resultData: Condition[] = []
}

export class Condition {

  public id?: number;
  public role?: number;
  public description: string | null = null;
  public keyValue?: string | null = null;
  public ignoreCase?: boolean | null = null;
  public parentId?: number | null = null;
  public keyCell?: KeyCell | null = null;
  public scenarioId: number | null = null;
  public operator?: Operator | null = null;
  public key?: number | any;
  public isInclusive?: boolean;
}


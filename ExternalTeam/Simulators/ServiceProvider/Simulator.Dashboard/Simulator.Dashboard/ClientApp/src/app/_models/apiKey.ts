export class ApiKey {
  public id?: number;
  public value?: string;
  public areaId?: number;
  public areaName?: string;
}

export class ApiKeyResult {
  public rsCode?: number
  public message?: string
  public isSuccess: boolean
  public resultData: ApiKey[] = []
}




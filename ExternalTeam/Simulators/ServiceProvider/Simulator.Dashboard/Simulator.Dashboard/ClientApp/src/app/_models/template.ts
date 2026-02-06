export class TemplateResult {
  failureType?: number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData: Template[] = []
}
export class TemplateRes {
  failureType?: number
  public rsCode?: number
  public message?: string
  public isSuccess?: boolean
  public resultData: Template
}
export class Template {
  public id: number = 0;
  public kind: TemplateKind;
  public name : string;
  public content ?: string;
  public userId?: number;
  public areaId: number;
}

export enum TemplateKind {
  Normal,
  Harim
}

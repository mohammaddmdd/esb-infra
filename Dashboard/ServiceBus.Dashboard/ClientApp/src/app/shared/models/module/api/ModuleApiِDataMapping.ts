export class ModuleApiDataMapping {
  public id: string;
  public mappingArea: string;
  public contentType: string;
  public headers: ModuleApiDataMappingHeader[] = [];
  public encodeParams: ModuleApiDataMappingHeader[] = [];
  public content: string;
  public httpStatusCode: number;
  public moduleApiStepId: string;
  public moduleApiStepName: string;
  public moduleApiStepServiceAddress: string;

  public tempParam: string;

  constructor(id: string = "", mappingArea: string = "", contentType: string = "", headers: ModuleApiDataMappingHeader[] = [], content: string = "", httpStatusCode: number = null, moduleApiStepId: string = "", moduleApiStepServiceAddress: string = "", moduleApiStepName = "", encodeParams: ModuleApiDataMappingHeader[] = []) {
    this.id = id;
    this.mappingArea = mappingArea;
    this.contentType = contentType;
    this.headers = headers;
    this.content = content;
    this.httpStatusCode = httpStatusCode;
    this.moduleApiStepId = moduleApiStepId;
    this.moduleApiStepServiceAddress = moduleApiStepServiceAddress;
    this.moduleApiStepName = moduleApiStepName;
    this.encodeParams = encodeParams;
  }
}

export class ModuleApiDataMappingHeader {
  public key: string;
  public value: string;
}

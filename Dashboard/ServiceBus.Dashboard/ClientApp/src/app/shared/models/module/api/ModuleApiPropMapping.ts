export class ModuleApiPropMapping {
  public id: string;
  public valuePlace: string;
  public propName: string;
  public propValuePaths: string;
  public contentType: string;
  public moduleApiStepId: string;
  public moduleApiStepName: string;

  constructor(id: string = "", valuePlace: string = "", propName: string = "", propValuePaths: string = "", contentType: string = "", moduleApiStepId: string = "", moduleApiStepName: string = "",) {
    this.id = id;
    this.valuePlace = valuePlace;
    this.propName = propName;
    this.propValuePaths = propValuePaths;
    this.contentType = contentType;
    this.moduleApiStepId = moduleApiStepId;
    this.moduleApiStepName = moduleApiStepName;
  }
}

export class ModuleApiPropMappingForTest {
  public moduleApiPropMapping: ModuleApiPropMapping;
  public InputData: string;
}
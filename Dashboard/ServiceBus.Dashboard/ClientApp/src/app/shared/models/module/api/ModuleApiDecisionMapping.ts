export class ModuleApiDecisionMapping {
    public id: string;
    public index: number;
    public parameter: string;
    public paramType: string;
    public condition: string;
    public value: string;
    public gotoIndex: number;
    public kind: string;
    public response: string;
    public contentType: string;
    public httpStatusCode: number;
    public moduleApiStepName: string;
    public moduleApiStepId: string;

    public tempParam: string;

    constructor(id: string = "", index: number = null, parameter: string = "", paramType: string = "", condition: string = "", value: string = "", gotoIndex: number = null, kind: string = "", response: string = "", contentType: string = "", httpStatusCode: number = null, moduleApiStepName: string = "", moduleApiStepId: string = "") {
        this.id = id;
        this.index = index;
        this.parameter = parameter;
        this.paramType = paramType;
        this.condition = condition;
        this.value = value;
        this.gotoIndex = gotoIndex;
        this.kind = kind;
        this.response = response;
        this.contentType = contentType;
        this.httpStatusCode = httpStatusCode;
        this.moduleApiStepName = moduleApiStepName;
        this.moduleApiStepId = moduleApiStepId;
    }
}
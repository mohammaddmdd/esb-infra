import { EnumModel } from "../enum.model";

export class StepRunningEnum {
    static Sync: number = 0;
    static Async: number = 1;

    static getMethodTypeList() {
        let list: EnumModel[] = [];
        list.push(new EnumModel(this.Sync, "Sync"));
        list.push(new EnumModel(this.Async, "Async"));
        return list;
    }
}


export class MediatorStepEnum {
    static Standard: number = 0;
    static SelfCallEsb: number = 1;
    static AutoServicePropMapping: number = 2;
    static AutoServiceDataMapping: number = 3;
    static AutoServiceDecision: number = 4;

    static getMethodTypeList() {
        let list: EnumModel[] = [];
        list.push(new EnumModel(this.Standard, "Standard"));
        list.push(new EnumModel(this.SelfCallEsb, "SelfCallEsb"));
        list.push(new EnumModel(this.AutoServicePropMapping, "AutoServicePropMapping"));
        list.push(new EnumModel(this.AutoServiceDataMapping, "AutoServiceDataMapping"));
        list.push(new EnumModel(this.AutoServiceDecision, "AutoServiceDecision"));
        return list;
    }
}

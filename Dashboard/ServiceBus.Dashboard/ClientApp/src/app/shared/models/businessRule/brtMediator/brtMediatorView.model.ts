import { MediatorModel } from "../../mediator/mediator.model";
import { BrtMediatorModel } from "./brtMediatorModel";

export class BrtMediatorViewModel extends BrtMediatorModel {
  public mediator: MediatorModel;
  public isEditMode: boolean;
  public stepZoneTypeText: string;
  public stepAddressNameText: string;
}



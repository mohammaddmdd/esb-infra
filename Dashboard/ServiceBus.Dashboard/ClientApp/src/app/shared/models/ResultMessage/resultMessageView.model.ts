import { EntityStatusEnum} from "../enum/entityStatus.enum";
import { ResultMessageModel } from "./resultMessage.model";

export class ResultMessageViewModel extends ResultMessageModel {
  public entityStatus: EntityStatusEnum;
  public isEditMode: boolean;

  constructor() {
    super();
    this.entityStatus = EntityStatusEnum.Unchange;
    this.isEditMode = false;
  }
}

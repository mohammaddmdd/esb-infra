import { SoapItemReplace } from "./apiCompareResponse";
import { EntityStatusEnum } from "../../enum/entityStatus.enum";

export class SoapModuleApiReplaceItemsWithState extends SoapItemReplace {

  public EntityStatus: EntityStatusEnum;
  public isEditMode: boolean;

  constructor() {
    super();
    this.EntityStatus = EntityStatusEnum.Unchange;
  }
}

import { getUniqueId } from "../common/utility";

export class BaseModel {
  public id: number;
  public guid: string;
  public rowNumber: number;
  public uniqueRowId: string;
  constructor() {
    this.uniqueRowId = getUniqueId();
  }
}

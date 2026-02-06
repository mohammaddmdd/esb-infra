import { BaseModel } from "../base.Model";

export class ClientBusinessRuleAccessModel extends BaseModel{
  public Id: string;
  public parentId: number;
  public childId: number;
  public canCreate: boolean;
  public canRead: boolean;
  public canUpdate: boolean;
  public canUpdateMetaData: boolean;
  public canDelete: boolean;

}

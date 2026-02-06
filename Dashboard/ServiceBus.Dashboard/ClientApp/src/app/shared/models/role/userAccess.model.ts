import { ActionModel } from "./action.model";

export class UserAccess{
  public isAdmin: boolean;
  public actions: ActionModel[];
  public isAccessToConfigOperation: boolean;
}

import { StaticHeaderModel } from "./staticHeader.model";
import { TransformHeaderModel } from "./transformHeader.model";
import { SystemHeaderModel } from "./systemHeader.model";
import { HeaderIds } from "./HeaderId.model";

export class HeaderModel {
  public static: StaticHeaderModel[];
  public transform: TransformHeaderModel[];
  public system: SystemHeaderModel[];
  public ids: HeaderIds;
}

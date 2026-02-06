import { Pipe, PipeTransform } from "@angular/core";
import { EntityStatusEnum } from "../models/enum/entityStatus.enum";

@Pipe({
  name: 'hideDeletedItems',
  pure: false
})
export class HideDeletedItemsPipe implements PipeTransform {

  transform(list: any[]) {

    if (list && list.length > 0) {
      let result = [];
      for (let i = 0; i < list.length; i++) {
        if (list[i].EntityStatus) {
          if (list[i].EntityStatus != EntityStatusEnum.Delete)
            result.push(list[i]);
        }
        else if (list[i].entityStatus) {
          if (list[i].entityStatus != EntityStatusEnum.Delete)
            result.push(list[i]);
        }
      }
      return result;
    }
    else
      return list;
  }
}

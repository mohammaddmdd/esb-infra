import { PipeTransform, Pipe } from "@angular/core";
import { isNullOrUndefined } from "../common/utility";

@Pipe({
  name: 'textDiplay'
})
export class TextDisplay implements PipeTransform {

  transform(value: string, maxLegth?: number) {

    if (isNullOrUndefined(value))
      return value;

    if (maxLegth != null && value.length > maxLegth)
        return value.substring(0, maxLegth) + '.....';

    return value;
  }
}

import { PipeTransform, Pipe } from "@angular/core";
import { isNullOrUndefined } from "../common/utility";

@Pipe({
  name: 'passwordDisplay'
})
export class PasswordDisplay implements PipeTransform {

  transform(value: string) {

    if (isNullOrUndefined(value))
          return value;
      var dots = ".";
      let result = dots.repeat(value.length);
    return result
  }
}

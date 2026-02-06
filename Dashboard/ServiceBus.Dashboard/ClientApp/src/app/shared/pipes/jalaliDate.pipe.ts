import { Pipe, PipeTransform } from "@angular/core";
import * as moment from 'jalali-moment';

@Pipe({
  name: 'jalali'
})
export class JalaliPipe implements PipeTransform {
  transform(value: any, time?: any): any {
    let MomentDate = moment(value);
    let val = MomentDate.locale('fa').format("YYYY/MM/DD");
    if (time != null)
      val = MomentDate.locale('fa').format(time);
    return val;
  }
}

import { EnumModel } from "../enum.model";
import { isNullOrUndefined } from "../../common/utility";
import { QueueExecutorZoneManagement } from "../../../ESB/Components/queueExecutorZone/queueExecutorZone.management";
import { async } from "@angular/core/testing";
import { promise } from "protractor";
import { resolve } from "url";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable()
export class ZoneTypeEnum {
  static Dmz: number = 0;
  static HttpRequestTrust: number = 1;
  zoneList: string[] = [];
  constructor(private queueExecutorZoneManagement: QueueExecutorZoneManagement) {
    
  }

  public init(callback: () => void) {
    this.queueExecutorZoneManagement.getExecutorZones().subscribe(data => {
      this.zoneList = data.map(m => m.queueName);
      if (callback)
        callback();
    });
  }

  getZoneTypeList() {
    return this.zoneList;

    // return new Promise(function (resolve, reject) {
    //   this.queueExecutorZoneManagement.getExecutorZones()
    //   .subscribe(data => {
    //     list = data.map(m => new EnumModel(m.id, m.queueName))
    //     resolve(list);
    //   })
    // });

    // list.push(new EnumModel(this.Dmz, "ناامن"));
    // list.push(new EnumModel(this.HttpRequestTrust, "امن"));
  }

  getZoneTypeById(zone: string) {
    let list: string[] = this.zoneList;

    let resultEnumModel: string = "";
    if (list) {
      for (let item of list) {
        if (item == zone) {
          resultEnumModel = item;
          break;
        }
      }
      return resultEnumModel;
    }
  }

  getZoneNameById(zone: string) {
    let item = this.getZoneTypeById(zone);
    if (isNullOrUndefined(item))
      return '';
    return item;
  }
}


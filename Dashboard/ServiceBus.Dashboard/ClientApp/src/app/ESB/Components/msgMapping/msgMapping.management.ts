import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { MsgMappingService} from "./msgMapping.service";
import { MsgMappingModel } from "../../../shared/models/msgMapping/msgMapping.model";

@Injectable()
export class MsgMappingManagement {

  constructor(private msgMappingService: MsgMappingService) {
  }

  public getMsgMappingList(): Observable<MsgMappingModel[]> {
    return this.msgMappingService.getMsgMappingList().map((data) => {
      let list: MsgMappingModel[] = data;
      return list;
    });
  }

  public insertMsgMapping(msgMapping: MsgMappingModel): Observable<any> {
    return this.msgMappingService.insertMsgMapping(msgMapping).map((data) => {
      return data;
    });
  }

  public deleteMsgMapping(msgMapping: MsgMappingModel): Observable<any> {
    return this.msgMappingService.deleteMsgMapping(msgMapping).map((data) => { return data; });
  }

  public fillMsgMappingOnRedis(): Observable<any> {
    return this.msgMappingService.fillMsgMappingOnRedis().map((data) => { return data; });
  }
}

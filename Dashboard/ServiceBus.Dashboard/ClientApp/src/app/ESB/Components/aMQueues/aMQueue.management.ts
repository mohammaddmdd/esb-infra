import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";
import { sortByIdDescending, generateRowNumber} from "../../../shared/common/utility";
import { AMQueueService } from "./aMQueue.service";
import { AMQueueViewModel } from "../../../shared/models/aMQueue/aMQueueView.model";
import { AddOrUpdateAMQueueModel } from "../../../shared/models/aMQueue/addOrUpdateAMQueue.model";
import { AMQueueModel } from "../../../shared/models/aMQueue/aMQueue.model";

@Injectable()
export class AMQueueManagment {

  constructor(private aMQueueService: AMQueueService) {
  }

  public getAMQueueList(): Observable<AMQueueViewModel[]> {
    return this.aMQueueService.getAMQueueList().map((data) => {
      let list: AMQueueViewModel[] = data;
      if (list) {
        sortByIdDescending(list);
        list.forEach(item => { this.castAMQueueModelToAMQueueViewModel(item); });
        generateRowNumber(list);
      }
      return list;
    });
  }


  public insertAMQueue(aMQueueView: AMQueueViewModel): Observable<AMQueueViewModel> {
    let addAMQueueModel: AddOrUpdateAMQueueModel = aMQueueView;
    return this.aMQueueService.insertAMQueue(addAMQueueModel).map((data) => {
      let item: AMQueueViewModel = this.castAMQueueModelToAMQueueViewModel(data);
      return item;
    });
  }

  public updateAMQueue(aMQueueView: AMQueueViewModel): Observable<AMQueueViewModel> {
    let updateAMQueue: AMQueueModel = aMQueueView;
    return this.aMQueueService.updateAMQueue(updateAMQueue).map((data) => {
      let item: AMQueueViewModel = this.castAMQueueModelToAMQueueViewModel(data);
      return item;
    });
  }

  public deleteAMQueue(id: string): Observable<any> {
    return this.aMQueueService.deleteAMQueue(id).map((data) => { return true; });
  }

  private castAMQueueModelToAMQueueViewModel(AMQueueModel) {
    let item: AMQueueViewModel = AMQueueModel;
    return item;
  }

}

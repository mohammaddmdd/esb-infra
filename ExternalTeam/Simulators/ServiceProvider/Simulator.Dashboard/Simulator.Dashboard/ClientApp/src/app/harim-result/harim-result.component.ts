import {Component, Input, OnInit} from '@angular/core';
import {HarimSignEncResult} from "../_models/harim-sign-enc-result";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {HarimResult} from "../_models/harim-response";
import {GlobalService} from "../_services/global-service";

@Component({
  selector: 'app-harim-result',
  templateUrl: './harim-result.component.html',
  styleUrls: ['./harim-result.component.css']
})
export class HarimResultComponent implements OnInit {

  constructor(public activeModal: NgbActiveModal, private globalService: GlobalService<HarimResult>) {
  }

  @Input() public harimResult: HarimSignEncResult;
  @Input() public inputData: any;
  data: string;

  ngOnInit(): void {
  }

  isShowBeautify = false;

  onBeautify() {
    this.isShowBeautify = true;
    let body = <any>this.harimResult.body;
    this.beautifyString(body);
  }

  beautifyString(body: any) {
    try {
      this.data = JSON.parse(body);
    } catch (e) {
      this.data = 'JSON Data is not valid';
      console.log(e);
    }
  }

  onDownload() {
    this.globalService.post<void>("Harim/DownloadHarimRequest", JSON.stringify(this.harimResult.postmanData), 'blob' as 'json').subscribe((data: any) => {
      this.downloadFile(data);
    }, err => {
      //  this.error();
    });
  }

  downloadFile(data: any) {
    let postmanName = "Harim";
    let blob: Blob = new Blob([data], {type: 'application/json'});
    let objectUrl: string = URL.createObjectURL(blob);
    let a: HTMLAnchorElement = document.createElement('a') as HTMLAnchorElement;
    a.href = objectUrl;
    a.download = `${postmanName}.postman_collection.json`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(objectUrl);
  }
}

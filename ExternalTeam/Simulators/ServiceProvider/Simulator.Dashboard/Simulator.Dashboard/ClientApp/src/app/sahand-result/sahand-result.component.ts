import {Component, Input, OnInit} from '@angular/core';
import {SahandSignEncResult} from "../_models/sahand-sign-enc-result";
import {NgbActiveModal} from "@ng-bootstrap/ng-bootstrap";
import {SahandResult} from "../_models/sahand-response";
import {GlobalService} from "../_services/global-service";

@Component({
  selector: 'app-sahand-result',
  templateUrl: './sahand-result.component.html',
  styleUrls: ['./sahand-result.component.css']
})
export class SahandResultComponent implements OnInit {

  constructor(public activeModal: NgbActiveModal, private globalService: GlobalService<SahandResult>) {
  }

  @Input() public sahandResult: SahandSignEncResult;
  @Input() public inputData: any;
  data: string;

  ngOnInit(): void {
  }

  isShowBeautify = false;

  onBeautify() {
    this.isShowBeautify = true;
    let body = <any>this.sahandResult.body;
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
    this.globalService.post<void>("Sahand/DownloadSahandRequest", JSON.stringify(this.sahandResult.postmanData), 'blob' as 'json').subscribe((data: any) => {
      this.downloadFile(data);
    }, err => {
      //  this.error();
    });
  }

  downloadFile(data: any) {
    let postmanName = "Sahand";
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

import {Component, OnInit} from '@angular/core';
import {AppSettings} from "../shared/appsettings";
import {GlobalService} from "../_services/global-service";
import {ActivatedRoute} from "@angular/router";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {AppSettingsService} from "../_services/appSettings.service";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {HarimFormData, HarimFormInputData, HarimRequest, InputData} from "../_models/harim";
import {HarimResult} from "../_models/harim-response";
import {HarimResultComponent} from "../harim-result/harim-result.component";

@Component({
  selector: 'app-harim',
  templateUrl: './harim.component.html',
  styleUrls: ['./harim.component.css']
})
export class HarimComponent implements OnInit {
  constructor(private globalService: GlobalService<HarimResult>,
              private route: ActivatedRoute,
              private modalService: NgbModal,
              private appSettingsService: AppSettingsService) {

  }

  settings: AppSettings;
  isPlainText: boolean = true;
  harimPublicPemValue = "";
  harimUsernamePlaceHolder = "";
  harimSharedSecretPlaceHolder = "";
  harimHostNamePlaceHolder = "";
  harimPrivateKeyXmlValue: string = "";
  harimURLValue: string = "";

  ngOnInit(): void {
    this.appSettingsService.getSettings().subscribe(settings => this.settings = settings, () => null, () => {
      this.harimUsernamePlaceHolder = this.settings.harimUserName;
      this.harimSharedSecretPlaceHolder = this.settings.harimSharedSecret;
      this.harimHostNamePlaceHolder = this.settings.harimHostName;
      this.harimPublicPemValue = this.settings.harimPublicPem;
      this.harimPrivateKeyXmlValue = this.settings.HarimExternalTestPrivateKeyXml;
      this.harimURLValue = this.settings.harimUrl;
    });
  }

  public requestHarimForm: FormGroup = new FormGroup({
    harimPublicPem: new FormControl('', Validators.required),
    privateKeyXml: new FormControl('', Validators.required),
    sharedSecret: new FormControl('', Validators.required),
    harimUsername: new FormControl('', Validators.required),
    hostName: new FormControl('', Validators.required),
    harimUrl: new FormControl('', Validators.required),
    inputData: new FormControl('', this.isPlainText ? Validators.required : null),
    trace: new FormControl(''),
    cardNumber: new FormControl(''),
    amount: new FormControl(''),
    acquire: new FormControl(''),
    terminalTypeCode: new FormControl(''),
    mcc: new FormControl(''),
    cardAcceptorId: new FormControl(''),
    cardAcceptorName: new FormControl(''),
    cardAcceptorUrl: new FormControl(''),
    cardAcceptorEmail: new FormControl(''),
    cardAcceptorTel: new FormControl(''),
    action: new FormControl(''),
    acceptorTerminalId: new FormControl(''),
    otpRequesterId: new FormControl(''),
    payeeCard: new FormControl(''),

  });

  clearForm() {
    this.requestHarimForm.reset();
  }

  createRq(): void {
    if (this.requestHarimForm.value.inputData == "" || this.requestHarimForm.value.inputData == null) {
      let form = <HarimFormData>this.requestHarimForm.value;
      this.generateHarimRequest(this.mapHarimData(form));
    } else {
      let form = <HarimFormInputData>this.requestHarimForm.value;
      this.generateHarimRequest(this.mapHarimInputData((form)));
    }
  }

  mapHarimData(form: HarimFormData) {
    let rq: HarimRequest = new HarimRequest;
    let inputData: InputData = new InputData;
    rq.harimUsername = form.harimUsername;
    rq.hostName = form.hostName;
    rq.privateKeyXml = form.privateKeyXml;
    rq.harimPublicPem = form.harimPublicPem;
    rq.sharedSecret = form.sharedSecret;
    rq.harimUrl = form.harimUrl;
    inputData.cardAcceptorId = form.cardAcceptorId;
    inputData.amount = form.amount;
    inputData.cardAcceptorEmail = form.cardAcceptorEmail;
    inputData.acquire = form.acquire;
    inputData.cardAcceptorTel = form.cardAcceptorTel;
    inputData.cardAcceptorName = form.cardAcceptorName;
    inputData.cardAcceptorUrl = form.cardAcceptorUrl;
    inputData.cardNumber = form.cardNumber;
    inputData.mcc = form.mcc;
    inputData.terminalTypeCode = form.terminalTypeCode;
    inputData.trace = form.trace;
    inputData.action = form.action;
    inputData.acceptorTerminalId = form.action;
    inputData.otpRequesterId = form.action;
    inputData.payeeCard = form.action;
    rq.inputData = JSON.stringify(inputData);
    return rq;
  }

  mapHarimInputData(form: HarimFormInputData) {
    let rq: HarimFormInputData = new HarimFormInputData;
    rq.harimUsername = form.harimUsername;
    rq.hostName = form.hostName;
    rq.privateKeyXml = form.privateKeyXml;
    rq.harimPublicPem = form.harimPublicPem;
    rq.sharedSecret = form.sharedSecret;
    rq.harimUrl = form.harimUrl;
    rq.inputData = form.inputData;
    return rq;
  }

  private generateHarimRequest(inputData: any) {
    this.globalService.post<void>("Harim/CreateHarimRequest", inputData).subscribe((data: any) => {
      const modalRef = this.modalService.open(HarimResultComponent);
      modalRef.componentInstance.harimResult = <HarimResult>data;
      modalRef.componentInstance.inputData = inputData;


    }, err => {
      //  this.error();
    });
  }

  changeRadioBtn(isPlain: boolean) {
    this.isPlainText = isPlain;
  }

  harimTxtPlaceHolder = "{\"trace\":\"12345678\",\"CardNumber\":\"5022291200003612\",\"amount\":\"0\",\"acquire\":\"502229\",\"terminalTypeCode\":\"59\",\"prCode\":\"31\",\"mcc\":\"32\",\"cardAcceptorId\":\"21234\",\"cardAcceptorName\":null,\"cardAcceptorUrl\":\"https://www.bpi.ir\",\"cardAcceptorEmail\":\"info@bpi.ir\",\"cardAcceptorTel\":\"3242352\",\"acceptorTerminalId\":\"12345678\",\"otpRequesterId\":\"502229\"}";
}

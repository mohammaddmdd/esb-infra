import {Component, OnInit} from '@angular/core';
import {AppSettings} from "../shared/appsettings";
import {GlobalService} from "../_services/global-service";
import {ActivatedRoute} from "@angular/router";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {AppSettingsService} from "../_services/appSettings.service";
import {FormControl, FormGroup, Validators} from "@angular/forms";
import { InputData} from "../_models/harim";
import {HarimResult} from "../_models/harim-response";
import {SahandResultComponent} from "../sahand-result/sahand-result.component";
import {SahandFormData, SahandFormInputData, SahandRequest} from "../_models/sahand";
import {SahandResult} from "../_models/sahand-response";

@Component({
  selector: 'app-sahand',
  templateUrl: './sahand.component.html',
  styleUrls: ['./sahand.component.css']
})
export class SahandComponent implements OnInit {
  constructor(private globalService: GlobalService<SahandResult>,
              private route: ActivatedRoute,
              private modalService: NgbModal,
              private appSettingsService: AppSettingsService) {

  }

  settings: AppSettings;
  isPlainText: boolean = true;
  sahandPublicPemValue = "";
  sahandUsernamePlaceHolder = "";
  sahandSharedSecretPlaceHolder = "";
  sahandHostNamePlaceHolder = "";
  sahandPrivateKeyXmlValue: string = "";
  sahandURLValue: string = "";

  ngOnInit(): void {
    this.appSettingsService.getSettings().subscribe(settings => this.settings = settings, () => null, () => {
      this.sahandUsernamePlaceHolder = this.settings.sahandUserName;
      this.sahandSharedSecretPlaceHolder = this.settings.sahandSharedSecret;
      this.sahandHostNamePlaceHolder = this.settings.sahandHostName;
      this.sahandPublicPemValue = this.settings.sahandPublicPem;
      this.sahandPrivateKeyXmlValue = this.settings.sahandExternalTestPrivateKeyXml;
      this.sahandURLValue = this.settings.sahandUrl;
    });
  }

  public requestSahandForm: FormGroup = new FormGroup({
    sahandPublicPem: new FormControl('', Validators.required),
    privateKeyXml: new FormControl('', Validators.required),
    sharedSecret: new FormControl('', Validators.required),
    sahandUsername: new FormControl('', Validators.required),
    hostName: new FormControl('', Validators.required),
    sahandUrl: new FormControl('', Validators.required),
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
    this.requestSahandForm.reset();
  }

  createRq(): void {
    if (this.requestSahandForm.value.inputData == "" || this.requestSahandForm.value.inputData == null) {
      let form = <SahandFormData>this.requestSahandForm.value;
      this.generateSahandRequest(this.mapSahandData(form));
    } else {
      let form = <SahandFormInputData>this.requestSahandForm.value;
      this.generateSahandRequest(this.mapSahandInputData((form)));
    }
  }

  mapSahandData(form: SahandFormData) {
    let rq: SahandRequest = new SahandRequest;
    let inputData: InputData = new InputData;
    rq.sahandUsername = form.sahandUsername;
    rq.hostName = form.hostName;
    rq.privateKeyXml = form.privateKeyXml;
    rq.sahandPublicPem = form.sahandPublicPem;
    rq.sharedSecret = form.sharedSecret;
    rq.sahandUrl = form.sahandUrl;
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

  mapSahandInputData(form: SahandFormInputData) {
    let rq: SahandFormInputData = new SahandFormInputData;
    rq.sahandUsername = form.sahandUsername;
    rq.hostName = form.hostName;
    rq.privateKeyXml = form.privateKeyXml;
    rq.sahandPublicPem = form.sahandPublicPem;
    rq.sharedSecret = form.sharedSecret;
    rq.sahandUrl = form.sahandUrl;
    rq.inputData = form.inputData;
    return rq;
  }

  private generateSahandRequest(inputData: any) {
    this.globalService.post<void>("Sahand/CreateRequest", inputData).subscribe((data: any) => {
      const modalRef = this.modalService.open(SahandResultComponent);
      modalRef.componentInstance.sahandResult = <HarimResult>data;
      modalRef.componentInstance.inputData = inputData;


    }, err => {
      //  this.error();
    });
  }

  changeRadioBtn(isPlain: boolean) {
    this.isPlainText = isPlain;
  }

  sahandTxtPlaceHolder = "{\"trace\":\"12345678\",\"CardNumber\":\"5022291200003612\",\"amount\":\"0\",\"acquire\":\"502229\",\"terminalTypeCode\":\"59\",\"prCode\":\"31\",\"mcc\":\"32\",\"cardAcceptorId\":\"21234\",\"cardAcceptorName\":null,\"cardAcceptorUrl\":\"https://www.bpi.ir\",\"cardAcceptorEmail\":\"info@bpi.ir\",\"cardAcceptorTel\":\"3242352\",\"acceptorTerminalId\":\"12345678\",\"otpRequesterId\":\"502229\"}";
}

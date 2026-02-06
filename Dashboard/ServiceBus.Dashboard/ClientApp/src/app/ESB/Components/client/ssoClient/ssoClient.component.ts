import { Component, OnInit, OnDestroy } from "@angular/core";
import { Router, ActivatedRoute, Params } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { CustomerManagment } from "../../customer/customer.management";
import { ClientManagment } from "../client.management";
import { ClipboardService } from "ngx-clipboard";
import { BaseComponent } from "../../../../shared/base.component";
import { LanguageManagerService } from "../../../../shared/services/languageManager.service";
import { NgForm } from "@angular/forms";
import { ProblemDetail } from "../../../../shared/models/problemDetail.model";
import { handleException } from "../../../../shared/common/utility";

@Component({
  selector: 'app-ssoClient',
  host: { '(window:keydown)': 'hotkeys($event)' },
  templateUrl: './ssoClient.component.html'
})

export class SSOClientComponent extends BaseComponent implements OnInit, OnDestroy {
  public componentName: string = "SSOClient";

  public ssoClientId: string = '';
  public ssoClientName: string = ''
  public clientId: string = '';
  public clientName: string = ''
  public problemDetailEditClient: ProblemDetail;

  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private customerManager: CustomerManagment, private clientManager: ClientManagment, private router: Router,
    private route: ActivatedRoute, private _clipboardService: ClipboardService, private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.ssoClientId = params['clientid'];
      this.ssoClientName = params['clientname'];
    });
    this.clientId = sessionStorage.getItem("clientId");
    this.clientName = sessionStorage.getItem("clientName");
  }


  ngOnDestroy(): void {
    //this.customerRouteSubscription.unsubscribe();
  }


  onAddClient() {
    let clientId = parseInt(this.clientId);
    this.clientManager.getClient(clientId)
      .subscribe(
        (response) => {
          let clientModel = response;
          clientModel.ssoClientId = this.ssoClientId;
          this.clientManager.saveClient(clientId, clientModel)
            .subscribe(
              (response2) => {
                super.getToastr().success("عملیات ویرایش کلاینت با موفقیت انجام شد.", "");
                super.setIsLoading(false);
                this.router.navigate(['/clients']);
              },
              (error) => {
                this.problemDetailEditClient = handleException(error, super.getToastr());
                if (this.problemDetailEditClient == null)
                  super.setIsLoading(false);
              });
        },
        (error) => {
          this.problemDetailEditClient = handleException(error, super.getToastr());
          if (this.problemDetailEditClient == null)
            super.setIsLoading(false);
        });

    //this.router.navigate(['/clients']);

  }

  onCancel() {
    this.router.navigate(['/clients']);
  }
}

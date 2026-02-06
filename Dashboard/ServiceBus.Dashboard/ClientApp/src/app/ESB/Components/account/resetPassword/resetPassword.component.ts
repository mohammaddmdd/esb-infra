import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { ProblemDetail } from '../../../../shared/models/problemDetail.model';
import { validateForm, handleException } from '../../../../shared/common/utility';
import { BaseComponent } from '../../../../shared/base.component';
import { resetPasswordModel } from '../../../../shared/models/account/resetPassword.model';
import { AccountService } from '../account.service';
import { ToastrService } from 'ngx-toastr';
import { LanguageManagerService } from '../../../../shared/services/languageManager.service';
import { PasswordModel } from '../../../../shared/models/account/password.model';

@Component({
  selector: 'app-resetPassword',
  templateUrl: './resetPassword.component.html',
})
export class ResetPasswordComponent extends BaseComponent implements OnInit {
  public componentName: string = "ResetPassword";
  public problemDetail: ProblemDetail;
  public resetPasswordModel: resetPasswordModel = new resetPasswordModel();
  fromResetCode: boolean;

  constructor(
    private accountService: AccountService,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
    this.fromResetCode = (sessionStorage.getItem('fromResetCode') == true.toString());

  }

  ngOnInit() {
  }

  onResetPasswordSubmit(form: NgForm) {
    this.problemDetail = null;
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      super.setIsLoading(true);
      if (!this.fromResetCode) {
        this.accountService.resetPass(this.resetPasswordModel)
          .subscribe(
            (response) => {
              this.resetPasswordModel.oldPass = "";
              this.resetPasswordModel.newPass = "";
              this.resetPasswordModel.confirmPass = "";
              super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
            },
            (error) => {
              this.problemDetail = handleException(error, super.getToastr());
              super.setIsLoading(false);
            }
          );
      }
      else {
        if (this.resetPasswordModel.newPass != this.resetPasswordModel.confirmPass) {
          super.getToastr().error("دو رمز وارد شده یکسان نیستند .")
          super.setIsLoading(false);
          return;
        }

        let passwordModel = new PasswordModel();
        passwordModel.password = this.resetPasswordModel.newPass;

        this.accountService.setPassword(passwordModel)
          .subscribe(
            (response) => {
              this.resetPasswordModel.oldPass = "";
              this.resetPasswordModel.newPass = "";
              this.resetPasswordModel.confirmPass = "";
              super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
            },
            (error) => {
              this.problemDetail = handleException(error, super.getToastr());
              super.setIsLoading(false);
            }
          );

      }
    }
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

}

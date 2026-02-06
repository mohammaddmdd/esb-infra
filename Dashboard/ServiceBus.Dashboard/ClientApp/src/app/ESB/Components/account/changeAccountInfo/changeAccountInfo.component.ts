import { Component, OnInit } from '@angular/core';
import { UpdateAccountModel } from '../../../../shared/models/account/updateAccount.model';
import { NgForm } from '@angular/forms';
import { ProblemDetail } from '../../../../shared/models/problemDetail.model';
import { validateForm, handleException } from '../../../../shared/common/utility';
import { BaseComponent } from '../../../../shared/base.component';
import { AccountService } from '../account.service';
import { AccountModel } from '../../../../shared/models/account/account.model';
import { ToastrService } from 'ngx-toastr';
import { LanguageManagerService } from '../../../../shared/services/languageManager.service';
import { UpdateCurrentAccountModel } from '../../../../shared/models/account/updateCurrentAccount.model';

@Component({
  selector: 'app-changeAccountInfo',
  templateUrl: './changeAccountInfo.component.html'
})
export class ChangeAccountInfoComponent extends BaseComponent implements OnInit {
  public componentName: string = "ChangeAccountInfo";

  public accountModel: AccountModel = new AccountModel();
  public updateCurrentAccountModel: UpdateCurrentAccountModel = new UpdateCurrentAccountModel();
  public problemDetail: ProblemDetail;

  constructor(
    private accountService: AccountService,
    private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }

  ngOnInit() {
    this.getCurrentAccount();
  }

  onAccountSubmit(form: NgForm) {
    this.problemDetail = null;
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      super.setIsLoading(true);
      this.updateCurrentAccountModel.userName = this.accountModel.userName;
      this.updateCurrentAccountModel.email = this.accountModel.email;
      this.accountService.updateCurrentAccount(this.updateCurrentAccountModel)
        .subscribe(
          (response) => {
            this.getCurrentAccount();
            super.getToastr().success(this.getLanguageManager().GetInfo_OperationWasSuccess(), "");
          },
          (error) => {
            this.problemDetail = handleException(error, super.getToastr());
            super.setIsLoading(false);
          }
        );
    }
  }

  public getIsComponentDirty(): boolean {
    return false;
  }

  getCurrentAccount(): void {
    super.setIsLoading(true);
    this.accountService.getCurrentAccount().subscribe(
      (response) => {
        if (response) {
          this.accountModel = response;
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }
}

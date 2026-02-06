import { TranslateService } from "@ngx-translate/core";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs/Observable";

@Injectable()
export class LanguageManagerService {
  private pageTitle_UserManagement: string;
  private pageTitle_ChangeOfUserInformation: string;
  private pageTitle_ResetPassword: string;
  private mainTitle: string;
  private direction: string;
  private search: string;
  private back: string;
  private info_EditCustomerSucceed: string;
  private info_OperationWasSuccess: string;
  private info_CustomerRegisterationWasSuccess: string;
  private info_DeleteCustomerConfirmMessage: string;
  private info_NoRecordFoundMessage: string;
  private pageTitle_CustomerList: string;
  private name: string;
  private isActive: string;
  private registerCustomer: string;
  private registerDate: string;
  private row: string;
  private cancel: string;
  private edit: string;
  private deleteText: string;
  private confirm: string;
  private client: string;
  private previous: string;
  private next: string;
  private error_ThereIsARecordInEditMode: string;

  constructor(private translate: TranslateService) {
    this.setDefaultLang();
  }

  public isFaLanguage() {
    if (this.translate.currentLang)
      return this.translate.currentLang.toLocaleLowerCase() === 'fa';
    else
      this.setDefaultLang();
  }

  public GetMainTitleText(): string {
    this.getValue('mainTitle').subscribe((val) => { this.mainTitle = val; });
    return this.mainTitle;
  }

  public GetDirectionText(): string {
    this.getValue('direction').subscribe((val) => { this.direction = val; });
    return this.mainTitle;
  }

  public GetSearchText(): string {
    this.getValue('search').subscribe((val) => { this.search = val; });
    return this.search;
  }

  public GetBackText(): string {
    this.getValue('back').subscribe((val) => { this.back = val; });
    return this.back;
  }

  public GetInfo_EditCustomerSucceed(): string {
    this.getValue('info_EditCustomerSucceed').subscribe((val) => { this.info_EditCustomerSucceed = val; });
    return this.info_EditCustomerSucceed;
  }

  public GetInfo_OperationWasSuccess(): string {
    this.getValue('info_OperationWasSuccess').subscribe((val) => { this.info_OperationWasSuccess = val; });
    return this.info_OperationWasSuccess;
  }

  public GetInfo_CustomerRegisterationWasSuccess(): string {
    this.getValue('info_CustomerRegisterationWasSuccess').subscribe((val) => { this.info_CustomerRegisterationWasSuccess = val; });
    return this.info_CustomerRegisterationWasSuccess;
  }

  public GetInfo_DeleteCustomerConfirmMessage(customerName: string): string {
    this.getValueByParam('info_DeleteCustomerConfirmMessage', { value: customerName }).subscribe((val) => { this.info_DeleteCustomerConfirmMessage = val; });
    return this.info_DeleteCustomerConfirmMessage;
  }

  public GetInfo_NoRecordFoundMessage(): string {
    this.getValue('info_NoRecordFoundMessage').subscribe((val) => { this.info_NoRecordFoundMessage = val; });
    return this.info_NoRecordFoundMessage;
  }

  public getPageTitle_CustomerList(): string {
    this.getValue('pageTitle_CustomerList').subscribe((val) => { this.pageTitle_CustomerList = val; });
    return this.pageTitle_CustomerList;
  }

  public getPageTitle_UserManagement(): string {
    this.getValue('pageTitle_UserManagement').subscribe((val) => { this.pageTitle_UserManagement = val; });
    return this.pageTitle_UserManagement;
  }

  public getPageTitle_ChangeOfUserInformation(): string {
    this.getValue('pageTitle_ChangeOfUserInformation').subscribe((val) => { this.pageTitle_ChangeOfUserInformation = val; });
    return this.pageTitle_ChangeOfUserInformation;
  }

  public getPageTitle_ResetPassword(): string {
    this.getValue('pageTitle_ResetPassword').subscribe((val) => { this.pageTitle_ResetPassword = val; });
    return this.pageTitle_ResetPassword;
  }

  public getName(): string {
    this.getValue('name').subscribe((val) => { this.name = val; });
    return this.name;
  }

  public getEmail(): string {
    this.getValue('email').subscribe((val) => { this.name = val; });
    return this.name;
  }

  public getIsActive(): string {
    this.getValue('isActive').subscribe((val) => { this.isActive = val; });
    return this.isActive;
  }

  public getRegisterCustomer(): string {
    this.getValue('registerCustomer').subscribe((val) => { this.registerCustomer = val; });
    return this.registerCustomer;
  }

  public getRegisterDate(): string {
    this.getValue('registerDate').subscribe((val) => { this.registerDate = val; });
    return this.registerDate;
  }

  public getRow(): string {
    this.getValue('row').subscribe((val) => { this.row = val; });
    return this.row;
  }

  public getCancel(): string {
    this.getValue('cancel').subscribe((val) => { this.cancel = val; });
    return this.cancel;
  }

  public getEdit(): string{
    this.getValue('edit').subscribe((val) => { this.edit = val; });
    return this.edit;
  }

  public getDeleteText(): string{
    this.getValue('deleteText').subscribe((val) => { this.deleteText = val; });
    return this.deleteText;
  }

  public getConfirm(): string{
    this.getValue('confirm').subscribe((val) => { this.confirm = val; });
    return this.confirm;
  }

  public getClient(): string{
    this.getValue('client').subscribe((val) => { this.client = val; });
    return this.client;
  }

  public getPrevious(): string {
    this.getValue('previous').subscribe((val) => { this.previous = val; });
    return this.previous;
  }

  public getNext(): string {
    this.getValue('next').subscribe((val) => { this.next = val; });
    return this.next;
  }

  public getError_ThereIsARecordInEditMode(): string {
    this.getValue('error_ThereIsARecordInEditMode').subscribe((val) => { this.error_ThereIsARecordInEditMode = val; });
    return this.error_ThereIsARecordInEditMode;
  }
  
  private setDefaultLang() {
    this.translate.setDefaultLang('FA');
  }

  private getValue(key: string): Observable<any> {
    return this.translate.get(key);
  }

  private getValueByParam(key: string, param: any): Observable<any> {
    return this.translate.get(key, param);
  }
}

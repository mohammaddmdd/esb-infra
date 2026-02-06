export class ProblemDetail {

  private baseMessage = "";
  private ModelValidation = "ModelValidation";
  private InvalidDelete = "InvalidDelete";
  private EntityNotFound = "EntityNotFound";
  private EntityException = "EntityException";
  private UnhandledException = "UnhandledException";
  private Forbidden = "Forbidden";
  private ServerException = "ServerException";
  private UnAuthorizedException = "UnAuthorizedException";
  private DevelopmentUnhandledException = "DevelopmentUnhandledException";

  constructor(public title: string, public type: string, public detail: string, public errors: { [name: string]: string; },
    public instance: string, public status?: number) {

  }

  static getGlobalMessage(): string {
    return "به علت بروز مشکل عملیات شما انجام نشد";
  }

  isInternalError(): boolean {
    if (this.status >= 500 || this.status == null)
      return true;
    return false;
  }

  getMessageTitle(): string {
    let messageTitle: string = '';
    switch (this.type) {
      case this.baseMessage + this.ModelValidation: messageTitle = "خطای فرمت داده"; break;
      case this.baseMessage + this.InvalidDelete: messageTitle = "خطای حذف داده"; break;
      case this.baseMessage + this.EntityNotFound: messageTitle = "خطای بازیابی داده"; break;
      case this.baseMessage + this.EntityException: messageTitle = "خطای ثبت داده"; break;
      case this.baseMessage + this.Forbidden: messageTitle = "خطای دسترسی"; break;
      case this.baseMessage + this.ServerException: messageTitle = "خطای عملیات"; break;
      case this.baseMessage + this.UnAuthorizedException: messageTitle = "خطای دسترسی"; break;

      case this.baseMessage + this.UnhandledException:
      case this.baseMessage + this.DevelopmentUnhandledException:
        messageTitle = "خطای نامشخص"; break;
      default:
        messageTitle = "خطای نامشخص";
    }
    return messageTitle;
  }

  getGeneralMessageBody(): string {
    return this.detail == '' ? ProblemDetail.getGlobalMessage() : this.detail;
  }

  getErrorsMessageArray(): string[] {

    let errorMessages: string[] = [];
    if (this.errors) {
      for (let key in this.errors) {
        let value = this.errors[key];
        errorMessages.push(value);
      }
    }
    return errorMessages;
  }

  private getRowIndexForSearch(rowIndex: number): string {
    return '[' + rowIndex + ']';
  }

  isModelValidationError() {
    return this.type === (this.baseMessage + this.ModelValidation);
  }

  isRowValid(rowIndex: number): boolean {
    let search = this.getRowIndexForSearch(rowIndex);
    if (this.errors) {
      for (let key in this.errors) {
        if (key.indexOf(search) >= 0)
          return false;
      }
    }
    return true;
  }

  // Delete after refactor
  getPropertyErrorFromList(rowIndex: number, fieldName: string): string {
    let isValidRow = this.isRowValid(rowIndex);
    if (isValidRow)
      return '';

    if (this.errors) {
      let rowIndexForSearch = this.getRowIndexForSearch(rowIndex);
      let search = rowIndexForSearch + '.' + fieldName.toLowerCase();
      
      for (let key in this.errors) {
        if (key.toLowerCase().indexOf(search) >= 0) {
          return this.errors[key];
        }
      }
    }
    return '';
  }

  getPropertyErrorFromListWithListName(listName: string, rowIndex: number, fieldName: string): string {
    let isValidRow = this.isRowValid(rowIndex);
    if (isValidRow) {
      return '';
    }

    if (this.errors) {
      let rowIndexForSearch = this.getRowIndexForSearch(rowIndex);
      let search = listName.toLowerCase() + rowIndexForSearch + '.' + fieldName.toLowerCase();

      for (let key in this.errors) {
        if (key.toLowerCase().indexOf(search) >= 0) {
          return this.errors[key];
        }
      }
    }
    return '';
  }

  getPropertyErrorFromObject(fieldName: string): string {
    if (this.errors) {
      let search = fieldName.toLowerCase();
      for (let key in this.errors) {
        if (key.toLowerCase() === search) {
          return this.errors[key];
        }
      }
    }
    return '';
  }
}

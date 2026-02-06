"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var ProblemDetail = /** @class */ (function () {
    function ProblemDetail(title, type, detail, errors, instance, status) {
        this.title = title;
        this.type = type;
        this.detail = detail;
        this.errors = errors;
        this.instance = instance;
        this.status = status;
        this.baseMessage = "";
        this.ModelValidation = "ModelValidation";
        this.InvalidDelete = "InvalidDelete";
        this.EntityNotFound = "EntityNotFound";
        this.UnhandledException = "UnhandledException";
        this.DevelopmentUnhandledException = "DevelopmentUnhandledException";
    }
    ProblemDetail.getGlobalMessage = function () {
        return "به علت بروز مشکل عملیات شما انجام نشد";
    };
    ProblemDetail.prototype.isInternalError = function () {
        if (this.status >= 500 || this.status == null)
            return true;
        return false;
    };
    ProblemDetail.prototype.getMessageTitle = function () {
        var messageTitle = '';
        switch (this.type) {
            case this.baseMessage + this.ModelValidation:
                messageTitle = "خطای فرمت داده";
                break;
            case this.baseMessage + this.InvalidDelete:
                messageTitle = "خطای حذف داده";
                break;
            case this.baseMessage + this.EntityNotFound:
                messageTitle = "خطای بازیابی داده";
                break;
            case this.baseMessage + this.UnhandledException:
            case this.baseMessage + this.DevelopmentUnhandledException:
                messageTitle = "خطای نامشخص";
                break;
            default:
                messageTitle = "خطای نامشخص";
        }
        return messageTitle;
    };
    ProblemDetail.prototype.getGeneralMessageBody = function () {
        return this.detail == '' ? ProblemDetail.getGlobalMessage() : this.detail;
    };
    ProblemDetail.prototype.getErrorsMessageArray = function () {
        var errorMessages = [];
        if (this.errors) {
            for (var key in this.errors) {
                var value = this.errors[key];
                errorMessages.push(value);
            }
        }
        return errorMessages;
    };
    ProblemDetail.prototype.getRowIndexForSearch = function (rowIndex) {
        return '[' + rowIndex + ']';
    };
    ProblemDetail.prototype.isModelValidationError = function () {
        return this.type === (this.baseMessage + this.ModelValidation);
    };
    ProblemDetail.prototype.isRowValid = function (rowIndex) {
        var search = this.getRowIndexForSearch(rowIndex);
        if (this.errors) {
            for (var key in this.errors) {
                if (key.indexOf(search) >= 0)
                    return false;
            }
        }
        return true;
    };
    // Delete after refactor
    ProblemDetail.prototype.getPropertyErrorFromList = function (rowIndex, fieldName) {
        var isValidRow = this.isRowValid(rowIndex);
        if (isValidRow)
            return '';
        if (this.errors) {
            var rowIndexForSearch = this.getRowIndexForSearch(rowIndex);
            var search = rowIndexForSearch + '.' + fieldName.toLowerCase();
            for (var key in this.errors) {
                if (key.toLowerCase().indexOf(search) >= 0) {
                    return this.errors[key];
                }
            }
        }
        return '';
    };
    ProblemDetail.prototype.getPropertyErrorFromListWithListName = function (listName, rowIndex, fieldName) {
        var isValidRow = this.isRowValid(rowIndex);
        if (isValidRow)
            return '';
        if (this.errors) {
            var rowIndexForSearch = this.getRowIndexForSearch(rowIndex);
            var search = listName + rowIndexForSearch + '.' + fieldName.toLowerCase();
            for (var key in this.errors) {
                if (key.toLowerCase().indexOf(search) >= 0) {
                    return this.errors[key];
                }
            }
        }
        return '';
    };
    ProblemDetail.prototype.getPropertyErrorFromObject = function (fieldName) {
        if (this.errors) {
            var search = fieldName.toLowerCase();
            for (var key in this.errors) {
                if (key.toLowerCase().indexOf(search) >= 0) {
                    return this.errors[key];
                }
            }
        }
        return '';
    };
    return ProblemDetail;
}());
exports.ProblemDetail = ProblemDetail;
//# sourceMappingURL=problemDetail.model.js.map
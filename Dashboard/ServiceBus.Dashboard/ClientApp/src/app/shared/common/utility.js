"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var problemDetail_model_1 = require("../models/problemDetail.model");
var paginationConfiguration_model_1 = require("../models/paginationConfiguration.model");
function getNewGuid() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
}
exports.getNewGuid = getNewGuid;
function validateForm(form) {
    if (form.invalid) {
        for (var i in form.controls) {
            form.controls[i].markAsTouched();
        }
    }
    return form.valid;
}
exports.validateForm = validateForm;
function isNullOrUndefined(input) {
    if (input === null || input === undefined)
        return true;
    return false;
}
exports.isNullOrUndefined = isNullOrUndefined;
function handleException(error, toaster) {
    console.log(error);
    var responseDetail = error.json();
    var problemDetail = null;
    if (!responseDetail || responseDetail == null) {
        problemDetail = new problemDetail_model_1.ProblemDetail("response can not cast to problem detail.", "unknown", problemDetail_model_1.ProblemDetail.getGlobalMessage(), null, "ClientError", null);
    }
    else {
        problemDetail = new problemDetail_model_1.ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail, responseDetail.errors, responseDetail.instance, responseDetail.status);
    }
    toaster.error(problemDetail.getGeneralMessageBody(), problemDetail.getMessageTitle());
    return problemDetail;
}
exports.handleException = handleException;
function getPaginationConfiguration(id, itemPerPage, maxSize, directionLinks) {
    var config = new paginationConfiguration_model_1.PaginationConfiguration();
    config.config = {
        id: id,
        itemsPerPage: itemPerPage,
        currentPage: 1
    };
    config.labels = {
        previousLabel: 'قبلی',
        nextLabel: 'بعدی',
        screenReaderPaginationLabel: '',
        screenReaderPageLabel: '',
        screenReaderCurrentLabel: ''
    };
    config.directionLinks = directionLinks;
    config.maxSize = maxSize;
    config.responsive = true;
    config.autoHide = false;
    config.filter = '';
    return config;
}
exports.getPaginationConfiguration = getPaginationConfiguration;
function sortByIdDescending(list) {
    if (list) {
        list.sort(function (a, b) {
            if (a.id > b.id)
                return -1;
            else if (a.id < b.id)
                return 1;
            else
                return 0;
        });
    }
}
exports.sortByIdDescending = sortByIdDescending;
function generateRowNumber(list) {
    if (list) {
        var rowNum_1 = 1;
        list.forEach(function (obj) { return obj.rowNumber = rowNum_1++; });
    }
}
exports.generateRowNumber = generateRowNumber;
function cloneObject(myObject) {
    return JSON.parse(JSON.stringify(myObject));
}
exports.cloneObject = cloneObject;
function updateListItem(list, newItem, rowIdTofind) {
    var i = -1;
    var itemToUpdate = list.forEach(function (x, index) {
        if (x.uniqueRowId === rowIdTofind) {
            i = index;
        }
    });
    list[i] = cloneObject(newItem);
}
exports.updateListItem = updateListItem;
function isListEmpty(list) {
    return !list || list.length <= 0;
}
exports.isListEmpty = isListEmpty;
//# sourceMappingURL=utility.js.map

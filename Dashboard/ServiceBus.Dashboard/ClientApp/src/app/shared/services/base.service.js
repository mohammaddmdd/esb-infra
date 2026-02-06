"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var http_1 = require("@angular/http");
var BaseService = /** @class */ (function () {
    function BaseService() {
    }
    BaseService.prototype.getApplicationServiceUrl = function () {
      return 'http://localhost:35748';
    };
    BaseService.prototype.getRequestOptions = function () {
        var header = new http_1.Headers({
            "Content-Type": "application/json",
            "Accept": "application/json",
            'Authorization': ''
        });
        var options = new http_1.RequestOptions({
            headers: header,
        });
        return options;
    };
    BaseService.prototype.getRequestUploadOptions = function () {
        var header = new http_1.Headers({
            "Content-Type": "api/upload",
            "Accept": "application/json",
        });
        var options = new http_1.RequestOptions({
            headers: header,
        });
        return options;
    };
    return BaseService;
}());
exports.BaseService = BaseService;
//# sourceMappingURL=base.service.js.map

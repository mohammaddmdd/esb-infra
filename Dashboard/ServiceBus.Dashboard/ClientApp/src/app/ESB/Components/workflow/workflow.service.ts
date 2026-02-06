import { Injectable, Input } from "@angular/core";
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { FileObjectModel } from "../../../shared/models/fileObject/fileObject.model";
import { ToastrService } from "ngx-toastr";
import { decodeUtf8 } from "../../../shared/common/utility";


@Injectable()
export class WorkflowService extends BaseService {

    constructor(private httpClient: HttpClient) {
        super();
    }

}

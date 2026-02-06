import { Injectable, Input } from "@angular/core";
import 'rxjs/Rx';
import { Observable } from "rxjs/Observable";
import { BaseService } from "../../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { ContradictionInputModel, ContradictionModel } from "../../../shared/models/contradiction/contradiction.model";
import { decodeUtf8 } from "../../../shared/common/utility";

@Injectable()
export class ContradictionalService extends BaseService {

    constructor(private httpClient: HttpClient) {
        super();
    }

    getPayaContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetPayaContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getSatnaContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetSatnaContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getIssueDocumentContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetIssueDocumentContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getSiaghContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetSiaghContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getPayaSuccessContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetPayaSuccessContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getSatnaSuccessContradictionals(model: ContradictionInputModel): Observable<any> {
        return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetSatnaSuccessContradictions', model)
            .map(
                (response: any) => {
                    const data: ContradictionModel[] = response;
                    return data;
                }
            );
    }

    getPayaInquiry(model: string[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquiryPaya', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    getSatnaInquiry(model: string[]) {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquirySatna', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    getIssueDocumentInquiry(model: string[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquiryIssueDocument', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    getSiaghInquiry(model: string[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquirySiagh', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    getSuccessPayaInquiry(model: string[]): Observable<any> {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquirySuccessPaya', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
    }

    getSuccessSatnaInquiry(model: string[]) {
        return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquirySuccessSatna', model, { responseType: 'blob' })
            .map((response: any) =>
                new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
            )
            .catch(res => {
                res.error = JSON.parse(decodeUtf8(res.error));
                return Observable.throw(res);
            });
  }

    getCardTransferSuccessContradictionals(model: ContradictionInputModel): Observable<any> {
    return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetCardTransferSuccessContradictions', model)
      .map(
        (response: any) => {
          const data: ContradictionModel[] = response;
          return data;
        }
      );
  }

    getCardTransferContradictions(model: ContradictionInputModel): Observable<any> {
      return this.httpClient.post<ContradictionModel[]>(super.getApplicationServiceUrl() + '/api/Contradictions/GetCardTransferContradictions', model)
      .map(
        (response: any) => {
          const data: ContradictionModel[] = response;
          return data;
        }
      );
  }

    getCardTransferInquiry(model: string[]): Observable<any> {
    return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquiryCardTransfer', model, { responseType: 'blob' })
      .map((response: any) =>
        new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
      )
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

    getSuccessCardTransferInquiry(model: string[]) {
      return this.httpClient.post(super.getApplicationServiceUrl() + '/api/Contradictions/InquirySuccessCardTransfer', model, { responseType: 'blob' })
      .map((response: any) =>
        new Blob([response], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
      )
      .catch(res => {
        res.error = JSON.parse(decodeUtf8(res.error));
        return Observable.throw(res);
      });
  }

}

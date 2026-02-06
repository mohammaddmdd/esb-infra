import { Injectable } from '@angular/core';
import { HttpRequest, HttpHandler, HttpEvent, HttpInterceptor, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { ProblemDetail } from './shared/models/problemDetail.model';
import { ContentType } from '@angular/http/src/enums';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    request = request.clone({
      setHeaders: {
        Authorization: `Bearer ` + sessionStorage.getItem('currentUser')
      }
    });

    return next.handle(request)
      .map((event: HttpEvent<any>) => {
        //console.log("event0=", event);
        if (event instanceof HttpResponse) {
          //console.log("event1=", event);
          if (event.status == 401) {
            //console.log("event2=", event);
            this._router.navigate(['/login']);
            //console.log("after navigate1 = ", this._router);
          }
        } else {
          //console.info('event3=', event, ';');
        }
        return event;
      })
      .catch((err: any, caught) => {
        //console.log("error4=", event);
        //console.log("error5=", err);
        if (err instanceof HttpErrorResponse) {
          if (err.status == 401) {
            //console.log("error6=", event);
            let problemDetail = new ProblemDetail("Unauthorized", "Unauthorized", "زمان اعتبار کاربری شما تمام شد ، لطفا دوباره وارد شوید.", null, "Authorization Error", null);
            if (err.error != null) {
              problemDetail = this.convertError(err.error);
            }
            this.toaster.error(problemDetail.getGeneralMessageBody(), problemDetail.getMessageTitle());
            if (err.url.indexOf('login') < 0) {
              this._router.navigate(['/login']);
              //console.log("after navigate2 = ", this._router);
            }
            return Observable.empty();
          }
          return Observable.throw(err);
        }
      });
  }



  constructor(private _router: Router, private toaster: ToastrService) {
  }

  convertError(error: any): ProblemDetail {
    let responseDetail: ProblemDetail = null;

    let problemDetail: ProblemDetail = null;
    if (error.status == 401) {
      responseDetail = error;
      problemDetail = new ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail, responseDetail.errors,
        responseDetail.instance, responseDetail.status);
      return problemDetail;
    }

    if (error.json != undefined) {
      responseDetail = error.json();
    }
    else {
      if (error.response != undefined)
        responseDetail = JSON.parse(error.response);
      else {
        responseDetail = null;
      }
    }


    if (!responseDetail || responseDetail == null) {
      problemDetail = new ProblemDetail("can not connect to server.", "unknown", "", null, "Server Error", null);
    }
    else {
      problemDetail = new ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail, responseDetail.errors,
        responseDetail.instance, responseDetail.status);
    }
    return problemDetail;
  }


}

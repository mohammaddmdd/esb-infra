import {Injectable} from "@angular/core";
import {BehaviorSubject} from "rxjs";
import {CookieService} from "ngx-cookie-service";
import {Router} from "@angular/router";

@Injectable()
export class AuthorizationService extends BehaviorSubject<any[]> {
  constructor(private router: Router, private cookieService: CookieService) {
    super([]);
  }

  private username: string = "esb@dotin";
  private password: string = "esb@245";

  checkExpiration() {
    if (this.isCookieExpire())
      this.setCookie()
  }

  checkCookie() {
    let isExpire = this.isCookieExpire();
    if (!isExpire)
      return
    else {
      this.router.navigate(['/login']);
    }
  }

  private isCookieExpire() {
    const usernameValue: string = this.cookieService.get('username');
    return usernameValue === ""
  }

  private setCookie() {
    this.cookieService.set('username', this.username, {expires: 1});
    this.cookieService.set('password', this.password, {expires: 1});
  }
}

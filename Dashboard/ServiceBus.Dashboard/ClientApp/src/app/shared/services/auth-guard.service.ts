import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot, Router } from '@angular/router';
import { Observable } from "rxjs/Observable";
import { environment } from '../../../environments/environment';

@Injectable()
export class AuthGuardService implements CanActivate {

  constructor(private router: Router) { }

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean | Observable<boolean> | Promise<boolean> {

    if (sessionStorage.getItem('currentUser')) {

      if (environment.applicationBankName != 'sepah' &&
        (state.url == '/clientInfoServiceMappings' ||
        state.url == '/clientInfoAccesses')) {
        this.router.navigate(['/login']);
        return false
      }

      // logged in so return true
      return true;
      
    }

    // not logged in so redirect to login page with the return url
    this.router.navigate(['/login']);
    return false;
  }
}

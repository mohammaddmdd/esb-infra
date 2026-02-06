import { Injectable } from "@angular/core";
import { CanDeactivate, ActivatedRouteSnapshot, RouterStateSnapshot } from "@angular/router";
import { Observable } from "rxjs/Observable";
import { environment } from "../../../environments/environment";
import { ComponentCanDeactivateInterface } from "../core/componentCanDeactivate.interface";

@Injectable()
export class PendingChangesGuardComponent implements CanDeactivate<ComponentCanDeactivateInterface> {
  canDeactivate(component: ComponentCanDeactivateInterface, currentRoute: ActivatedRouteSnapshot, currentState: RouterStateSnapshot, nextState?: RouterStateSnapshot): boolean | Observable<boolean> | Promise<boolean> {
    let byPassConfirmation = environment.bypassDirtyFormConfirmation;
    if (byPassConfirmation)
      return true;
    else {
      let hasChanges = component.hasChanges();
      if (hasChanges)
        return confirm("Are you sure?"); // more firendly
      else
        return true;
    }
  }
}

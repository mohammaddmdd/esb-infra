import {Router} from "@angular/router";
import {Password} from "../_models/password";
import {Component, OnInit} from '@angular/core';
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {GlobalService} from "../_services/global-service";
import {User, UserResult, UserResultItem} from "../_models/user";
import {AppSettingsService} from "../_services/appSettings.service";
import {UserModalComponent} from "../user-modal/user-modal.component";
import {PasswordModalComponent} from "../password-modal/password-modal.component";

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})

export class HeaderComponent implements OnInit {

  currentUserRole = localStorage.getItem("role")
  constructor(
    private globalService: GlobalService<UserResult>,
    private modalService: NgbModal,
    private appSettingsService: AppSettingsService,
    private router: Router
  ) {

  }


  ngOnInit(): void {
  }

  logout() {
    localStorage.removeItem("jwt");
    localStorage.clear()
    this.router.navigate(["../login"]);
  }
  getTools() {
    this.router.navigate(["../tools"]);
  }

  // items: any[];

  public editDataItem ?: User;

  getUsers() {

    if (this.currentUserRole == "0" || this.currentUserRole == "1")
      this.router.navigate(["../users"]);
    else {
      this.globalService
        .getAll<UserResult>(`User/GetUser`)?.subscribe((x: any) => {
        let userResult = x as unknown as UserResultItem;
        let dataItem = userResult.resultData;
        this.editDataItem = dataItem;
        const modalRef = this.modalService.open(UserModalComponent);
        modalRef.componentInstance.model = dataItem;
        modalRef.componentInstance.save.subscribe((res: any) => {
          let user = <User>res;
          user.password = dataItem.password;
          user.areaId = dataItem.areaId;
          user.state = dataItem.state;
          user.userName = dataItem.userName;
          user.role = dataItem.role;
          this.saveData(user, "User");
        });

      }, error => {
        console.log(error);
      })

    }
  }


  private saveData(data: any, controllerName: string) {
    this.globalService.save<UserResult>(data, controllerName).subscribe((data: UserResult) => {
      this.success();
    }, () => {
      console.log("Couldn't save data!");
      this.error()
    });
  }

  goHome() {
    this.router.navigate(["../modules"]);
  }

  getAreas() {
    this.router.navigate(["../areas"]);
  }

  getApiKeys() {
    this.router.navigate(["../apiKeys"]);
  }

  success() {
    $(".notify").toggleClass("active");
    $("#notifyType").toggleClass("success");
    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("success");
    }, 3000);
  }
  ;

  error() {
    $(".notify").addClass("active");
    $("#notifyType").addClass("failure");

    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 3000);
  }
  ;

  changePassword() {
    const modalRef = this.modalService.open(PasswordModalComponent);
    modalRef.componentInstance.save.subscribe((result: any) => {
      let passwordModel = <Password>result;
      passwordModel.id = 0;
      this.globalService.save<UserResult>(passwordModel, "User/ChangePassword").subscribe((data: UserResult) => {

        this.success();
      }, error => {
        if (error.status == 401)
          this.router.navigateByUrl('/unauthorize');
        this.error()
      }, () => {
      });
    });
  }

  getTemplates() {
    this.router.navigate(["../templates"]);
  }
}

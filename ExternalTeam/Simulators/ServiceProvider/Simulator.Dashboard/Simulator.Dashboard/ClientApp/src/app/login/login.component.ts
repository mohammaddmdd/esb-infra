import {Component, OnInit} from '@angular/core';
import {FormControl, FormGroup, Validators} from "@angular/forms";
import {Router} from '@angular/router';
import {Api, ApiResult} from "../_models/api";
import {GlobalService} from "../_services/global-service";
import {Login, LoginResult} from "../_models/login";
import {RoleType} from "../_models/enums/roleType";
import {AuthenticatedResponse} from "../_models/authenticatedResponse";


declare var $: any;
declare var kendo: any;

@Component({
  selector: 'login-form',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  ngOnInit() {

  }

  constructor(
    private globalService: GlobalService<ApiResult>, private router: Router) {
  }

  errorMessage: any = "Username/Password is incorrect!.";
  loading = false;
  showErrorAlert: boolean = false;
  loginForm = new FormGroup({
    username: new FormControl('', Validators.required),
    password: new FormControl('', Validators.required)
  });

  get form() {
    return this.loginForm.controls;
  }

  submitted: boolean = false;


  onSubmit() {
    const controllerName = "Auth";
    this.showErrorAlert = false;
    this.submitted = true;
    if (this.form.invalid) {
      this.showErrorAlert = true;
    }
    let loginData = new Login();
    loginData.password = this.form.password.value;
    loginData.username = this.form.username.value;
    this.loading = true;
    this.globalService
      .post<LoginResult>(`${controllerName}/Login`, loginData)
      ?.subscribe((x: any) => {
        let loginResult = x as unknown as LoginResult;
        let authenticatedResponse = loginResult.resultData as AuthenticatedResponse;
        let token = authenticatedResponse.resultData.token ?? "";
        localStorage.setItem("jwt", token);
        localStorage.setItem("role", authenticatedResponse.resultData.role);
        this.showErrorAlert = false;
        this.router.navigateByUrl('/modules');

      }, error => {
        this.errorMessage = (<LoginResult>(error.error)).message;
        this.showErrorAlert = true;
      })
  }

  removeAlert() {
    this.showErrorAlert = false;
  }
}

import { Component } from "@angular/core";
import { Router } from "@angular/router";
import { NgForm } from "@angular/forms";
import { LoginModel } from "../../shared/models/login/login.model";
import { validateForm, handleException } from "../../shared/common/utility";
import { LoginManagement } from "./login.management";
import { ToastrService } from "ngx-toastr";
import { ProblemDetail } from "../../shared/models/problemDetail.model";
import { BaseService } from "../../shared/services/base.service";
import { HttpClient } from "@angular/common/http";
import { SimpleAccountModel } from "../../shared/models/account/simpleAccount.model";
import { UserNameModel } from "../../shared/models/account/userName.model";
import { Subscription } from "rxjs";
import { timer } from "rxjs/observable/timer";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
})

export class LoginComponent {
  loginModel: LoginModel = new LoginModel();
  public problemDetail: ProblemDetail;
  loginState: number = 0; //StartState: 0; ForgetClicked: 1; SendClicked: 2;

  userNameModel: UserNameModel = new UserNameModel();
  simpleAccountModel: SimpleAccountModel = new SimpleAccountModel();
  timerText: string;
  timerValue: number;
  countDown: Subscription;
  counterCount = 90; //15;
  counter = 0;
  tick = 1000;

  constructor(private router: Router, private loginManagement: LoginManagement, private toastr: ToastrService,
    private httpClient: HttpClient, private baseService: BaseService) {

    baseService.setSetting(httpClient, toastr);

  }

  ngOnInit() {
  }
  ngOnDestroy() {
    if (this.countDown) {
      this.countDown.unsubscribe();
    }
  }

  public login(ngForm: NgForm) {
    let isFormValid: boolean = validateForm(ngForm);
    if (isFormValid) {
      if (this.loginState == 2) {
        this.loginManagement.loginWithResetCode(this.loginModel).subscribe(
          (response) => {
            sessionStorage.setItem('currentUser', response);
            sessionStorage.setItem('currentUserName', this.loginModel.userName);
            sessionStorage.setItem('fromResetCode', true.toString());
            this.router.navigate(['/resetPass']);
          },
          (error) => {
            this.problemDetail = handleException(error, this.toastr);
          });
      }
      else {
        this.loginManagement.login(this.loginModel).subscribe(
          (response) => {
            sessionStorage.setItem('currentUser', response);
            sessionStorage.setItem('currentUserName', this.loginModel.userName);
            sessionStorage.setItem('fromResetCode', false.toString());
            this.router.navigate(['/home']);
          },
          (error) => {
            this.problemDetail = handleException(error, this.toastr);
          });
      }
    }
  }

  forgetPassword() {
    if (!this.loginModel.userName) {
      this.toastr.error("وارد کردن نام کاربری اجباری است.");
      return;
    }


    this.simpleAccountModel = new SimpleAccountModel();
    this.userNameModel.userName = this.loginModel.userName;
    this.loginManagement.getSimpleAccount(this.userNameModel).subscribe(
      (response) => {
        this.simpleAccountModel = response;
        if (this.simpleAccountModel.phoneNumber || this.simpleAccountModel.email) {
          this.setLoginState(1);
        }
        else {
          this.toastr.error("کاربر شماره موبایل و ایمیل ندارد .");
          return;

        }
      },
      (error) => {
        this.problemDetail = handleException(error, this.toastr);
      });

  }

  public sendResetCodeMail() {
    if (!this.loginModel.userName) {
      this.toastr.error("وارد کردن نام کاربری اجباری است.");
      return;
    }
    this.userNameModel.userName = this.loginModel.userName;
    this.loginManagement.sendResetCodeMail(this.userNameModel).subscribe(
      (response) => {
        console.log("sendToMail", response);
        this.setLoginState(2);

      },
      (error) => {
        this.problemDetail = handleException(error, this.toastr);
        this.setLoginState(0);

      });

  }

  public sendResetCodeSms() {
    if (!this.loginModel.userName) {
      this.toastr.error("وارد کردن نام کاربری اجباری است.");
      return;
    }
    this.userNameModel.userName = this.loginModel.userName;

    //This Is Temporary For test
    //this.setLoginState(2);
    //return;

    this.loginManagement.sendResetCodeSms(this.userNameModel).subscribe(
      (response) => {
        console.log("sendToMobile", response);
        this.setLoginState(2);
      },
      (error) => {
        this.problemDetail = handleException(error, this.toastr);
        this.setLoginState(0);
      });

  }


  public setLoginState(state: number) {
    this.loginState = state;
    if (state == 2)
      this.startTimer();
    else
      this.stopTimer();
  }


  startTimer0() {
    this.timerValue = 15;//120;
    console.log("startTimer0", this.timerValue);
    var timerValue = this.timerValue;
    var timerText = this.timerText;
    var loginState = this.loginState;
    var x = setInterval(function () {
      var minutes = Math.floor((timerValue % 60) / (60));
      var seconds = Math.floor(timerValue % 60);

      // Display the result in the element with id="demo"
      timerText = minutes.toString() + ":" + seconds.toString(); //this.timerValue.toString();
      console.log("timetText", timerValue, timerText);
      document.getElementById("timerId").innerHTML = timerText;

      timerValue = timerValue - 1;
      // If the count down is finished, write some text
      if (timerValue == 0) {
        //this.stopTimer0();
        loginState = 1;
        clearInterval(x);
      }

    }, 1000);
    console.log("xxxxx", x);
  }

  startTimer() {
    this.counter = this.counterCount;
    this.countDown = timer(0, this.tick)
      .subscribe(() => {
        if (this.counter <= 0) {
          this.setLoginState(0);
        }
        else {
          --this.counter;
        }
      })

  }

  stopTimer0() {
    console.log("stopTimer called.");
    this.setLoginState(0);
  }

  stopTimer() {
    if (this.countDown) {
      this.countDown.unsubscribe();
    }
  }

  getCounter() {
    const minutes: number = Math.floor(this.counter / 60);
    return ('00' + minutes).slice(-2) + ':' + ('00' + Math.floor(this.counter - minutes * 60)).slice(-2);

  }

}



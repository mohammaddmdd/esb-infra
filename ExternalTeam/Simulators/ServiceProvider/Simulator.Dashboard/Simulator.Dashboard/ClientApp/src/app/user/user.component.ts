import {Observable} from "rxjs";
import {map} from "rxjs/operators";
import {AreaResult} from "../_models/area";
import {FormBuilder} from "@angular/forms";
import {Password} from "../_models/password";
import {Component, OnInit} from '@angular/core';
import {User, UserResult} from "../_models/user";
import {RoleType} from "../_models/enums/roleType";
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {ActivatedRoute, Router} from "@angular/router";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {UserModalComponent} from "../user-modal/user-modal.component";
import {PasswordModalComponent} from "../password-modal/password-modal.component";
import {GridDataResult, PageChangeEvent, PageSizeItem} from "@progress/kendo-angular-grid";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";

declare var $: any;
const controllerName = "User";

@Component({
  selector: 'user',
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.css']
})
export class UserComponent implements OnInit {
  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<UserResult>,
    private globalAreaService: GlobalService<AreaResult>,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private router: Router
  ) {

  }

  public ngOnInit(): void {
    this.view = this.globalService.pipe(map(data => {
      process(<any[]>data, this.gridState)
    }));

    this.getAreas();
    this.getResults();
  }

  public areas: string[] = [];
  roles = Object.keys(RoleType);
  //areas = Object.keys(Area);
  selectedUser: User[];
  public type: any = "numeric";
  public buttonCount = 10;
  public info = true;
  public previousNext = true;
  public position: any = "bottom";
  public pageSize = 10;
  public skip = 0;
  public pageSizes: PageSizeItem[] | any = [
    5,
    10,
    20,
    50,
    {
      text: "All",
      value: "all",
    },
  ];

  public pageChange({skip, take}: PageChangeEvent): void {
    this.skip = skip;
    this.pageSize = take;
    this.loadItems();
  }

  private loadItems(): void {
    this.view = {
      data: this.selectedUser.slice(this.skip, this.skip + this.pageSize),
      total: this.selectedUser.length,
    };
  }


  gridState: State | any = {
    sort: [],
    skip: 0,
    take: 10,
  };
  public editDataItem?: User;
  public isNew: boolean;
  public view: Observable<GridDataResult> | any;


  hasError: boolean = false;
  unSuccessMessage: string;


  getResults() {
    this.globalService
      .getAll<UserResult>(`${controllerName}/GetUsers`)?.subscribe((x: any) => {
      let userResult = x as unknown as UserResult;
      this.selectedUser = userResult.resultData;
    }, error => {
      if (error.status == 401)
        this.router.navigateByUrl('/unauthorize');
      this.error()
    }, () => {
    })
  };

  public onStateChange(state: State) {
    this.gridState = state;
  }

  routeModule(moduleId: string) {
    this.router.navigateByUrl('/modules');
  }

  areaList: { [areaName: string]: number | undefined } = {};
  areaListByKey: { [id: number]: string | undefined } = {};

  getAreas() {
    this.globalAreaService?.getAll<AreaResult>("Area/GetAreaList")?.subscribe((x: any) => {
      let res = (x as any as AreaResult).resultData;

      for (let i = 0; i < res.length; i++) {
        this.areas[i] = res[i].name as string;
        let areaId = res[i].id as number;
        this.areaList[this.areas[i]] = res[i].id;
        this.areaListByKey[areaId] = res[i].name;
      }
    });
  }

  public addHandler() {
    this.isNew = true;
    this.editDataItem = new User();
    const modalRef = this.modalService.open(UserModalComponent);
    modalRef.componentInstance.model = new User();
    modalRef.componentInstance.areas = this.areas;
    modalRef.componentInstance.save.subscribe()
    modalRef.componentInstance.save.subscribe((res: any) => {
      let user = <User>res;
      user.areaId = this.areaList[res.areaId];
      this.saveData(user);
    },);
  }


  public editHandler({dataItem}: { dataItem: any }) {
    dataItem.areaId = this.areaListByKey[dataItem.areaId];
    this.editDataItem = dataItem;
    this.isNew = false;
    const modalRef = this.modalService.open(UserModalComponent);
    modalRef.componentInstance.model = dataItem;
    modalRef.componentInstance.areas = this.areas;

    modalRef.componentInstance.save.subscribe((res: any) => {
        let user = <User>res;
        user.areaId = this.areaList[res.areaId];
        this.saveData(user);
      }
    );
  }

  public cancelHandler() {
    this.editDataItem = undefined;
  }

  public saveHandler(user: Event) {
    this.saveData(user);
    this.editDataItem = undefined;
  }

  success() {
    $(".notify").toggleClass("active");
    $("#notifyType").toggleClass("success");
    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("success");
    }, 3000);
  };


  error() {
    $(".notify").addClass("active");
    $("#notifyType").addClass("failure");
    this.hasError = true;
    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 3000);
  };

  private saveData(data: any) {
    this.globalService.save<UserResult>(data, controllerName).subscribe((data: UserResult) => {
      this.success();
    }, err => {
      console.log(err);
      this.unSuccessMessage = err.error.message != "" || err.error.message != undefined ? err.error.message : "Can not add this user!"
      this.error();
    }, () => {
      this.globalService
        .getAll<UserResult>(`${controllerName}/GetUsers`)
        .subscribe((all: UserResult) => {
          this.selectedUser = all.resultData
        })
    });
  }


  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "user";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {

          this.success()
        }, error => {
          this.error();
        }, () => {
          this.globalService
            .getAll<UserResult>(`${controllerName}/GetUsers`)
            .subscribe((all: UserResult) => {
              this.selectedUser = all.resultData
            })
        });
      }
    });
  }

  changePassword(userId: any) {

    const modalRef = this.modalService.open(PasswordModalComponent);
    modalRef.componentInstance.save.subscribe((result: any) => {
      let passwordModel = <Password>result;
      passwordModel.id = userId;
      //this.saveData(passwordModel);
      this.globalService.save<UserResult>(passwordModel, controllerName + "/ChangePassword").subscribe((data: UserResult) => {

        this.success();
      }, error => {
        if (error.status == 401)
          this.router.navigateByUrl('/unauthorize');
        this.error()
      }, () => {
        this.globalService
          .getAll<UserResult>(`${controllerName}/GetUsers`)
          .subscribe((all: UserResult) => {
            this.selectedUser = all.resultData
          })
      });
    });
  }
}

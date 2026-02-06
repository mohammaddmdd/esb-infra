import {Observable} from "rxjs";
import {FormBuilder} from "@angular/forms";
import {Component, OnInit} from '@angular/core';
import {NgbModal} from "@ng-bootstrap/ng-bootstrap";
import {ActivatedRoute, Router} from "@angular/router";
import {process, State} from "@progress/kendo-data-query";
import {GlobalService} from "../_services/global-service";
import {Template, TemplateResult} from "../_models/template";
import {TemplateModalComponent} from "../template-modal/template-modal.component";
import {GridDataResult, PageChangeEvent, PageSizeItem} from "@progress/kendo-angular-grid";
import {DeleteDialogComponent} from "../delete-dialog/delete-dialog.component";

declare var $: any;

const controllerName = "Template";

@Component({
  selector: 'app-template',
  templateUrl: './template.component.html',
  styleUrls: ['./template.component.css']
})
export class TemplateComponent implements OnInit {
  constructor(
    private modalService: NgbModal,
    private globalService: GlobalService<TemplateResult>,
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private router: Router
  ) {
  }

  public ngOnInit(): void {
    this.getResults();
  }

  selectedTemplate: Template[];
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
      data: this.selectedTemplate.slice(this.skip, this.skip + this.pageSize),
      total: this.selectedTemplate.length,
    };
  }


  gridState: State | any = {
    sort: [],
    skip: 0,
    take: 10,
  };

  public editDataItem?: Template;
  public isNew: boolean;
  public view: Observable<GridDataResult> | any;


  getResults() {
    this.globalService
      .getAll<TemplateResult>(`${controllerName}`)?.subscribe((x: any) => {
      let templateResult = x as unknown as TemplateResult;
      if (templateResult.isSuccess)
        this.selectedTemplate = templateResult.resultData;
      else {
        if (templateResult.failureType == 4)
          this.router.navigate(["../forbidden"]);
      }
    }, error => {
      this.error()
    })
  };

  public onStateChange(state: State) {
    this.gridState = state;
  }

  public addHandler() {
    this.editDataItem = new Template();
    const modalRef = this.modalService.open(TemplateModalComponent);
    modalRef.componentInstance.model = new Template();
    modalRef.componentInstance.isNew = true;
    modalRef.componentInstance.save.subscribe((res: any) => {
      let template = <Template>res;
      template.id = 0;
      this.saveData(template);
    });
  }


  public editHandler({dataItem}: { dataItem: any }) {
    const modalRef = this.modalService.open(TemplateModalComponent);
    modalRef.componentInstance.model = dataItem;
    modalRef.componentInstance.isNew = false;
    modalRef.componentInstance.save.subscribe((res: any) => {
      let template = <Template>res;
      this.saveData(template);
    });
  }

  public cancelHandler() {
    this.editDataItem = undefined;
  }

  public saveHandler(api: Event) {
    this.saveData(api);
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

    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 3000);
  };

  private saveData(inputData: any) {
    this.globalService.save<TemplateResult>(inputData, controllerName).subscribe((data: TemplateResult) => {
      this.success();
    }, () => {
      this.error()
    }, () => {
      this.globalService
        .getAll<TemplateResult>(`Template`)
        .subscribe((all: TemplateResult) => {
          this.selectedTemplate = all.resultData
        })
    });
  }


  removeHandler({dataItem}: { dataItem: any }) {
    const deleteDialog = this.modalService.open(DeleteDialogComponent);
    deleteDialog.componentInstance.recordName = dataItem.name;
    deleteDialog.componentInstance.controllerName = "template";
    deleteDialog.componentInstance.confirm.subscribe((result: boolean) => {
      if (result) {
        this.globalService.remove(dataItem.id, controllerName).subscribe((data) => {
          this.success()
        }, error => {
          this.error();
        }, () => {
          this.globalService
            .getAll<TemplateResult>(`Template`)
            .subscribe((all: TemplateResult) => {
              this.selectedTemplate = all.resultData
            })
        });

      }
    });
  }
}




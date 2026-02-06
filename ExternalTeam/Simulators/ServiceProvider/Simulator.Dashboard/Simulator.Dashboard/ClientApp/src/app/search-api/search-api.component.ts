import {Component, OnInit} from "@angular/core";
import {ApiItem, ApiItemResult, ApiResult} from "../_models/api";
import {GlobalService} from "../_services/global-service";
import {DropDownFilterSettings} from "@progress/kendo-angular-dropdowns";
import {Router} from "@angular/router";

@Component({
  selector: 'app-search-api',
  templateUrl: './search-api.component.html',
  styleUrls: ['./search-api.component.css']
})
export class SearchApiComponent implements OnInit {
  constructor(
    private router: Router,
    private globalService: GlobalService<ApiResult>) {
  }
  public openDialog = false;
  public filterSettings: DropDownFilterSettings = {
    caseSensitive: false,
    operator: "contains",
  };

  ngOnInit(): void {
    this.getResults();
  }

  valueChange(value: any) {
    let item = this.moduleApiItems.filter(x => x.fullName?.toLowerCase() == value.toLowerCase());
    if (item.length != 0) {
      let path = `/modules/${item[0].moduleId}/apis/${item[0].id}`;
      this.router.navigateByUrl(path);
    } else
      this.openDialog = true;
  }

  moduleApiItems: ApiItem[] = [];
  public virtual: any = {
    itemHeight: 28,
  };

  public getResults(): any {
    this.globalService?.getAll<ApiItemResult>("ModuleApi/Names")?.subscribe((x: any) => {
      this.moduleApiItems = (x as ApiItemResult).resultData as ApiItem[];
    }, error => {
      this.error();
      return [];
    });
  }

  public closeDialog(): void {
    this.openDialog = false;
  }

  error() {
    $(".notify").addClass("active");
    $("#notifyType").addClass("failure");

    setTimeout(function () {
      $(".notify").removeClass("active");
      $("#notifyType").removeClass("failure");
    }, 3000);
  };
}

import { ApiService } from "../api.service";
import { ActivatedRoute, Params, Router, Resolve } from "@angular/router";
import { ToastrService } from "ngx-toastr";
import { OnInit, Component } from "@angular/core";
import { Subscription } from "rxjs";
import { NgForm, FormGroup, FormControl } from "@angular/forms";
import { BaseComponent } from "../../../../../shared/base.component";
import { SoapModuleApiReplaceItemsWithState } from "../../../../../shared/models/module/api/SoapModuleApiReplaceItemsWithState";
import { EntityStatusEnum } from "../../../../../shared/models/enum/entityStatus.enum";
import { ConstItem } from "../../../../../shared/common/constItems";
import { validateForm, cloneObject, handleException, updateListItem} from "../../../../../shared/common/utility";
import { ProblemDetail } from "../../../../../shared/models/problemDetail.model";
import { LanguageManagerService } from "../../../../../shared/services/languageManager.service";
import { State, process } from "@progress/kendo-data-query";
import { KendoConsts } from "../../../../../shared/common/kendoConsts";
import { PageChangeEvent } from "@progress/kendo-angular-grid";

@Component({
  selector: 'app-compare',
  templateUrl: './change.component.html',
  host: { '(window:keydown)': 'hotkeys($event)' },
})
export class ChangeComponent extends BaseComponent implements OnInit {
  public componentName: string = "Change";

  soapReplaceList: SoapModuleApiReplaceItemsWithState[];
  addSoapReplace: SoapModuleApiReplaceItemsWithState = new SoapModuleApiReplaceItemsWithState();
  editSoapReplace: SoapModuleApiReplaceItemsWithState = new SoapModuleApiReplaceItemsWithState();
  apiRouteSubscription: Subscription;
  public displayDeleteConfirmationBox: boolean;
  public ChangeIdForDelete: number;
  apiIdFromUrl: number;
  public problemDetailEdit: ProblemDetail;
  public problemDetailsoapReplaceList: ProblemDetail;
  public kendoConsts: KendoConsts = new KendoConsts();
  private grid;


  ngOnInit() {
    this.apiRouteSubscription = this.route.params
      .subscribe((param: Params) => {
        this.soapReplaceList = null;
        this.displayDeleteConfirmationBox = false;
        this.apiIdFromUrl = param['apiid']
        this.getsoapReplace(this.apiIdFromUrl);
      });
  }


  //////////////////////////////////////

  public soapReplace(id: number): any {
    return this.soapReplaceList.find(x => x.id === id);
  }

  createFormGroup = dataItem =>
    new FormGroup({
      'itemRoute': new FormControl(dataItem.itemRoute),
      'replaceName': new FormControl(dataItem.replaceName)
    });


  public gridData: any[];
  public formGroup: FormGroup;
  private editedRowIndex: number;

  public state: State = {
    skip: 0,
    take: this.kendoConsts.defaultTakeCount,
    filter: {
      logic: 'and',
      filters: []
    }
  };

  private loadItems(): void {
    this.problemDetailEdit = null;
    this.problemDetailsoapReplaceList = null;
    this.dataStateChange(this.state);

  }


  public editHandler({ sender, rowIndex, dataItem }) {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {
      this.closeCurrentRow(sender);
      this.formGroup = this.createFormGroup(dataItem);
      this.editedRowIndex = rowIndex;
      sender.editRow(rowIndex, this.formGroup);
      this.grid = sender;
    }
  }

  public cancelHandler({ sender, rowIndex }) {
    this.closeCurrentRow(sender);
  }

  public saveHandler({ sender, rowIndex, formGroup, isNew, dataItem }): void {
    let isFormValid = (dataItem.itemRoute != "") && (dataItem.replaceName != ""); 
    if (isFormValid) {
      this.editSoapReplace = dataItem;
      this.onSaveChange(null);
      this.closeCurrentRow(sender);
    }
  }

  public removeHandler({ dataItem, rowIndex }): void {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      this.onDeleteSoapReplace(dataItem, rowIndex);
      this.loadItems();
    }
  }


  public pageChange(event: PageChangeEvent): void {
    this.state.skip = event.skip;
    this.loadItems();
  }

  public dataStateChange(state): void {
    this.state = state;
    let filteredApiList = this.soapReplaceList.filter(item => item.EntityStatus != EntityStatusEnum.Delete);
    this.gridData = process(cloneObject(filteredApiList), this.state) as any;
  }

  private closeCurrentRow(sender) {
    if (this.editedRowIndex >= 0) {
      sender.closeRow(this.editedRowIndex);
      this.editedRowIndex = undefined;
      this.formGroup = undefined;
      this.loadItems();
    }
  }

  //////////////////////////////////////


  public getIsComponentDirty(): boolean {
    return false;
  }

  constructor(private ApiService: ApiService, private router: Router, private route: ActivatedRoute, private toasterPara: ToastrService,
    private translateServiceParameter: LanguageManagerService) {
    super(toasterPara, translateServiceParameter);
  }

  onAddChange(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (isFormValid && !isEditMode) {
      this.addSoapReplace.EntityStatus = EntityStatusEnum.Add;
      let copy = cloneObject(this.addSoapReplace);
      this.soapReplaceList.push(copy);
      this.loadItems();
      form.reset();
      this.addSoapReplace = new SoapModuleApiReplaceItemsWithState();
    }
  }

  getsoapReplace(moduleApiId: number) {
    super.setIsLoading(true);
    this.ApiService.getSoapModuleApiReplaceItems(moduleApiId).subscribe(
      (response) => {
        this.soapReplaceList = null;
        if (response) {
          //this.cancelEditModel(response);
          this.soapReplaceList = response;
          this.loadItems();
        }
        super.setIsLoading(false);
      },
      (error) => {
        handleException(error, super.getToastr());
        super.setIsLoading(false);
      }
    );
  }

  submitAll() {
    let isEditMode = super.checkEditMode(this.editedRowIndex);
    if (!isEditMode) {

      //if (super.hasAnyEditModeItemInList(this.soapReplaceList)) {
      //  super.getToastr().error(super.getLanguageManager().getError_ThereIsARecordInEditMode());
      //  return;
      //}
      //else {
      this.problemDetailsoapReplaceList = null;
      super.setIsLoading(true);
      this.ApiService.updateSoapModuleApiReplaceItems(this.apiIdFromUrl, this.soapReplaceList)
        .subscribe((response) => {
          super.setIsLoading(false);
          super.getToastr().success("عملیات مورد نظر با موفقیت انجام شد.", "");
          this.getsoapReplace(this.apiIdFromUrl)
        }, (error) => {
          this.problemDetailsoapReplaceList = handleException(error, super.getToastr());
          super.setIsLoading(false);
        });
    }
  }

  //cancelEditModel(soapReplaceList) {
  //  soapReplaceList.forEach(obj => obj.isEditMode = false);
  //}

  //gotoEditMode(soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState) {
  //  super.resetEditModeForList(this.soapReplaceList);
  //  this.editSoapReplace = cloneObject(soapModuleApiReplaceItemsWithState);
  //  soapModuleApiReplaceItemsWithState.isEditMode = true;
  //}

  onDeleteSoapReplace(soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState, index: number) {
    if (soapModuleApiReplaceItemsWithState.id)
      this.soapReplace(soapModuleApiReplaceItemsWithState.id).EntityStatus = EntityStatusEnum.Delete;
      //soapModuleApiReplaceItemsWithState.EntityStatus = EntityStatusEnum.Delete;
    else
      this.soapReplaceList.splice(index, 1);
  }

  hotkeys(event) {
    if (event.keyCode === ConstItem.EscKeyCode) {
      //this.cancelEditModel(this.soapReplaceList);
      if (this.grid)
        this.closeCurrentRow(this.grid);
      //this.onNoConfirmClicked();
    }
  }

  //onSoapReplaceUpdateChange(soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState) {
  //  this.changeState(EntityStatusEnum.Update, soapModuleApiReplaceItemsWithState);
  //}

  //changeState(newState: EntityStatusEnum, soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState) {
  //  if (soapModuleApiReplaceItemsWithState.EntityStatus != EntityStatusEnum.Add && newState == EntityStatusEnum.Update)
  //    soapModuleApiReplaceItemsWithState.EntityStatus = newState;
  //}

  //cancelEditSoapReplace(soapModuleApiReplaceItemsWithState: SoapModuleApiReplaceItemsWithState) {
  //  soapModuleApiReplaceItemsWithState.isEditMode = false;
  //}

  onSaveChange(form: NgForm) {
    let isFormValid: boolean = validateForm(form);
    if (isFormValid) {
      if (this.editSoapReplace.id)
        this.editSoapReplace.EntityStatus = EntityStatusEnum.Update;
      updateListItem(this.soapReplaceList, this.editSoapReplace, this.editSoapReplace.uniqueRowId);
    }

  }

  //onNoConfirmClicked() {
  //  this.ChangeIdForDelete = 0;
  //  this.displayDeleteConfirmationBox = false;
  //}
}

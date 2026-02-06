import { NgForm } from "@angular/forms";
import { ProblemDetail } from "../models/problemDetail.model";
import { ToastrService } from 'ngx-toastr';
import { ReflectiveInjector } from '@angular/core';
import { PaginationConfiguration } from "../models/paginationConfiguration.model";
import { BaseModel } from "../models/base.Model";
import { ApiStepModel } from "../models/module/api/apiStep/apiStepModel";
import { environment } from "../../../environments/environment";
import { DeclareFunctionStmt } from "@angular/compiler";
import { ECalendarValue } from "ng2-jalali-date-picker";
import { Router, RouterModule } from "@angular/router";
import { BrtMediatorModel } from "../models/businessRule/brtMediator/brtMediatorModel";
import { State, toODataString } from "@progress/kendo-data-query";

export function getNewGuid() {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
    return v.toString(16);
  });
}

export function getUniqueId() {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
    return v.toString(16) + Math.floor(Math.random() * (10000)) + 1;;
  });
}

export function validateForm(form: NgForm) {
  if (form == undefined)
    return true;
  if (form.invalid) {
    for (let i in form.controls) {
      form.controls[i].markAsTouched();
    }
  }
  return form.valid;
}

export function isNullOrUndefined(input) {
  if (input === null || input === undefined)
    return true;
  return false;
}

export function isNullOrWhiteSpace(value) {

  if (value == null) return true;

  return value.replace(/\s/g, '').length == 0;
}

export function myToODataString(state: State) {
  var result = toODataString(state);
  result = result.replace(/nickname/g, "CIFAuthNickname");
  result = result.replace(/password/g, "CIFAuthPassword");
  result = result.replace(/isEnabled/g, "Enabled");
  result = result + "&$count=true";
  return result;
}

export function handleException(error: any, toaster: ToastrService): ProblemDetail {
  return handleExceptionInternal(error, toaster, false);
}

//This is not usefull more 
export function nSwaggHandleException(error: any, toaster: ToastrService): ProblemDetail {
  return handleExceptionInternal(error, toaster, true);
}

export function handleExceptionInternal(error: any, toaster: ToastrService, isNswag: boolean): ProblemDetail {

  if (environment.production == false)
    console.log(error);
  if (error == null) {
    return null;
  }

  let responseDetail: ProblemDetail = null;


  //if (isNswag === false) {
  //  responseDetail = error.json();
  //}
  //else {
  //  if (error.response != undefined)
  //    responseDetail = JSON.parse(error.response);
  //  else {
  //      responseDetail = null;
  //  }
  //}

  let problemDetail: ProblemDetail = null;
  //if (error.status == 401 && error.url.indexOf('login') < 0) {
  //  let hrefString = window.location.origin + "/login"; 
  //  //window.location.href = hrefString;
  //  responseDetail = error;
  //  //problemDetail = new ProblemDetail("Unauthorized", "Unauthorized", "", null, "Authorization Error", null);
  //  problemDetail = new ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail, responseDetail.errors,
  //    responseDetail.instance, responseDetail.status);
  //  toaster.error(problemDetail.getGeneralMessageBody(), problemDetail.getMessageTitle());
  //  //sessionStorage.removeItem('currentUser');
  //  return problemDetail;

  //}

  if (error.json != undefined) {
    responseDetail = error.json();
  }
  else {
    if (error.response != undefined)
      responseDetail = JSON.parse(error.response);
    else {
      if (error.error != undefined)
        responseDetail = error.error;
      else {
        if (error.status == 403)
          responseDetail = new ProblemDetail("Forbidden", "Forbidden", "کاربر دسترسی‌های لازم برای انجام این درخواست را ندارد", null, "Access Error", null)
        else
          responseDetail = null;
      }
    }
  }


  if (!responseDetail || responseDetail == null) {
    problemDetail = new ProblemDetail("can not connect to server.", "unknown", "", null, "Server Error", null);
  }
  else {
    problemDetail = new ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail, responseDetail.errors,
      responseDetail.instance, responseDetail.status);
  }
  toaster.error(problemDetail.getGeneralMessageBody(), problemDetail.getMessageTitle());
  return problemDetail;
}

export function handleExceptionOld(error: any, toaster: ToastrService): ProblemDetail {
  if (environment.production == false)
    console.log(error);
  let responseDetail: ProblemDetail = error.json();
  let problemDetail: ProblemDetail = null;
  if (!responseDetail || responseDetail == null) {
    problemDetail = new ProblemDetail("response can not cast to problem detail.", "unknown",

      ProblemDetail.getGlobalMessage(), null, "ClientError", null);
  }
  else {
    problemDetail = new ProblemDetail(responseDetail.title, responseDetail.type, responseDetail.detail,

      responseDetail.errors,
      responseDetail.instance, responseDetail.status);
  }
  toaster.error(problemDetail.getGeneralMessageBody(), problemDetail.getMessageTitle());
  return problemDetail;
}


export function getPaginationConfiguration(id: string, itemPerPage: number, maxSize: number, directionLinks: boolean) {

  let config: PaginationConfiguration = new PaginationConfiguration();
  config.config = {
    id: id,
    itemsPerPage: itemPerPage,
    currentPage: 1
  }
  config.labels = {
    previousLabel: 'قبلی',
    nextLabel: 'بعدی',
    screenReaderPaginationLabel: '',
    screenReaderPageLabel: '',
    screenReaderCurrentLabel: ''
  }
  config.directionLinks = directionLinks;
  config.maxSize = maxSize;
  config.responsive = true;
  config.autoHide = false;
  config.filter = '';
  return config;
}

export function sortByIdDescending(list: BaseModel[]) {
  if (list && list.length > 0) {
    list.sort(function (a, b) {
      if (a.id > b.id)
        return -1;
      else if (a.id < b.id)
        return 1;
      else
        return 0;
    });
  }
}

export function sortByStepAscending(list: ApiStepModel[]) {
  if (list && list.length > 0) {
    list.sort(function (a, b) {
      if (a.step > b.step)
        return 1;
      else if (a.step < b.step)
        return -1;
      else
        return 0;
    });
  }
}

export function sortBrtMediatorByStepAscending(list: BrtMediatorModel[]) {
  if (list && list.length > 0) {
    list.sort(function (a, b) {
      if (a.step > b.step)
        return 1;
      else if (a.step < b.step)
        return -1;
      else
        return 0;
    });
  }
}


export function sortByRowNumberDescending(list: BaseModel[]) {
  if (list) {
    list.sort(function (a, b) {
      if (a.rowNumber > b.rowNumber)
        return -1;
      else if (a.rowNumber < b.rowNumber)
        return 1;
      else
        return 0;
    });
  }
}

export function generateRowNumber(list: BaseModel[]) {
  if (list) {
    let rowNum = 1;
    list.forEach(obj => obj.rowNumber = rowNum++);
  }
}

export function generateRowNumberAny(list: any[]) {
  if (list) {
    let rowNum = 1;
    list.forEach(obj => obj.rowNumber = rowNum++);
  }
}


export function cloneObject(myObject: any) {
    return JSON.parse(JSON.stringify(myObject));
}

export function updateListItem(list, newItem, rowIdTofind) {
  let i = -1;
  let itemToUpdate = list.forEach(function (x, index) {
    if (x.uniqueRowId === rowIdTofind) {
      i = index;
    }
  });
  newItem.isEditMode = false;
  list[i] = cloneObject(newItem);
}

export function getItemFromList(list, rowIdTofind): any {
  let item = null;
  let itemToUpdate = list.forEach(function (x, index) {
    if (x.uniqueRowId === rowIdTofind) {
      item = x;
    }
  });
  return item;
}


export function isListEmpty(list: any[]): boolean {
  return !list || list.length <= 0;
}

export const datePickerConfig = {
  "returnedValueType": ECalendarValue.String
}

export function decodeUtf8(arrayBuffer) {
  var result = "";
  var i = 0;
  var c = 0;
  var c1 = 0;
  var c2 = 0;
  var c3 = 0;

  var data = new Uint8Array(arrayBuffer);

  // If we have a BOM skip it
  if (data.length >= 3 && data[0] === 0xef && data[1] === 0xbb && data[2] === 0xbf) {
    i = 3;
  }

  while (i < data.length) {
    c = data[i];

    if (c < 128) {
      result += String.fromCharCode(c);
      i++;
    } else if (c > 191 && c < 224) {
      if (i + 1 >= data.length) {
        throw "UTF-8 Decode failed. Two byte character was truncated.";
      }
      c2 = data[i + 1];
      result += String.fromCharCode(((c & 31) << 6) | (c2 & 63));
      i += 2;
    } else {
      if (i + 2 >= data.length) {
        throw "UTF-8 Decode failed. Multi byte character was truncated.";
      }
      c2 = data[i + 1];
      c3 = data[i + 2];
      result += String.fromCharCode(((c & 15) << 12) | ((c2 & 63) << 6) | (c3 & 63));
      i += 3;
    }
  }
  return result;
}

export function getClassProperty(component: any, property: string = "state") {

  //if (component.constructor["name"] != null)
  //  return component.constructor["name"].replace("Component", "").concat("_" + property);
  //else
  //  return component.toString().concat("_" + property);
  //console.log("alireza", component);

  let defaultName = component.constructor.name.replace("Component", "");

  if (component.componentName != null)
    return component.componentName.concat("_" + property + "_state");
  else if (defaultName != null)
    return defaultName.concat("_" + property + "_state");
  else
    return "_" + property + "_state";

}

export function setState(component: any, property: string = "state") {
  let currentState: string = sessionStorage.getItem(getClassProperty(component, property));
  //console.log("In setState Function", "state :" + currentState, "component:" + component.toString(), "ClassProperty:" + getClassProperty(component, property), component);
  if (currentState && !(currentState === null) && !(currentState === undefined) && !isNullOrWhiteSpace(currentState) && (currentState.toString() != 'undefined')) {
    {
      //console.log("If currentState : ", currentState)
      component[property] = JSON.parse(currentState);
    }
  }
}

export function saveState(component: any, property: string = "state") {
  //console.log("In saveState Function", "component:" + component.toString(), "ClassProperty:" + getClassProperty(component, property), component);
  if (component.router && component.router.url && (component.router.url.indexOf("home") > -1 || component.router.url.indexOf("login") > -1))
    return; 

  sessionStorage.setItem(getClassProperty(component, property), JSON.stringify(component[property]));
}

export function clearState() {
  let list: string[] = [];
  console.log("sessionStorage=", sessionStorage.length);
  for (var i = 0; i < sessionStorage.length; i++) {
    console.log("key=", i, sessionStorage.key(i));
    if (sessionStorage.key(i).indexOf("_State") > -1 || sessionStorage.key(i).indexOf("_state") > -1) {
      list.push(sessionStorage.key(i));
    }
  }

  for (var i = 0; i < list.length; i++) {
    sessionStorage.removeItem(list[i]);
  }
}

export function showState() {
  let list: string[] = [];
  console.log("sessionStorage=", sessionStorage.length);
  for (var i = 0; i < sessionStorage.length; i++) {
    console.log("ShowState", "key=", i, sessionStorage.key(i), sessionStorage.getItem(sessionStorage.key(i)));
  }
}

export function ipRangeCalculation(endIp: string, currentIp: string, rangeIps: string[]) {
  if (currentIp == endIp) {
    rangeIps.push(currentIp);
    return;
  }

  rangeIps.push(currentIp);
  let plusedIp = ipPlusCalculation(currentIp);
  ipRangeCalculation(endIp, plusedIp, rangeIps);
}

export function ipPlusCalculation(ip: string) {
  let splited = ip.split('.');
  let part1 = Number.parseInt(splited[0]);
  let part2 = Number.parseInt(splited[1]);
  let part3 = Number.parseInt(splited[2]);
  let part4 = Number.parseInt(splited[3]);
  if (part4 < 255)
    return `${part1}.${part2}.${part3}.${part4 + 1}`;
  else if (part3 < 255)
    return `${part1}.${part2}.${part3 + 1}.${1}`;
  else if (part2 < 255)
    return `${part1}.${part2 + 1}.${1}.${1}`;
  else if (part1 < 255)
    return `${part1 + 1}.${1}.${1}.${1}`;
}




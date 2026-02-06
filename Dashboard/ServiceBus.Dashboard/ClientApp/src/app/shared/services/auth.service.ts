//import { Injectable, OnInit } from '@angular/core';
//import { Observable } from "rxjs/Observable";
////import { UserManager, UserManagerSettings, User, WebStorageStateStore, CordovaIFrameNavigator, CordovaPopupNavigator } from 'oidc-client';
////import * as Oidc from 'oidc-client';
//import { Router } from '@angular/router';

//@Injectable()
//export class AuthService {


 
//}

//export function getClientSettings(isMobileConfig: boolean): UserManagerSettings {

//  // authority: 'http://10.100.8.29:12250',

//  if (!isMobileConfig) {

//    return {
//      authority: 'http://10.100.0.204:12202',
//      client_id: '8-AngularApp',
//      response_type: "id_token token",
//      scope: "profile openid oauth private_corporate oauth_permission",
//      loadUserInfo: false,
//      post_logout_redirect_uri: window.location.origin + '/index.html',
//      redirect_uri: 'http://localhost:4200/oauth-callback',
//    };
//  }
//  else
//    return {
//      authority: 'http://10.100.0.204:12202',
//      client_id: '8-AngularApp',
//      response_type: "id_token token",
//      scope: "profile openid oauth private_corporate oauth_permission",
//      loadUserInfo: false,
//      automaticSilentRenew: true,
//      post_logout_redirect_uri: 'http://index.html',
//      popup_redirect_uri: 'http://oauth-callback',
//      includeIdTokenInSilentRenew: true,
//      redirectNavigator: 'http://oauth-callback',
//      silent_redirect_uri: 'http://oauth-callback',
//      popupNavigator: new Oidc.CordovaPopupNavigator(),
//      iframeNavigator: new Oidc.CordovaIFrameNavigator()
//    };
//}



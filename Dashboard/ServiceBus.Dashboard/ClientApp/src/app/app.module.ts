import { BrowserModule } from '@angular/platform-browser';
import { NgModule, Injector } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { ToastrModule } from 'ngx-toastr';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { LoadingModule } from 'ngx-loading';
import { AppComponent } from './app.component';
import { HttpModule } from '@angular/http';
import { BaseService } from './shared/services/base.service';
import { NgxPaginationModule } from 'ngx-pagination';
import { SharedDataService } from './shared/sharedData.service';
import { ClipboardModule } from 'ngx-clipboard';
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { HttpLoaderFactory } from './shared/factory/translateLoader';
import { HttpClient } from '@angular/common/http';
import { PendingChangesGuardComponent } from './shared/services/pendingChangesGuard.component';
//import { API_BASE_URL } from './services';
import { TokenInterceptor } from './TokenInterceptor'
import { environment } from '../environments/environment';
import { EsbModule } from './ESB/esb.module';
import { ComponentRouteModule } from './ESB/Components/component.routes';
import { ComponentModule } from './ESB/Components/component.module';
import { MODULE_ROUTES } from './app.routes';
import { SharedModule } from './shared/shared.module';
import { JalaliPipe } from './shared/pipes/jalaliDate.pipe';
import {DropDownsModule} from '@progress/kendo-angular-dropdowns';

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule.withServerTransition({ appId: 'ng-cli-universal' }),
    HttpClientModule,
    ComponentModule,
    BrowserAnimationsModule,
    FormsModule,
    HttpModule,
    RouterModule,
    ClipboardModule,
    EsbModule,
    SharedModule,
    RouterModule.forRoot(MODULE_ROUTES, { useHash: true }),
    ToastrModule.forRoot({
      autoDismiss: true,
      maxOpened: 1,
      timeOut: 9000,
      preventDuplicates: true,
      positionClass: 'toast-top-center'
    }),
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      }
    }),
    DropDownsModule

  ],
  providers: [
    BaseService,
    SharedDataService,
    PendingChangesGuardComponent,
    HttpClientModule,
    JalaliPipe,
    { provide: HTTP_INTERCEPTORS, useClass: TokenInterceptor, multi: true },
    //{ provide: API_BASE_URL, useValue: environment.applicationServiceUrl }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }

/// <reference path="../../shared/directives/grid-context-menu.component.ts" />
import { BrowserModule } from '@angular/platform-browser';
import { NgMultiSelectDropDownModule } from 'ng-multiselect-dropdown';
import { NgModule, NO_ERRORS_SCHEMA } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { RouterModule } from '@angular/router';
import { ToastrModule } from 'ngx-toastr';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { LoadingModule } from 'ngx-loading';
import { HttpModule } from '@angular/http';
import { NgxPaginationModule } from 'ngx-pagination';
import { ClipboardModule } from 'ngx-clipboard';
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { HttpClient } from '@angular/common/http';
import { CommonModule, Location } from '@angular/common';
import { HomeComponent } from './home/home.component';
import { CustomerComponent } from './customer/customerList/customer.component';
import { ClientListComponent } from './client/clientList/clientList.component';
import { FileContentDisplayDirective } from '../../shared/directives/fileContentDisplay.directive';
import { ApiComponent } from './modules/modulesApi/apiList/api.component';
import { ModuleHeaderComponent } from './modules/moduleHeaders/moduleHeader.component';
import { ModuleEndPointComponent } from './modules/moduleEndPoint/moduleEndPoint.component';
import { ModuleComponent } from './modules/moduleList/module.component';
import { RoleComponent } from './role/roleList/role.component';
import { ApiStepComponent } from "./modules/modulesApi/apiSteps/apiStepsList/apiStep.component";
import { ApiRegexComponent } from "./modules/modulesApi/apiRegex/apiRegexList/apiRegex.component";
import { RegexRollComponent } from './regexRolls/regexRollList/regexRoll.component';
import { RegexComponent} from './mediators/mediatorRegex/mediatorRegexList/regex.component';
import { EndpointComponent } from './endpoints/endpointList/endpoint.component';
import { MediatorComponent } from './mediators/mediatorList/mediator.component';
import { CustomerClientsComponent } from './client/customerClients/customerClients.component';
import { CompareComponent } from './modules/modulesApi/compareApi/compare.component';
import { ChangeComponent } from './modules/modulesApi/changeApi/change.component';
import { SubscriptionApiRulesComponent } from './subscription/subscriptionApiRules/subscriptionApiRules.component';
import { SubscriptionApisComponent } from './subscription/subscriptionApis/subscriptionApis.component';
import { SubscriptionViewerComponent } from '../../shared/controls/subscriptionViewer/subscriptionViewer.component';
import { SubscriptionComponent } from './subscription/subscriptionList/subscription.component';
import { SubcriptionEndpointsComponent } from './subscription/subcriptionEndpoints/subcriptionEndpoints.component';
import { SubscriptionIpLimitationComponent } from './subscription/subscriptionIpLimitation/subscriptionIpLimitation.component';
import { BaseService } from '../../shared/services/base.service';
import { ComponentRouteModule } from './component.routes';
import { CustomerService } from './customer/customer.service';
import { ClientService } from './client/client.service';
import { RoleService } from './role/role.service';
import { ModuleService } from './modules/module.service';
import { ApiStepService } from './modules/modulesApi/apiSteps/apiStep.service';
import { ApiRegexService } from './modules/modulesApi/apiRegex/apiRegex.service';
import { ApiService } from './modules/modulesApi/api.service';
import { SubscriptionService } from './subscription/subscription.service';
import { SharedDataService } from '../../shared/sharedData.service';
import { LanguageManagerService } from '../../shared/services/languageManager.service';
import { CustomerManagment } from './customer/customer.management';
import { AccountService } from './account/account.service';
import { ClientManagment } from './client/client.management';
import { RoleManagment } from './role/role.management';
import { RegexRollManagment } from './regexRolls/regexRoll.management';
import { ModuleManagment } from './modules/module.management';
import { EndpointManagment } from './endpoints/endpoint.management';
import { MediatorManagment } from './mediators/mediator.management';
import { SubscriptionManagement } from './subscription/subscription.management';
import { PendingChangesGuardComponent } from '../../shared/services/pendingChangesGuard.component';
import { AuthGuardService } from '../../shared/services/auth-guard.service';
//import { AuthService } from '../../shared/services/auth.service';
import { SharedModule } from '../../shared/shared.module';
import { InvoiceListComponent } from './invoice/invoiceList/invoiceList.component';
import { CreateInvoiceComponent } from './invoice/createInvoice/createInvoice.component';
import { MenuComponent } from '../../shared/template/menu/menu.component';
import { ModalComponent } from '../../shared/controls/modal/modal.component';
import { TextDisplay } from '../../shared/pipes/textDisplay.pipe';
import { HideDeletedItemsPipe } from '../../shared/pipes/hideDeletedItems.pipe';
import { JalaliPipe } from '../../shared/pipes/jalaliDate.pipe';
import { DpDatePickerModule } from 'ng2-jalali-date-picker';
import { EscapeHtmlPipe } from '../../shared/pipes/keepHTML.pipe';
import { PriceCreateComponent } from './prices/priceCreate/priceCreate.component';
import { PriceListComponent } from './prices/priceList/priceList.component';
import { InvoiceStatePipe } from '../../shared/pipes/invoiceState.pipe';
import { EsbStatusComponent } from './esbStatus/esbStatus.component';
import { EsbStatusService } from './esbStatus/esbStatus.service';
import { PreInvoiceComponent } from './invoice/preInvoice/preInvoice.component';
import { GridModule, ExcelModule, PDFModule } from '@progress/kendo-angular-grid';
import { ButtonsModule } from '@progress/kendo-angular-buttons';
import { DropDownListModule } from '@progress/kendo-angular-dropdowns';
import { PopupModule } from '@progress/kendo-angular-popup';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { GridContextMenuComponent } from '../../shared/directives/grid-context-menu.component';
import { UserManagementComponent } from './account/userManagement/userManagement.component';
import { DropDownsModule } from '@progress/kendo-angular-dropdowns';
import { ChangeAccountInfoComponent } from './account/changeAccountInfo/changeAccountInfo.component';
import { ResetPasswordComponent } from './account/resetPassword/resetPassword.component';
import { SubscriptionGroupRulesComponent } from './subscription/subscriptionGroupRules/subscriptionGroupRules.component';
import { InvoiceService } from './invoice/Invoice.service';
import { ResultMessageComponent } from './resultMessage/resultMessageList/resultMessage.component';
import { ResultMessageService } from './resultMessage/resultMessage.service';
import { ResultMessageManagement } from './resultMessage/resultMessage.management';
import { ModuleMsgMappingComponent } from './modules/moduleMsgMapping/moduleMsgMapping.component';
import { PasswordDisplay } from '../../shared/pipes/passwordDisplay.pipe';
import { EndpointService } from './endpoints/endpoint.service';
import { MediatorService } from './mediators/mediator.service';
import { RegexRollService } from './regexRolls/regexRoll.service';
import { RegexService } from './mediators/regex.service';
import { MediatorApiComponent } from './mediators/mediatorApiList/mediatorApi.component';
import { MsgMappingService } from './msgMapping/msgMapping.service';
import { MsgMappingManagement } from './msgMapping/msgMapping.management';
import { MsgMappingComponent } from './msgMapping/msgMappingList/msgMapping.component';
import { ClientInfoServiceMappingComponent } from './clientInfoServiceMapping/clientInfoServiceMappingList/clientInfoServiceMapping.component';
import { ClientInfoServiceMappingManagement } from './clientInfoServiceMapping/clientInfoServiceMapping.management';
import { ClientInfoServiceMappingService } from './clientInfoServiceMapping/clientInfoServiceMapping.service';
import { ClientInfoAccessService } from './clientInfoAccess/clientInfoAccess.service';
import { ClientInfoAccessManagement } from './clientInfoAccess/clientInfoAccess.management';
import { ClientInfoAccessComponent } from './clientInfoAccess/clientInfoAccessList/clientInfoAccess.component';
import { ClientInfoAccessDetailComponent } from './clientInfoAccess/clientInfoAccessDetail/clientInfoAccessDetail.component';
import { SSOClientComponent } from './client/ssoClient/ssoClient.component';
import { ScopeComponent } from './scope/scopeList/scope.component';
import { ScopeManagement } from './scope/scope.management';
import { ScopeService } from './scope/scope.service';
import { ScopeModuleApisComponent } from './scope/scopeModuleApis/scopeModuleApis.component';
import { ClientIpComponent } from './client/clientIp/clientIp.component';
import { BrtDetailComponent } from './businessRule/brtDetail/brtDetail.component';
import { BusinessRuleTemplateComponent } from './businessRule/businessRuleTemplateList/businessRuleTemplate.component';
import { BusinessRuleService } from './businessRule/businessRule.service';
import { BusinessRuleManagement } from './businessRule/businessRule.management';
import { ApiInputOutputTypeService } from './modules/modulesApi/apiInputOutputTypes/apiInputOutputType.service';
import { ApiInputOutputTypeComponent } from './modules/modulesApi/apiInputOutputTypes/apiInputOutputTypesList/apiInputOutputType.component';
import { BusinessRuleListComponent } from './businessRule/businessRuleList/businessRuleList.component';
import { BrtPropType_OperatorComponent } from './businessRule/brtPropType_Operator/brtPropType_Operator.component';
import { BusinessRuleItemComponent } from './businessRule/businessRuleItem/businessRuleItem.component';
import { ApiCacheItemService } from './modules/modulesApi/apiCacheItems/apiCacheItem.service';
import { ApiCacheItemComponent } from './modules/modulesApi/apiCacheItems/apiCacheItemList/apiCacheItem.component';
import { AppSettingComponent } from './appSettings/appSettingList/appSetting.component';
import { AppSettingManagment } from './appSettings/appSetting.management';
import { AppSettingService } from './appSettings/appSetting.service';
import { ApiAppSettingComponent } from './modules/modulesApi/apiAppSettings/apiAppSettingsList/apiAppSetting.component';
import { StaticValueManagment } from './staticValue/staticValue.management';
import { StaticValueService } from './staticValue/staticValue.service';
import { StaticValueComponent } from './staticValue/staticValueList/staticValue.component';
import { AMQueueComponent } from './aMQueues/aMQueueList/aMQueue.component';
import { AMQueueManagment } from './aMQueues/aMQueue.management';
import { AMQueueService } from './aMQueues/aMQueue.service';
import { BusinessRuleApiSubscriptionComponent } from './businessRule/businessRuleApiSubscriptionList/businessRuleApiSubscription.component';
import { EventBusTopicManagement } from './eventBusTopic/eventBusTopic.management';
import { EventBusTopicService } from './eventBusTopic/eventBusTopic.service';
import { EventBusTopicComponent } from './eventBusTopic/eventBusTopicList/eventBusTopic.component';
import { EventBusTopicModuleApisComponent } from './eventBusTopic/eventBusTopicModuleApis/eventBusTopicModuleApis.component';
import { DeploymentListComponent } from './deployment/deloymentList/deploymentList.component';
import { DeploymentService } from './deployment/deployment.service';
import { DeploymentManagement } from './deployment/deployment.management';
import { ThrottleService } from './throttle/throttle.service';
import { ThrottleComponent } from './throttle/throttleList/throttle.component';
import { ThrottleManagment } from './throttle/throttle.management';
import { ClientAccountComponent } from './client/clientAccount/clientAccount.component';
import { CurrentCircuitBreakerStateComponent } from './circuitBreaker/currentCircuitBreakerState/currentCircuitBreakerState.component';
import { CircuitbreakeStateChangeHistoryComponent } from './circuitBreaker/circuitbreakeStateChangeHistory/circuitbreakeStateChangeHistory.component';
import { CircuitBreakerManagment } from './circuitBreaker/circuitBreaker.management';
import { CircuitBreakerService } from './circuitBreaker/circuitBreaker.service';
import { ClientBusinessRuleAccessComponent } from './client/clientBusinessRuleAccess/clientBusinessRuleAccess.component';
import { QueueExecutorZoneListComponent } from './queueExecutorZone/queueExecutorZoneList/queueExecutorZoneList.component';
import { QueueExecutorZoneService } from './queueExecutorZone/queueExecutorZone.service';
import { QueueExecutorZoneManagement } from './queueExecutorZone/queueExecutorZone.management';
import { ZoneTypeEnum } from '../../shared/models/enum/zoneType.enum';
import { PayaContradictionListComponent } from './contradiction/payaContradictionList/payaContradictionList.component';
import { ContradictionalService } from './contradiction/contradiction.service';
import { SatnaContradictionListComponent } from './contradiction/satnaContradictionList/satnaContradictionList.component';
import { SatnaSuccessContradictionListComponent } from './contradiction/satnaSuccessContradictionList/satnaSuccessContradictionList.component';
import { PayaSuccessContradictionListComponent } from './contradiction/payaSuccessContradictionList/payaSuccessContradictionList.component';
import { CacheToolsService } from './cacheTools/cacheTools.service';
import { CacheToolsCommonPatternComponent } from './cacheTools/commonPatternTools/commonPatternTools.component';
import { HeadersComponent } from './headers/headersList/headers.component';
import { StepViewerComponent } from '../../shared/controls/stepViewer/stepViewer.component';
import { IssueDocumentContradictionListComponent } from './contradiction/issueDocumentContradictionList/issueDocumentContradictionList.component';
import { SiaghContradictionListComponent } from './contradiction/siaghContradictionList/siaghContradictionList.component';
import { FileObjectListComponent } from './fileObjectStorage/fileObjectList/fileObjectList.component';
import { FileObjectStorageService } from './fileObjectStorage/fileObjectStorage.service';
import { TransactionsFailedToProcessOverQueueComponent } from './transactionsFailedToProcessOverQueue/transactionsFailedToProcessOverQueueList/transactionsFailedToProcessOverQueue.component';
import { TransactionsFailedToProcessOverQueueService } from './transactionsFailedToProcessOverQueue/transactionsFailedToProcessOverQueue.service';
import { WorkflowOverviewComponent } from './workflow/overview/overview.component';
import { WorkflowService } from './workflow/workflow.service';
import { AdminRoleComponent } from './role/adminRoleList/adminRole.component';
import { CardTransferContradictionListComponent } from './contradiction/cardTransferContradictionList/cardTransferContradictionList.component';
import { CardTransferSuccessContradictionListComponent } from './contradiction/cardTransferSuccessContradictionList/cardTransferSuccessContradictionList.component';


@NgModule({
  declarations: [
    HomeComponent,
    CustomerComponent,
    ClientListComponent,
    ClientAccountComponent,
    ClientIpComponent,
    FileContentDisplayDirective,
    ApiComponent,
    ModuleHeaderComponent,
    ModuleEndPointComponent,
    ModuleComponent,
    RoleComponent,
    AdminRoleComponent,
    ApiStepComponent,
    ApiInputOutputTypeComponent,
    ApiRegexComponent,
    RegexRollComponent,
    MediatorComponent,
    MediatorApiComponent,
    EndpointComponent,
    RegexComponent,
    CustomerClientsComponent,
    SSOClientComponent,
    CompareComponent,
    ChangeComponent,
    SubscriptionApiRulesComponent,
    SubscriptionApisComponent,
    SubscriptionViewerComponent,
    SubscriptionComponent,
    SubcriptionEndpointsComponent,
    SubscriptionIpLimitationComponent,
    PriceCreateComponent,
    PriceListComponent,
    InvoiceListComponent,
    CreateInvoiceComponent,
    MenuComponent,
    ModalComponent,
    TextDisplay,
    PasswordDisplay,
    HideDeletedItemsPipe,
    EscapeHtmlPipe,
    InvoiceStatePipe,
    EsbStatusComponent,
    PreInvoiceComponent,
    GridContextMenuComponent,
    UserManagementComponent,
    ChangeAccountInfoComponent,
    ResetPasswordComponent,
    SubscriptionGroupRulesComponent,
    ModuleMsgMappingComponent,
    ResultMessageComponent,
    MsgMappingComponent,
    ClientInfoServiceMappingComponent,
    ClientInfoAccessComponent,
    ClientInfoAccessDetailComponent,
    ScopeComponent,
    ScopeModuleApisComponent,
    BusinessRuleTemplateComponent,
    BrtDetailComponent,
    BusinessRuleListComponent,
    BrtDetailComponent,
    BrtPropType_OperatorComponent,
    BusinessRuleListComponent,
    BusinessRuleItemComponent,
    ApiCacheItemComponent,
    AppSettingComponent,
    ApiAppSettingComponent,
    StaticValueComponent,
    AMQueueComponent,
    BusinessRuleApiSubscriptionComponent,
    EventBusTopicComponent,
    EventBusTopicModuleApisComponent,
    DeploymentListComponent,
    ThrottleComponent,
    CircuitbreakeStateChangeHistoryComponent,
    CurrentCircuitBreakerStateComponent,
    ClientBusinessRuleAccessComponent,
    QueueExecutorZoneListComponent,
    PayaContradictionListComponent,
    SatnaContradictionListComponent,
    PayaSuccessContradictionListComponent,
    SatnaSuccessContradictionListComponent,
    IssueDocumentContradictionListComponent,
    SiaghContradictionListComponent,
    CacheToolsCommonPatternComponent,
    FileObjectListComponent,
    HeadersComponent,
    StepViewerComponent,
    TransactionsFailedToProcessOverQueueComponent,
    WorkflowOverviewComponent,
    CardTransferContradictionListComponent,
    CardTransferSuccessContradictionListComponent,
 
  ],
  imports: [
    SharedModule,
    CommonModule,
    RouterModule,
    LoadingModule,
    FormsModule,
    ComponentRouteModule,
    NgxPaginationModule,
    DpDatePickerModule,
    GridModule,
    ExcelModule,
    PDFModule,
    ButtonsModule,
    LoadingModule,
    ClipboardModule,
    DropDownListModule,
    PopupModule,
    InputsModule,
    NgMultiSelectDropDownModule.forRoot(),
    DropDownsModule
  ],
  providers: [
    BaseService,
    CustomerService,
    ClientService,
    RoleService,
    EndpointService,
    MediatorService,
    RegexService,
    RegexRollService,
    ModuleService,
    ApiService,
    ApiStepService,
    ApiInputOutputTypeService,
    ApiRegexService,
    SubscriptionService,
    SharedDataService,
    LanguageManagerService,
    CustomerManagment,
    ClientManagment,
    RoleManagment,
    SubscriptionManagement,
    MediatorManagment,
    EndpointManagment,
    ModuleManagment,
    RegexRollManagment,
    PendingChangesGuardComponent,
    AuthGuardService,
    //AuthService,
    Location,
    EsbStatusService,
    InvoiceService,
    AccountService,
    ResultMessageService,
    ResultMessageManagement,
    MsgMappingService,
    MsgMappingManagement,
    ClientInfoServiceMappingService,
    ClientInfoServiceMappingManagement,
    ClientInfoAccessService,
    ClientInfoAccessManagement,
    ScopeService,
    ScopeManagement,
    EventBusTopicService,
    EventBusTopicManagement,
    BusinessRuleService,
    BusinessRuleManagement,
    ApiCacheItemService,
    AppSettingManagment,
    AppSettingService,
    StaticValueManagment,
    StaticValueService,
    AMQueueManagment,
    AMQueueService,
    DeploymentService,
    DeploymentManagement,
    ThrottleService,
    ThrottleManagment,
    CircuitBreakerService,
    CircuitBreakerManagment,
    QueueExecutorZoneManagement,
    QueueExecutorZoneService,
    ZoneTypeEnum,
    ContradictionalService,
    CacheToolsService,
    FileObjectStorageService,
    TransactionsFailedToProcessOverQueueService,
    WorkflowService,
  ],
})
export class ComponentModule { }

import { NgModule } from '@angular/core';
import { CommonModule, HashLocationStrategy, LocationStrategy } from '@angular/common';
import { BrowserModule } from '@angular/platform-browser';
import { Routes, RouterModule } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { CustomerComponent } from './customer/customerList/customer.component';
import { CustomerClientsComponent } from './client/customerClients/customerClients.component';
import { ClientListComponent } from './client/clientList/clientList.component';
import { ModuleComponent } from './modules/moduleList/module.component';
import { RoleComponent } from './role/roleList/role.component';
import { RegexRollComponent } from './regexRolls/regexRollList/regexRoll.component';
import { MediatorComponent } from './mediators/mediatorList/mediator.component';
import { EndpointComponent } from './endpoints/endpointList/endpoint.component';
import { ApiStepComponent } from './modules/modulesApi/apiSteps/apiStepsList/apiStep.component';
import { ApiRegexComponent } from './modules/modulesApi/apiRegex/apiRegexList/apiRegex.component';
import { ApiComponent } from './modules/modulesApi/apiList/api.component';
import { ModuleHeaderComponent } from './modules/moduleHeaders/moduleHeader.component';
import { ModuleEndPointComponent } from './modules/moduleEndPoint/moduleEndPoint.component';
import { CompareComponent } from './modules/modulesApi/compareApi/compare.component';
import { ChangeComponent } from './modules/modulesApi/changeApi/change.component';
import { SubscriptionApiRulesComponent } from './subscription/subscriptionApiRules/subscriptionApiRules.component';
import { SubscriptionComponent } from './subscription/subscriptionList/subscription.component';
import { SubscriptionApisComponent } from './subscription/subscriptionApis/subscriptionApis.component';
import { SubcriptionEndpointsComponent } from './subscription/subcriptionEndpoints/subcriptionEndpoints.component';
import { SubscriptionIpLimitationComponent } from './subscription/subscriptionIpLimitation/subscriptionIpLimitation.component';
import { AuthGuardService } from '../../shared/services/auth-guard.service';
import { PendingChangesGuardComponent } from '../../shared/services/pendingChangesGuard.component';
import { InvoiceListComponent } from './invoice/invoiceList/invoiceList.component';
import { CreateInvoiceComponent } from './invoice/createInvoice/createInvoice.component';
import { PriceListComponent } from './prices/priceList/priceList.component';
import { PriceCreateComponent } from './prices/priceCreate/priceCreate.component';
import { EsbStatusComponent } from './esbStatus/esbStatus.component';
import { PreInvoiceComponent } from './invoice/preInvoice/preInvoice.component';
import { UserManagementComponent } from './account/userManagement/userManagement.component';
import { ChangeAccountInfoComponent } from './account/changeAccountInfo/changeAccountInfo.component';
import { ResetPasswordComponent } from './account/resetPassword/resetPassword.component';
import { SubscriptionGroupRulesComponent } from './subscription/subscriptionGroupRules/subscriptionGroupRules.component';
import { ResultMessageComponent } from './resultMessage/resultMessageList/resultMessage.component';
import { ModuleMsgMappingComponent } from './modules/moduleMsgMapping/moduleMsgMapping.component';
import { RegexComponent } from './mediators/mediatorRegex/mediatorRegexList/regex.component';
import { MediatorApiComponent } from './mediators/mediatorApiList/mediatorApi.component';
import { MsgMappingComponent } from './msgMapping/msgMappingList/msgMapping.component';
import { ClientInfoServiceMappingComponent } from './clientInfoServiceMapping/clientInfoServiceMappingList/clientInfoServiceMapping.component';
import { ClientInfoAccessComponent } from './clientInfoAccess/clientInfoAccessList/clientInfoAccess.component';
import { ClientInfoAccessDetailComponent } from './clientInfoAccess/clientInfoAccessDetail/clientInfoAccessDetail.component';
import { SSOClientComponent } from './client/ssoClient/ssoClient.component';
import { ScopeComponent } from './scope/scopeList/scope.component';
import { ScopeModuleApisComponent } from './scope/scopeModuleApis/scopeModuleApis.component';
import { ClientIpComponent } from './client/clientIp/clientIp.component';
import { BrtDetailComponent } from './businessRule/brtDetail/brtDetail.component';
import { BusinessRuleTemplateComponent } from './businessRule/businessRuleTemplateList/businessRuleTemplate.component';
import { ApiInputOutputTypeComponent } from './modules/modulesApi/apiInputOutputTypes/apiInputOutputTypesList/apiInputOutputType.component';
import { BusinessRuleListComponent } from './businessRule/businessRuleList/businessRuleList.component';
import { BrtPropType_OperatorComponent } from './businessRule/brtPropType_Operator/brtPropType_Operator.component';
import { BusinessRuleItemComponent } from './businessRule/businessRuleItem/businessRuleItem.component';
import { ApiCacheItemComponent } from './modules/modulesApi/apiCacheItems/apiCacheItemList/apiCacheItem.component';
import { AppSettingComponent } from './appSettings/appSettingList/appSetting.component';
import { ApiAppSettingComponent } from './modules/modulesApi/apiAppSettings/apiAppSettingsList/apiAppSetting.component';
import { StaticValueComponent } from './staticValue/staticValueList/staticValue.component';
import { AMQueueComponent } from './aMQueues/aMQueueList/aMQueue.component';
import { BusinessRuleApiSubscriptionComponent } from './businessRule/businessRuleApiSubscriptionList/businessRuleApiSubscription.component';
import { EventBusTopicComponent } from './eventBusTopic/eventBusTopicList/eventBusTopic.component';
import { EventBusTopicModuleApisComponent } from './eventBusTopic/eventBusTopicModuleApis/eventBusTopicModuleApis.component';
import { DeploymentListComponent } from './deployment/deloymentList/deploymentList.component';
import { ThrottleComponent } from './throttle/throttleList/throttle.component';
import { ClientAccountComponent } from './client/clientAccount/clientAccount.component';
import { CurrentCircuitBreakerStateComponent } from './circuitBreaker/currentCircuitBreakerState/currentCircuitBreakerState.component';
import { CircuitbreakeStateChangeHistoryComponent } from './circuitBreaker/circuitbreakeStateChangeHistory/circuitbreakeStateChangeHistory.component';
import { ClientBusinessRuleAccessComponent } from './client/clientBusinessRuleAccess/clientBusinessRuleAccess.component';
import { QueueExecutorZoneListComponent } from './queueExecutorZone/queueExecutorZoneList/queueExecutorZoneList.component';
import { PayaContradictionListComponent } from './contradiction/payaContradictionList/payaContradictionList.component';
import { SatnaContradictionListComponent } from './contradiction/satnaContradictionList/satnaContradictionList.component';
import { PayaSuccessContradictionListComponent } from './contradiction/payaSuccessContradictionList/payaSuccessContradictionList.component';
import { SatnaSuccessContradictionListComponent } from './contradiction/satnaSuccessContradictionList/satnaSuccessContradictionList.component';
import { CacheToolsCommonPatternComponent } from './cacheTools/commonPatternTools/commonPatternTools.component';
import { HeadersComponent } from './headers/headersList/headers.component';
import { IssueDocumentContradictionListComponent } from './contradiction/issueDocumentContradictionList/issueDocumentContradictionList.component';
import { SiaghContradictionListComponent } from './contradiction/siaghContradictionList/siaghContradictionList.component';
import { FileObjectListComponent } from './fileObjectStorage/fileObjectList/fileObjectList.component';
import { TransactionsFailedToProcessOverQueueComponent } from './transactionsFailedToProcessOverQueue/transactionsFailedToProcessOverQueueList/transactionsFailedToProcessOverQueue.component';
import { WorkflowOverviewComponent } from './workflow/overview/overview.component';
import { AdminRoleComponent } from './role/adminRoleList/adminRole.component';
import { CardTransferContradictionListComponent } from './contradiction/cardTransferContradictionList/cardTransferContradictionList.component';
import { CardTransferSuccessContradictionListComponent } from './contradiction/cardTransferSuccessContradictionList/cardTransferSuccessContradictionList.component';

const routes: Routes = [
  {
    path: '', component: HomeComponent, canActivate: [AuthGuardService],
    children: [
      //{ path: 'home', component: HomeComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'customers', component: CustomerComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'customers/:id/clients', component: CustomerClientsComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'ssoClient', component: SSOClientComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clients', component: ClientListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules', component: ModuleComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'roles', component: RoleComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'adminRoles', component: AdminRoleComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'regexRolls', component: RegexRollComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'mediators', component: MediatorComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'mediatorApis/:mediatorName', component: MediatorApiComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'endpoints', component: EndpointComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'mediators/:mediatorid/regexs', component: RegexComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis/:apiid/apiSteps', component: ApiStepComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis/:apiid/apiInputOutputTypes', component: ApiInputOutputTypeComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis/:apiid/apiRegexes', component: ApiRegexComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis/:apiid/apiCacheItems', component: ApiCacheItemComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis', component: ApiComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:id/headers/:headerIOType/:type', component: ModuleHeaderComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:id/endpoints', component: ModuleEndPointComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'compare/:moduleid', component: CompareComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'changes/:apiid', component: ChangeComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/apis/:id/rules', component: SubscriptionApiRulesComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions', component: SubscriptionComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/:id/apis', component: SubscriptionApisComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/:id/endpoints', component: SubcriptionEndpointsComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/:id/ipLimitation', component: SubscriptionIpLimitationComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'invoices', component: InvoiceListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'invoices/:id', component: CreateInvoiceComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'prices', component: PriceListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'prices/:id', component: PriceCreateComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'esbStatus', component: EsbStatusComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'preInvoice/:id', component: PreInvoiceComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'userManagement', component: UserManagementComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'changeAccountInfo', component: ChangeAccountInfoComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'resetPass', component: ResetPasswordComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/:id/grouprules', component: SubscriptionGroupRulesComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:id/msgMapping', component: ModuleMsgMappingComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'resultMessage', component: ResultMessageComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'msgMapping', component: MsgMappingComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clientInfoServiceMappings', component: ClientInfoServiceMappingComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clientInfoAccesses', component: ClientInfoAccessComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clientInfoAccesses/:id/detail', component: ClientInfoAccessDetailComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'scopes', component: ScopeComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'scopes/:id/detail', component: ScopeModuleApisComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clients/:clientId/clientIps', component: ClientIpComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clients/:clientId/clientAccounts', component: ClientAccountComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'businessRuleTemplates', component: BusinessRuleTemplateComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'businessRuleTemplates/:id/detail', component: BrtDetailComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleId/apis/:apiId/businessRules', component: BusinessRuleListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'subscriptions/:subId/subApis/:subApiId/businessRules', component: BusinessRuleListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },      
      { path: 'brtPropType_Operator', component: BrtPropType_OperatorComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'businessRules/:id', component: BusinessRuleItemComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'appSettings', component: AppSettingComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'modules/:moduleid/apis/:apiid/apiAppSettings', component: ApiAppSettingComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'staticValues/:tableName/:id', component: StaticValueComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'aMQueues', component: AMQueueComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'businessRuleApiSubscription/:businessRuleTemplateId', component: BusinessRuleApiSubscriptionComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'eventBusTopics', component: EventBusTopicComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'eventBusTopics/:id/detail', component: EventBusTopicModuleApisComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'deploymentList', component: DeploymentListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'throttleList', component: ThrottleComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'clientBusinessRuleAccess/:id', component: ClientBusinessRuleAccessComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'circuitBreaker/currentCircuitBreakerState', component: CurrentCircuitBreakerStateComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'circuitBreaker/circuitbreakeStateChangeHistory', component: CircuitbreakeStateChangeHistoryComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'queueExecutorZones', component: QueueExecutorZoneListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },

      { path: 'contradictionList/paya', component: PayaContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/satna', component: SatnaContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/issueDocument', component: IssueDocumentContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/siagh', component: SiaghContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/cardTransfer', component: CardTransferContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/paya_s', component: PayaSuccessContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/satna_s', component: SatnaSuccessContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'contradictionList/cardTransfer_s', component: CardTransferSuccessContradictionListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },

      { path: 'tools/cache', component: CacheToolsCommonPatternComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'objectStorage/list', component: FileObjectListComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'workflow/overview', component: WorkflowOverviewComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },

      { path: 'headers/:tableName/:id/:type/:headerIOType', component: HeadersComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },
      { path: 'transactionsFailedToProcessOverQueueList', component: TransactionsFailedToProcessOverQueueComponent, canDeactivate: [PendingChangesGuardComponent], canActivate: [AuthGuardService] },

    ]
  }
];

@NgModule({
  imports: [
    CommonModule,
    BrowserModule,
    RouterModule.forRoot(routes)
  ],
  providers: [
    { provide: LocationStrategy, useClass: HashLocationStrategy }
  ],
  exports: [
    RouterModule
  ],
})
export class ComponentRouteModule { }


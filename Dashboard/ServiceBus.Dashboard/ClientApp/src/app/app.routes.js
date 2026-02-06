"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var customer_component_1 = require("./customer/customerList/customer.component");
var clientList_component_1 = require("./client/clientList/clientList.component");
var mediator_component_1 = require("./mediators/mediatorList/mediator.component");
var mediatorApi_component_1 = require("./mediators/mediatorApiList/mediatorApi.component");
var regexRoll_component_1 = require("./regexRolls/regexRollList/regexRoll.component");
var endpoint_component_1 = require("./endpoints/endpointList/endpoint.component");
var regex_component_1 = require("./mediators/mediatorRegex/MediatorRegexList/regex.component");
var apiRegex_component_1 = require("./modules/modulesApi/apiRegex/apiRegexList/apiRegex.component");
var module_component_1 = require("./modules/moduleList/module.component");
var role_component_1 = require("./role/roleList/role.component");
var customerClients_component_1 = require("./client/customerClients/customerClients.component");
var apiStep_component_1 = require("./modules/modulesApi/apiSteps/apiStepsList/apiStep.component");
var apiInputType_component_1 = require("./modules/modulesApi/apiSteps/apiInputTypesList/apiInputType.component");
var api_component_1 = require("./modules/modulesApi/apiList/api.component");
var moduleHeader_component_1 = require("./modules/moduleHeaders/moduleHeader.component");
var compare_component_1 = require("./modules/modulesApi/compareApi/compare.component");
var home_component_1 = require("./home/home.component");
var moduleEndPoint_component_1 = require("./modules/moduleEndPoint/moduleEndPoint.component");
var change_component_1 = require("./modules/modulesApi/changeApi/change.component");
var subscriptionApiRules_component_1 = require("./subscription/subscriptionApiRules/subscriptionApiRules.component");
var subscription_component_1 = require("./subscription/subscriptionList/subscription.component");
var subscriptionApis_component_1 = require("./subscription/subscriptionApis/subscriptionApis.component");
var subcriptionEndpoints_component_1 = require("./subscription/subcriptionEndpoints/subcriptionEndpoints.component");
var clientInfoServiceMapping_component_1 = require("./clientInfoServiceMapping/clientInfoServiceMappingList/clientInfoServiceMapping.component");
var clientInfoAccess_component_1 = require("./clientInfoAccess/clientInfoAccessList/clientInfoAccess.component");
var clientIp_component_1 = require("./client/clientIp/clientIp.component");
var clientAccount_component_1 = require("./client/clientAccount/clientAccount.component");
var businessRuleList_component_1 = require("./businessRule/businessRuleList/businessRuleList.component");
var businessRuleItem_component_1 = require("./businessRule/businessRuleItem/businessRuleItem.component");
var apiAppSetting_component_1 = require("./modules/modulesApi/apiAppSettings/apiAppSettingsList/apiAppSetting.component");

exports.MODULE_ROUTES = [
  { path: '', component: home_component_1.HomeComponent },
  { path: 'customers', component: customer_component_1.CustomerComponent },
  { path: 'customers/:id', component: customerClients_component_1.CustomerClientsComponent },
  { path: 'clients', component: clientList_component_1.ClientListComponent },
  { path: 'mediators', component: mediator_component_1.MediatorComponent },
  { path: 'mediatorApis/:mediatorName', component: mediatorApi_component_1.MediatorApiComponent },
  { path: 'regexRolls', component: regexRoll_component_1.RegexRollComponent },
  { path: 'endpoints', component: endpoint_component_1.EndpointComponent },
  { path: 'mediators/:mediatorid/regexs', component: regex_component_1.RegexComponent },
  { path: 'modules', component: module_component_1.ModuleComponent },
  { path: 'roles', component: role_component_1.RoleComponent },
  { path: 'modules/:moduleid/apis/:apiid/apiSteps', component: apiStep_component_1.ApiStepComponent },
  { path: 'modules/:moduleid/apis/:apiid/apiInputTypes', component: apiInputType_component_1.ApiInputTypeComponent },
  { path: 'modules/:moduleid/apis/:apiid/apiRegexes', component: apiRegex_component_1.ApiRegexComponent },
  { path: 'modules/:moduleid/apis', component: api_component_1.ApiComponent },
  { path: 'modules/:id/headers/:headerIOType/:type', component: moduleHeader_component_1.ModuleHeaderComponent },
  { path: 'modules/:id/endpoints', component: moduleEndPoint_component_1.ModuleEndPointComponent },
  { path: 'compare/:moduleid', component: compare_component_1.CompareComponent },
  { path: 'changes/:apiid', component: change_component_1.ChangeComponent },
  { path: 'subscriptions/apis/:id/rules', component: subscriptionApiRules_component_1.SubscriptionApiRulesComponent },
  { path: 'subscriptions', component: subscription_component_1.SubscriptionComponent },
  { path: 'subscriptions/:id/apis', component: subscriptionApis_component_1.SubscriptionApisComponent },
  { path: 'subscriptions/:id/endpoints', component: subcriptionEndpoints_component_1.SubcriptionEndpointsComponent },
  { path: 'subscriptions/:id/grouprules', component: subscriptionGroupRules_component_1.SubscriptionGroupRulesComponent },
  { path: 'clientInfoServiceMappings', component: clientInfoServiceMapping_component_1.ClientInfoServiceMappingComponent },
  { path: 'clientInfoAccesses', component: clientInfoAccess_component_1.ClientInfoAccessComponent },
  { path: 'clients/:id/clientIp', component: clientIp_component_1.ClientIpComponent },
  { path: 'clients/:id/clientAccounts', component: clientAccount_component_1.ClientAccountComponent },
  { path: 'modules/:moduleId/apis/:apiId/businessRules', component: businessRuleList_component_1.BusinessRuleListComponent },
  { path: 'subscriptions/:subId/subApis/:subApiId/businessRules', component: businessRuleList_component_1.BusinessRuleListComponent },  
  { path: 'businessRules/:id', component: businessRuleItem_component_1.BusinessRuleItemComponent },  
  { path: 'modules/:moduleid/apis/:apiid/apiAppSettings', component: apiAppSetting_component_1.ApiAppSettingComponent },
];
//# sourceMappingURL=app.routes.js.map

import { Route } from "@angular/router";
import { PendingChangesGuardComponent } from "./shared/pendingChangesGuard.component";
import { CustomerComponent } from "./ESB/Components/customer/customerList/customer.component";
import { HomeComponent } from "./ESB/Components/home/home.component";
import { CustomerClientsComponent } from "./ESB/Components/client/customerClients/customerClients.component";
import { ClientListComponent } from "./ESB/Components/client/clientList/clientList.component";
import { ModuleComponent } from "./ESB/Components/modules/moduleList/module.component";
import { RoleComponent } from "./ESB/Components/role/roleList/role.component";
import { RegexRollComponent } from "./ESB/Components/regexRolls/regexRollList/regexRoll.component";
import { MediatorComponent } from "./ESB/Components/mediators/mediatorList/mediator.component";
import { ApiComponent } from "./ESB/Components/modules/modulesApi/apiList/api.component";
import { ApiStepComponent } from "./ESB/Components/modules/modulesApi/apiSteps/apiStepsList/apiStep.component";
import { ApiRegexComponent} from "./ESB/Components/modules/modulesApi/apiRegex/apiRegexList/apiRegex.component";
import { RegexComponent } from "./ESB/Components/mediators/mediatorRegex/mediatorRegexList/regex.component";
import { ModuleHeaderComponent } from "./ESB/Components/modules/moduleHeaders/moduleHeader.component";
import { ModuleEndPointComponent } from "./ESB/Components/modules/moduleEndPoint/moduleEndPoint.component";
import { CompareComponent } from "./ESB/Components/modules/modulesApi/compareApi/compare.component";
import { ChangeComponent } from "./ESB/Components/modules/modulesApi/changeApi/change.component";
import { SubscriptionApiRulesComponent } from "./ESB/Components/subscription/subscriptionApiRules/subscriptionApiRules.component";
import { SubscriptionComponent } from "./ESB/Components/subscription/subscriptionList/subscription.component";
import { SubscriptionApisComponent } from "./ESB/Components/subscription/subscriptionApis/subscriptionApis.component";
import { SubcriptionEndpointsComponent } from "./ESB/Components/subscription/subcriptionEndpoints/subcriptionEndpoints.component";
import { SubscriptionIpLimitationComponent } from "./ESB/Components/subscription/subscriptionIpLimitation/subscriptionIpLimitation.component";
import { InvoiceListComponent } from "./ESB/Components/invoice/invoiceList/invoiceList.component";
import { CreateInvoiceComponent } from "./ESB/Components/invoice/createInvoice/createInvoice.component";
import { LoginComponent } from "./ESB/login/login.component";
import { SubscriptionGroupRulesComponent } from "./ESB/Components/subscription/subscriptionGroupRules/subscriptionGroupRules.component";
import { ClientInfoServiceMappingComponent } from "./ESB/Components/clientInfoServiceMapping/clientInfoServiceMappingList/clientInfoServiceMapping.component";
import { ClientIpComponent } from "./ESB/Components/client/clientIp/clientIp.component";
import { BusinessRuleListComponent } from "./ESB/Components/businessRule/businessRuleList/businessRuleList.component";

export const MODULE_ROUTES: Route[] = [
  { path: 'home', component: HomeComponent },
  { path: 'login', component: LoginComponent }
]

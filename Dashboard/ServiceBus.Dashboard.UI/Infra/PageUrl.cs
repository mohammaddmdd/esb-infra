using System.Net;

namespace ServiceBus.Dashboard.UI.Infra
{
    public static class PageUrl
    {
        #region Module
        public const string Module_ModuleList = "/module";
        public const string Module_ModuleOverview = "/module/{moduleId:int}";
        public static string Module_ModuleOverviewUrl(int moduleId) => $"/module/{moduleId}";

        public const string Module_ModuleApi = "/module/api";
        public const string Module_ModuleApiOverview = "/module/{moduleId:int}/api/{moduleApiId:int}";
        public static string Module_ModuleApiOverviewUrl(int moduleId, int moduleApiId) => $"/module/{moduleId}/api/{moduleApiId}";

        public const string Module_ModuleApiStep = "/module/api/step";
        public const string Module_ModuleApiStepOverview = "/module/{moduleId:int}/api/{moduleApiId:int}/step/{moduleApiStepId:guid}";
        public static string Module_ModuleApiStepOverviewUrl(int moduleId, int moduleApiId, Guid moduleApiStepId) => $"/module/{moduleId}/api/{moduleApiId}/step/{moduleApiStepId}";
        #endregion

        #region BaseInfo
        public const string Zone_ZoneList = "/base-info/zone-list";
        public const string Event_EventList = "/base-info/event-list";
        public const string Event_EventDetail = "/base-info/event/{eventBusTopicId:guid}";

        public const string Scope_ScopeList = "/base-info/scope-List";

        public const string Scope_ScopeService = "/base-info/scope/{Id:int}";


        public const string AppSetting_AppSettingList = "/base-info/appSetting-list";
        public const string ClientInfoServiceMapping_ClientInfoServiceMappingList = "/base-info/client-info-service-mapping-list";
        public const string RegexRoll_RegexRollList = "/base-info/regex-roll-list";
        public const string Endpoint_EndpointList = "/base-info/endpoint-list";
        public const string AMQueue_AMQueuesList = "/base-info/amqueue-list";

        public const string BankBin_BankBinList = "/base-info/bank-bin-list";
        public const string MsgMapping_MsgMappingList = "/base-info/msg_mapping_list";
        public const string Deployment_ThrottleList = "/deployment/throttle_list";

        public const string InfaAppSetting_InfaAppSettingList = "/base-info/infraAppSetting-list";
        public const string InfaAppSetting_InfaAppSettingValueList = "/base-info/infraAppSetting/{infraAppSettingId:guid}";
        public const string InfaAppSetting_InfaAppSettingOverview = "/base-info/infraAppSetting-list/{appName}/{version}/{firstRender}";

        public const string Node_NodeList = "/base-info/node-list";
        public const string BankVersion_BankVersionList = "/base-info/bank-version-list";

        #endregion

        #region Clients 
        public const string Clients_CustomerList = "/clients/customer-list";
        public const string Clients_ClientList = "/clients/client-list";
        public const string Clients_ValidAccountList = "/clients/valid-account-list";
        public const string Clients_ClientBusinessRuleAccessList = "/clients/client-business-rule-access-list";
        public const string Clients_ClientOverview = "/clients/client-list/{clientId:int}";
        public static string Clients_ClientOverviewUrl(int clientId) => $"/clients/client-list/{clientId}";
        public const string Clients_SSoClientReturn = "/ssoclient";//?clientId=80ece57e-937b-41b8-9bb7-f66321a64c&clientName=Alireza4";

        public const string Clients_CustomerClientList = "/clients/customer-client-list/{customerId:int}";
        public static string Clients_CustomerClientListUrl(int customerId) => $"/clients/customer-client-list/{customerId}";

        public const string ResultMessage_ResultMessageList = "/base-info/result-message-list";
        #endregion

        #region History
        public const string History = "/History";
        #endregion

        #region BusinessRules

        public const string BusinessRulesPropertyType_PropertyTypeList = "/base-info/business-rules/property-type-list";
        public const string BusinessRulesPropertyOperator_PropertyOperatorList = "/base-info/business-rules/property-operator-list";
        public const string BusinessRuleTemplates_BusinessRuleTemplateList = "/base-info/business-rule-templates/business-rule-template-list";


        public const string BusinessRuleTemplates_Overview = "/base-info/business-rule-template-overview/{Id:guid}/{ruleType:int}/{ruleName}/{ruleTypeName}";
        public static string BusinessRuleTemplates_Overview_Url(Guid Id, int RuleType, string ruleName, string ruleTypeName) => $"/base-info/business-rule-template-overview/{Id}/{RuleType}/{ruleName}/{ruleTypeName}";

        #endregion
        #region Subscriptions

        public const string Subscriptions_SubscriptionsList = "/Subscription/SubscriptionList";
        public const string Subscriptions_Overview = "/subscriptions/{subscriptionId:int}";
        public static string Subscriptions_OverviewUrl(int subscriptionId) => $"/subscriptions/{subscriptionId}";
        public const string SubscriptionsApiRule_Overview = "/subscriptions/apis/{subscriptionApiId:int}/apis";
        public static string SubscriptionsApiRule_OverviewUrl(int subscriptionApiId) => $"/subscriptions/apis/{subscriptionApiId}/apis";


        #endregion
        #region Mediator
        public const string Mediator_MediatorList = "/mediator";
        public static string Mediator_MediatorOverviewUrl(string section, string mediatorNamespace) => $"/mediator/{section}/{mediatorNamespace}";

        public static string Mediator_MediatorDetailOverviewUrl(Guid mediatorId, string section = "regex") => $"/mediator/detail/{mediatorId}";
        public const string Mediator_MediatorDetailOverview = "/mediator/detail/{mediatorId:guid}";


        public const string Mediator_MediatorApiList = "/mediator/mediatorApis";

        #endregion

        #region Contradictions

        public const string Contradictions_UnknownPayaList = "/contradictions/unknown-paya-list";
        public const string Contradictions_SuccessfulPayaList = "/contradictions/successful-paya-list";
        public const string Contradictions_UnknownSatnaList = "/contradictions/unknown-satna-list";
        public const string Contradictions_SuccessfulSatnaList = "/contradictions/successful-satna-list";
        public const string Contradictions_UnknownCardList = "/contradictions/unknown-card-list";
        public const string Contradictions_SuccessfulCardList = "/contradictions/successful-card-list";
        public const string Contradictions_UnknownIssueDocumentList = "/contradictions/unknown-issue-document-list";
        public const string Contradictions_UnknownSiaghList = "/contradictions/unknown-siagh-list";
        public const string Contradictions_UnsuccessfulTransactionsInQueueList = "/contradictions/unsuccessful-transactions-queue-list";

        #endregion

        #region Deployment
        public const string Deployment_ObjectStorageList = "/deployment/objectStorageList";
        public const string Deployment_VersionManagement = "/deployment/version-management";
        public const string Deployment_VersionManagementList = "/deployment/version-management-list";
        public const string Deployment_VersionManagementList2 = "/deployment/version-management-list2";
        public const string Deployment_NodeAnalytics = "/deployment/node-analytics";

        public const string Deployment_Versioning = "/deployment/versioning";
        public static string Deployment_VersioningOverviewUrl(string nodeKey, string appPath, string settingPath, int? appFileId, int? settingFileId) =>
            $"/deployment/versioning?nodeKey={WebUtility.UrlEncode(nodeKey)}&appPath={WebUtility.UrlEncode(appPath)}&settingPath={WebUtility.UrlEncode(settingPath)}&appFileId={appFileId}&settingFileId={settingFileId}";


        #endregion

        #region Access
        public const string Access_ClientInfoAccessList = "/access/client-info-access-list";
        public const string Access_ClientInfoAccessDetailsList = "/access/client-info-access-details-list/{Id:int}/{Username}/{IP}/{Gatetype}";
        public static string Access_ClientInfoAccessDetailsListUrl(int Id, string Username, string IP, string Gatetype) => $"/access/client-info-access-details-list/{Id}/{Username}/{IP}/{Gatetype}";

        #endregion



        #region CircuitBreaker 

        public const string CircuitBreaker_CurrentCircuitBreakerState = "/CircuitBreaker/CurrentCircuitBreakerState";
        public const string CircuitBreaker_CircuitBreakerStateChangeHistory = "/CircuitBreaker/CircuitBreakerStateChangeHistory";

        #endregion

        #region Cache

        public const string Deployment_Cache = "/Cache";

        #endregion

        #region JsonViewer

        public const string JsonViewer_Component = "/JsonViewer/JsonViewerPage";

        #endregion
    }
}
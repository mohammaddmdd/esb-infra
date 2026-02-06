using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Cache
{
    public static class CacheKeys
    {
        public const string AppVersionSpliter = "ver_";
        public static string AppVersion
        {
            get { return $"{AppVersionSpliter}{MediatorManagerService.AppVersion}"; }
        }

        public static string CalculateKeyPatterns(string key) => $"{key?.Split(CacheKeys.AppVersionSpliter)[0]}{CacheKeys.AppVersionSpliter}*";

        #region ModuleApi
        public static string ModuleSet(int moduleId) => $"ModuleKeys:{moduleId}";
        public static string ModulePerApi(string absolutePath, string soapAction) => $"ModulePerApi:{absolutePath.ToLower()}{(!string.IsNullOrEmpty(soapAction) ? ":" + soapAction.ToLower() : "")}:{AppVersion}";
        public static string ParametericModuleApiSet(string moduleSection) => $"ModuleParamSet:{moduleSection.ToLower()}";
        public static string RecordModuleApiStepData(string RequestId) => $"ReqStepData-{RequestId}";
        #endregion

        #region Client
        public static string ClientSet(int clientId) => $"ClientKeys:{clientId}";
        public static string Client(string apiKey) => $"Client:{apiKey}:{AppVersion}";
        public static string ClientByIp(string ipAddress) => $"Client:{ipAddress}:{AppVersion}";
        public static string ClientById(int clientId) => $"Client:{clientId}:{AppVersion}";
        public static string ClientBySsoId(string ssoId) => $"SSOClientId:{ssoId}:{AppVersion}";
        #endregion

        #region CIF
        public static string CIFClient(string nickname) => $"CIFClient:{nickname}";
        public static string ClientInfoAccess(string nickname, string ip, string gateType) => $"ClientInfoAccess:{nickname}:{ip}:{gateType}";
        public static string ClientInfoServiceId(string esbApiId) => $"ClientInfoServiceId:{esbApiId}";
        public static string CIFSession(string sessionId) => $"CIFSession:{sessionId}";
        #endregion

        #region BasiucAuth
        public static string BasicAuthClient(string username) => $"BasicAuthClient:{username}";
        #endregion

        #region Subscription
        public static string SubscriptionPerApi(int moduleId, int moduleApiId, int clientId) => $"SubscriptionPerApi:{moduleId}:{moduleApiId}:{clientId}:{AppVersion}";
        public static string ScopeModuleApi(string Scope, int moduleApiId) => $"ScopeModuleApi:{Scope}:{moduleApiId}";
        #endregion

        public static string AccountNoAndCIFStaticPass(string password, string accountNo) => $"CifAccountNoPass:{accountNo}:{password}";
        public static string Throttle(int id, RulePeriodType rulePeriodType, string date) => $"Throttle:{id}-{rulePeriodType}-{date}";
        public static string ThirdPartyMsg(string source, string code) => $"ThirdPartyMsg:{source.ToLowerInvariant()}:{code.ToLowerInvariant()}";
        public static string ThirdPartyMsgByEsbRsCode(int rsCode, string source) => $"ThirdPartyMsgByEsbRsCode:{source.ToLowerInvariant()}:{rsCode}";
        public static string ResultMessagesByRscode(int rsCode) => $"ResultMessages:{rsCode}";
        public static string ResultMessagesByTitle(string title) => $"ResultMessages:{title.ToLowerInvariant()}";
        public static string GenerateCacheItemKey(string Id, string cahceKey) => $"Cache:{Id}:{cahceKey}";
        public static string UserResetCodeSet(int id) => $"UserResetCodeKey:{id}";
        public static string ApiInputTypeKey(int id, long ticks) => $"ApiInputTypeKey:{id}_" + ((ticks == 0) ? "" : $"{ticks}");

        #region Ard Invoice     
        public static string ArdPaymentInvoice(string tokenId) => $"ArdToken:{tokenId.ToLowerInvariant()}";
        #endregion

        #region NCU
        public static string NCU_Analytics(string nodeKey) => $"ncu-management-{nodeKey}";
        #endregion


    }
}
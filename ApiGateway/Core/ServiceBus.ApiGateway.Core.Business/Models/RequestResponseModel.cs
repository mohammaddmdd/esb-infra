using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record RequestResponseModelBase
    {
        public string EsbResponseTimes { get; set; }
        public string ProxyResponseTimes { get; set; }
        //public int? GlobalLoopIndex { get; set; }
        public List<EsbCacheItemModel> EsbCacheItemModel { get; set; } = new List<EsbCacheItemModel>();

    }
    [Serializable]
    public record RequestResponseModel : RequestResponseModelBase
    {

        public RequestResponseModel DeepCopy()
        {
            var result = this with
            {
                Client = Client == null ? null : Client with
                {
                    Ips = Client.Ips == null ? null : new List<string>(Client.Ips),
                    StaticValues = Client.StaticValues == null ? null : new List<StaticValueModel>(Client.StaticValues),
                    AccountNumbers = Client.AccountNumbers == null ? null : new List<ClientAccountModel>(Client.AccountNumbers),
                },
                Module = Module == null ? null : Module with
                {
                    TransformHeaders = Module.TransformHeaders == null ? null : new List<TransformHeaderModel>(Module.TransformHeaders),
                    StaticHeaders = Module.StaticHeaders == null ? null : new List<StaticHeaderModel>(Module.StaticHeaders),
                    SystemHeaders = Module.SystemHeaders == null ? null : new List<SystemHeaderModel>(Module.SystemHeaders),
                    ModuleEndPoints = Module.ModuleEndPoints == null ? null : new List<ModuleEndPointModel>(Module.ModuleEndPoints),
                    StaticValues = Module.StaticValues == null ? null : new List<StaticValueModel>(Module.StaticValues),
                    ModuleApis = Module.ModuleApis == null ? null : new List<ModuleApiModel>(Module.ModuleApis
                        .Select(m => m with
                        {
                            SoapModuleApiReplaceItems = m.SoapModuleApiReplaceItems == null ? null : new List<SoapModuleApiReplaceItemModel>(m.SoapModuleApiReplaceItems),
                            ModuleApiSteps = m.ModuleApiSteps == null ? null : new List<ModuleApiStepModel>(m.ModuleApiSteps
                                .Select(s => s with
                                {
                                    EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                    MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                    ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                    {
                                        Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                        ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                    },
                                    ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                    ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                    TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                    StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                    SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                                })),
                            ModuleApiPreOperationSteps = m.ModuleApiPreOperationSteps == null ? null : new List<ModuleApiStepModel>(m.ModuleApiPreOperationSteps
                                .Select(s => s with
                                {
                                    EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                    MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                    ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                    {
                                        Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                        ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                    },
                                    ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                    ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                    TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                    StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                    SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                                })),
                            ModuleApiPostOperationSteps = m.ModuleApiPostOperationSteps == null ? null : new List<ModuleApiStepModel>(m.ModuleApiPostOperationSteps
                                .Select(s => s with
                                {
                                    EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                    MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                    ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                    {
                                        Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                        ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                    },
                                    ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                    ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                    TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                    StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                    SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                                })),
                            ModuleApiInlineOperationSteps = m.ModuleApiInlineOperationSteps == null ? null : new List<ModuleApiStepModel>(m.ModuleApiInlineOperationSteps
                                .Select(s => s with
                                {
                                    EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                    MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                    ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                    {
                                        Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                        ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                    },
                                    ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                    ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                    TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                    StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                    SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                                })),
                            ModuleApiRegexes = m.ModuleApiRegexes == null ? null : new List<ModuleApiRegexSmallModel>(m.ModuleApiRegexes),
                            BusinessRules = m.BusinessRules == null ? null : new List<BusinessRuleModel>(m.BusinessRules
                                .Select(br => br with
                                {
                                    BusinessRuleItems = br.BusinessRuleItems == null ? null : new List<BusinessRuleItemModel>(br.BusinessRuleItems.Select(bri => bri with { ExpectedValues = bri.ExpectedValues == null ? null : new List<string>(bri.ExpectedValues) })),
                                    MediatorSteps = br.MediatorSteps == null ? null : new List<BusinessRuleTemplateMediatorModel>(br.MediatorSteps
                                    .Select(brs => brs with
                                    {
                                        EndPoint = brs.EndPoint == null ? null : brs.EndPoint with { },
                                        MediatorRegexs = brs.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(brs.MediatorRegexs)
                                    })),
                                    BusinessRuleOutput = br.BusinessRuleOutput?.Items == null ? null : br.BusinessRuleOutput with { Items = new List<string>(br.BusinessRuleOutput.Items) },
                                })),
                            ModuleApiCacheItems = m.ModuleApiCacheItems == null ? null : new List<ModuleApiCacheItemSmalModel>(m.ModuleApiCacheItems),
                            ModuleApiAppSettings = m.ModuleApiAppSettings == null ? null : new List<ModuleApiAppSettingModel>(m.ModuleApiAppSettings),
                            StaticValues = m.StaticValues == null ? null : new List<StaticValueModel>(m.StaticValues),
                            ModuleApiProps = m.ModuleApiProps == null ? null : new List<ModuleApiPropModel>(m.ModuleApiProps),
                            TransformHeaders = m.TransformHeaders == null ? null : new List<TransformHeaderModel>(m.TransformHeaders),
                            StaticHeaders = m.StaticHeaders == null ? null : new List<StaticHeaderModel>(m.StaticHeaders),
                            SystemHeaders = m.SystemHeaders == null ? null : new List<SystemHeaderModel>(m.SystemHeaders),
                            ApiInputType = m.ApiInputType == null ? null : m.ApiInputType with { },
                            CircuitBreakerProtectionSteratey = m.CircuitBreakerProtectionSteratey,
                            CircuitBreaker = m.CircuitBreaker,
                        })),
                    RequestModuleApi = Module.RequestModuleApi == null ? null : Module.RequestModuleApi with
                    {
                        SoapModuleApiReplaceItems = Module.RequestModuleApi.SoapModuleApiReplaceItems == null ? null : new List<SoapModuleApiReplaceItemModel>(Module.RequestModuleApi.SoapModuleApiReplaceItems),
                        ModuleApiSteps = Module.RequestModuleApi.ModuleApiSteps == null ? null : new List<ModuleApiStepModel>(Module.RequestModuleApi.ModuleApiSteps
                            .Select(s => s with
                            {
                                EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                {
                                    Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                    ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                },
                                ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                            })),
                        ModuleApiPreOperationSteps = Module.RequestModuleApi.ModuleApiPreOperationSteps == null ? null : new List<ModuleApiStepModel>(Module.RequestModuleApi.ModuleApiPreOperationSteps
                            .Select(s => s with
                            {
                                EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                {
                                    Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                    ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                },
                                ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                            })),
                        ModuleApiPostOperationSteps = Module.RequestModuleApi.ModuleApiPostOperationSteps == null ? null : new List<ModuleApiStepModel>(Module.RequestModuleApi.ModuleApiPostOperationSteps
                            .Select(s => s with
                            {
                                EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                {
                                    Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                    ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                },
                                ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                            })),
                        ModuleApiInlineOperationSteps = Module.RequestModuleApi.ModuleApiInlineOperationSteps == null ? null : new List<ModuleApiStepModel>(Module.RequestModuleApi.ModuleApiInlineOperationSteps
                            .Select(s => s with
                            {
                                EndPoint = s.EndPoint == null ? null : s.EndPoint with { },
                                MediatorRegexs = s.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(s.MediatorRegexs),
                                ModuleApiStepDataMapping = s.ModuleApiStepDataMapping == null ? null : s.ModuleApiStepDataMapping with
                                {
                                    Headers = s.ModuleApiStepDataMapping.Headers == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.Headers),
                                    ContentArray = s.ModuleApiStepDataMapping.ContentArray == null ? null : new Dictionary<string, string>(s.ModuleApiStepDataMapping.ContentArray)
                                },
                                ModuleApiStepDecisions = s.ModuleApiStepDecisions == null ? null : new List<ModuleApiStepDecisionModel>(s.ModuleApiStepDecisions),
                                ModuleApiStepPropMappings = s.ModuleApiStepPropMappings == null ? null : new List<ModuleApiStepPropMappingModel>(s.ModuleApiStepPropMappings
                                        .Select(p => p with
                                        {
                                            PropValuePaths = p.PropValuePaths == null ? null : new List<string>(p.PropValuePaths)
                                        })),
                                TransformHeaders = s.TransformHeaders == null ? null : new List<TransformHeaderModel>(s.TransformHeaders),
                                StaticHeaders = s.StaticHeaders == null ? null : new List<StaticHeaderModel>(s.StaticHeaders),
                                SystemHeaders = s.SystemHeaders == null ? null : new List<SystemHeaderModel>(s.SystemHeaders)
                            })),
                        ModuleApiRegexes = Module.RequestModuleApi.ModuleApiRegexes == null ? null : new List<ModuleApiRegexSmallModel>(Module.RequestModuleApi.ModuleApiRegexes),
                        BusinessRules = Module.RequestModuleApi.BusinessRules == null ? null : new List<BusinessRuleModel>(Module.RequestModuleApi.BusinessRules
                            .Select(br => br with
                            {
                                BusinessRuleItems = br.BusinessRuleItems == null ? null : new List<BusinessRuleItemModel>(br.BusinessRuleItems.Select(bri => bri with { ExpectedValues = bri.ExpectedValues==null?null: new List<string>(bri.ExpectedValues) })),
                                MediatorSteps = br.MediatorSteps == null ? null : new List<BusinessRuleTemplateMediatorModel>(br.MediatorSteps
                                    .Select(brs => brs with
                                    {
                                        EndPoint = brs.EndPoint == null ? null : brs.EndPoint with { },
                                        MediatorRegexs = brs.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(brs.MediatorRegexs)
                                    })),
                                BusinessRuleOutput = br.BusinessRuleOutput?.Items == null ? null : br.BusinessRuleOutput with { Items = new List<string>(br.BusinessRuleOutput.Items) },
                            })),
                        ModuleApiCacheItems = Module.RequestModuleApi.ModuleApiCacheItems == null ? null : new List<ModuleApiCacheItemSmalModel>(Module.RequestModuleApi.ModuleApiCacheItems),
                        ModuleApiAppSettings = Module.RequestModuleApi.ModuleApiAppSettings == null ? null : new List<ModuleApiAppSettingModel>(Module.RequestModuleApi.ModuleApiAppSettings),
                        StaticValues = Module.RequestModuleApi.StaticValues == null ? null : new List<StaticValueModel>(Module.RequestModuleApi.StaticValues),
                        ModuleApiProps = Module.RequestModuleApi.ModuleApiProps == null ? null : new List<ModuleApiPropModel>(Module.RequestModuleApi.ModuleApiProps),
                        TransformHeaders = Module.RequestModuleApi.TransformHeaders == null ? null : new List<TransformHeaderModel>(Module.RequestModuleApi.TransformHeaders),
                        StaticHeaders = Module.RequestModuleApi.StaticHeaders == null ? null : new List<StaticHeaderModel>(Module.RequestModuleApi.StaticHeaders),
                        SystemHeaders = Module.RequestModuleApi.SystemHeaders == null ? null : new List<SystemHeaderModel>(Module.RequestModuleApi.SystemHeaders),
                        ApiInputType = Module.RequestModuleApi.ApiInputType == null ? null : Module.RequestModuleApi.ApiInputType with { },
                        CircuitBreakerProtectionSteratey = Module.RequestModuleApi.CircuitBreakerProtectionSteratey,
                        CircuitBreaker = Module.RequestModuleApi.CircuitBreaker,
                        ShowSystemResponseHeaders = Module.RequestModuleApi.ShowSystemResponseHeaders,
                        LogState = Module.RequestModuleApi.LogState,
                        RequestBodyLogState = Module.RequestModuleApi.RequestBodyLogState,
                        ResponseBodyLogState = Module.RequestModuleApi.ResponseBodyLogState,
                    },

                },
                staticValues = staticValues == null ? null : new Dictionary<string, string>(staticValues),
                RequestHeaders = RequestHeaders == null ? null : new Dictionary<string, string[]>(RequestHeaders),
                TokenPayload = TokenPayload == null ? null : new Dictionary<string, object>(TokenPayload),
                responseMessage = responseMessage == null ? null : responseMessage with
                {
                    Headers = responseMessage.Headers == null ? null : new Dictionary<string, string[]>(responseMessage.Headers),
                    Cookies = responseMessage.Cookies == null ? null : new List<Cookie>(responseMessage.Cookies)
                },
                SubscriptionApi = SubscriptionApi == null ? null : SubscriptionApi with
                {
                    SubscriptionApiRules = SubscriptionApi.SubscriptionApiRules == null ? null : new List<SubscriptionApiRuleModel>(SubscriptionApi.SubscriptionApiRules),
                    EndPoints = SubscriptionApi.EndPoints == null ? null : new List<EndPointModel>(SubscriptionApi.EndPoints
                        .Select(m => m with
                        {
                            QueryStrings = new Dictionary<string, string>(m.QueryStrings)
                        })),
                    BusinessRules = SubscriptionApi.BusinessRules == null ? null : new List<BusinessRuleModel>(SubscriptionApi.BusinessRules
                    .Select(br => br with
                    {
                        BusinessRuleItems = br.BusinessRuleItems == null ? null : new List<BusinessRuleItemModel>(br.BusinessRuleItems.Select(bri => bri with { ExpectedValues = new List<string>(bri.ExpectedValues) })),
                        MediatorSteps = br.MediatorSteps == null ? null : new List<BusinessRuleTemplateMediatorModel>(br.MediatorSteps
                                    .Select(brs => brs with
                                    {
                                        EndPoint = brs.EndPoint == null ? null : brs.EndPoint with { },
                                        MediatorRegexs = brs.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(brs.MediatorRegexs)
                                    })),
                        BusinessRuleOutput = br.BusinessRuleOutput.Items == null ? null : br.BusinessRuleOutput with { Items = new List<string>(br.BusinessRuleOutput.Items) },
                    })),
                },
                Subscription = Subscription == null ? null : Subscription with
                {
                    SubscriptionIpLimitations = Subscription.SubscriptionIpLimitations == null ? null : new List<SubscriptionIpLimitationModel>(Subscription.SubscriptionIpLimitations),
                    SubscriptionApis = Subscription.SubscriptionApis == null ? null : new List<SubscriptionApiModel>(Subscription.SubscriptionApis
                        .Select(m => m with
                        {
                            SubscriptionApiRules = m.SubscriptionApiRules == null ? null : new List<SubscriptionApiRuleModel>(m.SubscriptionApiRules),
                            EndPoints = m.EndPoints == null ? null : new List<EndPointModel>(m.EndPoints
                                .Select(me => me with
                                {
                                    QueryStrings = new Dictionary<string, string>(me.QueryStrings)
                                })),
                            BusinessRules = m.BusinessRules == null ? null : new List<BusinessRuleModel>(m.BusinessRules
                                .Select(br => br with
                                {
                                    BusinessRuleItems = br.BusinessRuleItems == null ? null : new List<BusinessRuleItemModel>(br.BusinessRuleItems.Select(bri => bri with { ExpectedValues = new List<string>(bri.ExpectedValues) })),
                                    MediatorSteps = br.MediatorSteps == null ? null : new List<BusinessRuleTemplateMediatorModel>(br.MediatorSteps
                                                .Select(brs => brs with
                                                {
                                                    EndPoint = brs.EndPoint == null ? null : brs.EndPoint with { },
                                                    MediatorRegexs = brs.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(brs.MediatorRegexs)
                                                })),
                                    BusinessRuleOutput = br.BusinessRuleOutput.Items == null ? null : br.BusinessRuleOutput with { Items = new List<string>(br.BusinessRuleOutput.Items) },
                                }))
                        })),
                    StaticValues = Subscription.StaticValues == null ? null : new List<StaticValueModel>(Subscription.StaticValues),
                    RequestSubscriptionApi = Subscription.RequestSubscriptionApi == null ? null : Subscription.RequestSubscriptionApi with
                    {
                        SubscriptionApiRules = SubscriptionApi.SubscriptionApiRules == null ? null : new List<SubscriptionApiRuleModel>(SubscriptionApi.SubscriptionApiRules),
                        EndPoints = SubscriptionApi.EndPoints == null ? null : new List<EndPointModel>(SubscriptionApi.EndPoints
                            .Select(m => m with
                            {
                                QueryStrings = new Dictionary<string, string>(m.QueryStrings)
                            })),
                        BusinessRules = SubscriptionApi.BusinessRules == null ? null : new List<BusinessRuleModel>(SubscriptionApi.BusinessRules
                            .Select(br => br with
                            {
                                BusinessRuleItems = br.BusinessRuleItems == null ? null : new List<BusinessRuleItemModel>(br.BusinessRuleItems.Select(bri => bri with { ExpectedValues = new List<string>(bri.ExpectedValues) })),
                                MediatorSteps = br.MediatorSteps == null ? null : new List<BusinessRuleTemplateMediatorModel>(br.MediatorSteps
                                            .Select(brs => brs with
                                            {
                                                EndPoint = brs.EndPoint == null ? null : brs.EndPoint with { },
                                                MediatorRegexs = brs.MediatorRegexs == null ? null : new List<MediatorRegexSmallModel>(brs.MediatorRegexs)
                                            })),
                                BusinessRuleOutput = br.BusinessRuleOutput.Items == null ? null : br.BusinessRuleOutput with { Items = new List<string>(br.BusinessRuleOutput.Items) },
                            })),
                    },
                }
            };

            return result;
        }

        private Dictionary<string, string> staticValues = null;
        public Dictionary<string, string> StaticValues
        {
            get
            {
                if (staticValues == null)
                    staticValues = GetStaticValues();

                return staticValues;
            }
        }

        public byte[] RequestBodyBytes { get; set; }

        public QueueExecutorZone ExecutorZone { get; set; }
        public string RequestBodyJson { get; set; }
        public string ResponseBody { get; set; }
        public HttpMethodType HttpMethod { get; set; }
        public string RequestType { get; set; }
        public bool IsRequestAsync { get; set; }
        public string ContentType { get; set; }
        public string AcceptEncoding { get; set; }
        public string ContentEncoding { get; set; }
        public string RequestId { get; set; }
        public ClientModel Client { get; set; }
        public string ClientJson { get; set; }
        public Uri RequestUri { get; set; }
        public string IncomingHttpRequestBody { get; set; }
        public string OutComingHttpResponseBody { get; set; }
        public DateTime RequestDateTime { get; set; }
        public QueueExecutorZone EsbRequestZone { get; set; }

        public string RequestUrl { get; set; }
        public string RequestSenderIp { get; set; }
        public ModuleModel Module { get; set; }
        public int? ServerPort { get; set; }
        public SubscriptionApiModel SubscriptionApi { get; set; }
        public Dictionary<string, string[]> RequestHeaders { get; set; }
        public Dictionary<string, object> TokenPayload { get; set; }
        public HttpRequestCallType HttpRequestCallType { get; set; }
        public string AsyncPattern { get; set; }
        private ResponseMessage responseMessage;
        public ResponseMessage EsbResponseMessage { get { return responseMessage; } set { responseMessage = value; ResponseBody = value?.Content; } }
        public SubscriptionModel Subscription { get; set; }
        public dynamic QueryString { get; set; }

        private Dictionary<string, string> GetStaticValues()
        {
            var result = new Dictionary<string, string>();

            Subscription?.StaticValues?.ForEach(item =>
            {
                if (!result.ContainsKey(item.Name))
                    result.Add(item.Name, item.Value);
            });


            Client?.StaticValues?.ForEach(item =>
            {
                if (!result.ContainsKey(item.Name))
                    result.Add(item.Name, item.Value);
            });

            Module?.RequestModuleApi?.StaticValues?.ForEach(item =>
            {
                if (!result.ContainsKey(item.Name))
                    result.Add(item.Name, item.Value);
            });

            Module?.StaticValues?.ForEach(item =>
            {
                if (!result.ContainsKey(item.Name))
                    result.Add(item.Name, item.Value);
            });

            if (!result.ContainsKey("InsertTransactionsSync"))
                result.Add("InsertTransactionsSync", "false");

            if (!result.ContainsKey("BypassTrxDate"))
                result.Add("BypassTrxDate", "false");

            return result;
        }

        public static (object, object, RequestResponseModel) Set(DispatcherMessage dispatcherMessage, HttpRequestCallType callType)
        {
            if (dispatcherMessage is null)
                return (null, null, null);

            (var provider, var scope) = dispatcherMessage.GetProviderAndScope();
            var uri = new Uri(dispatcherMessage?.EndPointModel?.EndPointUri);
            return (provider, scope, new RequestResponseModel()
            {
                RequestDateTime = DateTime.Now,
                Client = dispatcherMessage.Client,
                ExecutorZone = dispatcherMessage.RequestResponse.ExecutorZone,
                RequestUri = uri,
                RequestUrl = uri?.AbsolutePath,
                //Subscription = requestResponseModel.Subscription,
                //SubscriptionApi = requestResponseModel.SubscriptionApi,
                ContentEncoding = dispatcherMessage.ContentEncoding,
                ContentType = dispatcherMessage.ContentType,
                HttpMethod = dispatcherMessage.HttpMethod,
                RequestType = dispatcherMessage.RequestResponse.RequestType,
                RequestId = dispatcherMessage.RequestId,
                RequestSenderIp = dispatcherMessage.RequestResponse.RequestSenderIp,
                IsRequestAsync = dispatcherMessage.RequestResponse.IsRequestAsync,

                RequestBodyBytes = dispatcherMessage.SecondaryBodyBytes ?? dispatcherMessage.BodyBytes,// .RequestResponse.RequestBodyBytes,
                RequestBodyJson = (dispatcherMessage.SecondaryBodyBytes ?? dispatcherMessage.BodyBytes).ConvertToString(),
                RequestHeaders = dispatcherMessage.RequestHeaders,
                HttpRequestCallType = callType
            });
        }
    }
}
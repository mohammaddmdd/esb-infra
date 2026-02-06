using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Service
{
    public class BusinessRuleEngineService : IBusinessRuleEngineService
    {
        private readonly ILogger _logger;

        public BusinessRuleEngineService(ILogger<BusinessRuleEngineService> logger)
        {
            _logger = logger;
        }

        public (bool IsSuccess, IEnumerable<RuleEngineServiceModel> ServiceList, ResponseMessage FailedResponse) Calculate(RequestResponseModel requestResponse)
        {
            (bool IsSuccess, ICollection<RuleEngineServiceModel> ServiceList, ResponseMessage FailedResponse) result = (true, null, null);


            var moduleApiRules = requestResponse.Module.RequestModuleApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.ServiceOriented && w.BusinessRuleItems.Any()).ToList();

            var subscriptionApiRules = requestResponse.SubscriptionApi?.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.ServiceOriented && w.BusinessRuleItems.Any()).ToList();

            result.ServiceList = CalculateRequestModels(moduleApiRules, subscriptionApiRules);

            if (result.ServiceList == null)
                _logger.LogInformation("BRServiceCalcRequest Res: Empty");

            if (result.ServiceList != null && !CalculateRequestValue(requestResponse, result.ServiceList))
            {
                _logger.LogInformation("BRServiceCalcRequestValue Res: Empty");
                var firstRecord = result.ServiceList?.Where(x => !string.IsNullOrEmpty(x.JsonRequest)).FirstOrDefault();
                if (firstRecord != null)
                {
                    result.FailedResponse = new ResponseMessage
                    {
                        HttpStatusCode = firstRecord.ErrorStatusCode.GetValueOrDefault(),
                        Content = string.IsNullOrWhiteSpace(firstRecord.JsonRequest) ?
                        new { IsSuccess = false, Message = "خطا در تنظیمات قوانین", RsCode = 0 }.ToJson() : 
                        (string)firstRecord.JsonRequest.ToSafeString().JsonDeserialize<object>()
                    };
                }
                result.IsSuccess = false;

            }

            result.ServiceList = result.ServiceList?.Where(x => !string.IsNullOrEmpty(x.JsonRequest)).ToList();
            return result;
        }

        #region PrivateMethods

        private ICollection<RuleEngineServiceModel> CalculateRequestModels(ICollection<BusinessRuleModel> moduleApiRules, ICollection<BusinessRuleModel> subscriptionApiRules)
        {
            try
            {
                var serviceList = new List<RuleEngineServiceModel>();

                if (moduleApiRules != null && moduleApiRules.Any())
                {
                    foreach (var rule in moduleApiRules)
                    {
                        var serviceRuleEngine = new RuleEngineServiceModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            serviceRuleEngine.Items.Add(RuleEngineServiceItemModel.Create(item));

                        serviceList.Add(serviceRuleEngine);
                    }
                }

                if (subscriptionApiRules != null && subscriptionApiRules.Any())
                {
                    foreach (var rule in subscriptionApiRules)
                    {
                        var serviceRuleEngine = new RuleEngineServiceModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            serviceRuleEngine.Items.Add(RuleEngineServiceItemModel.Create(item));

                        serviceList.Add(serviceRuleEngine);
                    }
                }

                return serviceList.Any() ? serviceList : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalcReqModels");
                return null;
            }
        }

        private bool CalculateRequestValue(RequestResponseModel requestResponse, ICollection<RuleEngineServiceModel> serviceList)
        {
            try
            {
                foreach (var serviceObj in serviceList)
                {
                    var inputTypes = serviceObj.Items.Select(s => s.InputPlace).Distinct().ToList();

                    foreach (var inputType in inputTypes)
                    {
                        switch (inputType)
                        {
                            case InputPlace.Body:
                                {
                                    serviceObj.CalculateJson(requestResponse.RequestBodyJson, InputPlace.Body, requestResponse.RequestType != "Restful");
                                    break;
                                }
                            case InputPlace.Header:
                                {
                                    serviceObj.CalculateHeader(requestResponse.RequestHeaders);
                                    break;
                                }
                            case InputPlace.QueryString:
                                {
                                    serviceObj.CalculateQueryString(requestResponse.RequestUri);
                                    break;
                                }
                            case InputPlace.ClientEntity:
                                {
                                    serviceObj.CalculateJson(requestResponse.ClientJson, InputPlace.ClientEntity, false);
                                    break;
                                }
                            case InputPlace.OAuth:
                                {
                                    serviceObj.CalculateOauthToken(requestResponse.TokenPayload);
                                    break;
                                }
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }

                    var jObject = new JObject();

                    var common = RuleEngineBasicMediatorModel.Set(serviceObj);
                    foreach (var item in serviceObj.Items)
                    {
                        var obj = RuleEngineServiceMediatorModel.Set(common, item);
                        jObject.Add(item.PropName, JObject.FromObject(obj));
                    }

                    if (jObject.HasValues)
                        serviceObj.JsonRequest = jObject.ToString(Formatting.None);



                    foreach (var item in serviceObj.Items)
                        item.Values = item.Values.Where(x => !string.IsNullOrEmpty(x?.ToString())).ToList();


                    var mandetoryList = (serviceObj.Items.Where(x => x.IsMandetory && x.Values.Count == 0));
                    if (mandetoryList.Any())
                    {
                        var mandetory = mandetoryList.FirstOrDefault();
                        serviceObj.JsonRequest = mandetory.SpecificError?.ToSafeJson();
                        _logger.LogError($"Field {mandetory?.InputSelectorString} in {serviceObj.Title} is mandetory.");
                        return false;
                    }

                    serviceObj.Items = serviceObj.Items.Where(x => x.Values.Count > 0).ToList();
                    if (serviceObj.Items.Count == 0)
                    {
                        serviceObj.JsonRequest = null;
                    }
                    //else
                    //    serviceObj.JsonRequest = RuleEngineServiceMediatorModel.Set(internalObj)?.ToSafeJson();


                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalcReqValue");
                return false;
            }
        }

        #endregion
    }
}
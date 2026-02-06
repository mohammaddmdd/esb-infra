using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Internal
{
    public class BusinessRuleEngineInternal : IBusinessRuleEngineInternal
    {
        private readonly ILogger _logger;

        public BusinessRuleEngineInternal(ILogger<BusinessRuleEngineInternal> logger)
        {
            _logger = logger;
        }

        public (bool IsSuccess, IEnumerable<RuleEngineInternalModel> InternalList, ResponseMessage FailedResponse) Calculate(RequestResponseModel requestResponse)
        {

            (bool IsSuccess, ICollection<RuleEngineInternalModel> InternalList, ResponseMessage FailedResponse) result = (true, null, null);

            var moduleApiRules = requestResponse.Module.RequestModuleApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.Internal && w.BusinessRuleItems.Any()).ToList();

            var subscriptionApiRules = requestResponse.SubscriptionApi?.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.Internal && w.BusinessRuleItems.Any()).ToList();

            result.InternalList = CalculateRequestModels(moduleApiRules, subscriptionApiRules);

            if (result.InternalList == null)
                _logger.LogInformation("BRInternalCalcRequest Res: Empty");

            if (result.InternalList != null && !CalculateRequestValue(requestResponse, result.InternalList))
            {
                _logger.LogInformation("BRInternalCalcRequestValue Res: Empty");
                var firstRecord = result.InternalList?.Where(x => !string.IsNullOrEmpty(x.JsonRequest)).FirstOrDefault();
                if (firstRecord != null)
                {
                    result.FailedResponse = new ResponseMessage
                    {
                        HttpStatusCode = firstRecord.ErrorStatusCode.GetValueOrDefault(),
                        Content = firstRecord.JsonRequest.ToString()
                    };
                }
                result.IsSuccess = false;
                return result;
            }

            result.InternalList = result.InternalList?.Where(x => !string.IsNullOrEmpty(x.JsonRequest)).ToList();

            return result;
        }

        #region PrivateMethods

        private ICollection<RuleEngineInternalModel> CalculateRequestModels(ICollection<BusinessRuleModel> moduleApiRules, ICollection<BusinessRuleModel> subscriptionApiRules)
        {

            try
            {
                var internalList = new List<RuleEngineInternalModel>();

                if (moduleApiRules != null && moduleApiRules.Any())
                {
                    foreach (var rule in moduleApiRules)
                    {
                        var internalRuleEngine = new RuleEngineInternalModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            internalRuleEngine.Items.Add(RuleEngineInternalItemModel.Create(item));

                        internalList.Add(internalRuleEngine);
                    }
                }

                if (subscriptionApiRules != null && subscriptionApiRules.Any())
                {
                    foreach (var rule in subscriptionApiRules)
                    {
                        var internalRuleEngine = new RuleEngineInternalModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            internalRuleEngine.Items.Add(RuleEngineInternalItemModel.Create(item));

                        internalList.Add(internalRuleEngine);

                    }
                }

                return internalList.Any() ? internalList : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalculateRequestInternal");
                return null;
            }
        }

        private bool CalculateRequestValue(RequestResponseModel requestResponse, ICollection<RuleEngineInternalModel> internalList)
        {
            try
            {
                foreach (var internalObj in internalList)
                {
                    var inputTypes = internalObj.Items.Select(s => s.InputPlace).Distinct().ToList();

                    foreach (var inputType in inputTypes)
                    {
                        switch (inputType)
                        {
                            case InputPlace.Body:
                                {
                                    internalObj.CalculateJson(requestResponse.RequestBodyJson, InputPlace.Body, requestResponse.RequestType != "Restful");
                                    break;
                                }
                            case InputPlace.Header:
                                {
                                    internalObj.CalculateHeader(requestResponse.RequestHeaders);
                                    break;
                                }
                            case InputPlace.QueryString:
                                {
                                    internalObj.CalculateQueryString(requestResponse.RequestUri);
                                    break;
                                }
                            case InputPlace.ClientEntity:
                                {
                                    internalObj.CalculateJson(requestResponse.ClientJson, InputPlace.ClientEntity, false);
                                    break;
                                }
                            case InputPlace.OAuth:
                                {
                                    internalObj.CalculateOauthToken(requestResponse.TokenPayload);
                                    break;
                                }
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }

                    foreach (var item in internalObj.Items)
                        item.Values = item.Values.Where(x => !string.IsNullOrEmpty(x?.ToString())).ToList();


                    var mandetoryList = (internalObj.Items?.Where(x => x.IsMandetory && x.Values.Count == 0));
                    if (mandetoryList.Any())
                    {
                        var mandetory = mandetoryList.FirstOrDefault();
                        internalObj.JsonRequest = mandetory?.SpecificError; // RuleEngineInternalMediatorModel.Set(internalObj)?.ToSafeJson();//mandetory?.SpecificError;
                        _logger.LogError($"Field {mandetoryList.FirstOrDefault()?.InputSelectorString} in {internalObj.Title} is mandetory.");
                        return false;
                    }
                    internalObj.Items = internalObj.Items.Where(x => x.Values.Count > 0).ToList();
                    if (internalObj.Items.Count == 0)
                        internalObj.JsonRequest = null;
                    else
                        internalObj.JsonRequest = RuleEngineInternalMediatorModel.Set(internalObj)?.ToSafeJson();

                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalcReqInternal");
                return false;
            }
        }

        #endregion

    }
}
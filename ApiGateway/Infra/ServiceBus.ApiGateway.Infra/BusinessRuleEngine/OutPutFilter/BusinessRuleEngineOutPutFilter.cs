using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
using ServiceBus.ApiGateway.Core.Business.Models;


namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.OutPutFilter
{
    public class BusinessRuleEngineOutPutFilter : IBusinessRuleEngineOutPutFilter
    {
        private readonly ILogger _logger;

        public BusinessRuleEngineOutPutFilter(ILogger<BusinessRuleEngineOutPutFilter> logger)
        {
            _logger = logger;
        }

        (bool IsSuccess, IEnumerable<RuleEngineOutPutFilterModel> OutPutFilterList, ResponseMessage FailedResponse) IBusinessRuleEngineOutPutFilter.Calculate(RequestResponseModel requestResponse)
        {
            (bool IsSuccess, ICollection<RuleEngineOutPutFilterModel> OutPutFilterList, ResponseMessage FailedResponse) result = (true, null, null);

            var moduleApiRules = requestResponse.Module.RequestModuleApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.OutPutFilter && w.BusinessRuleItems.Any()).ToList();

            var subscriptionApiRules = requestResponse.SubscriptionApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.OutPutFilter && w.BusinessRuleItems.Any()).ToList();


            result.OutPutFilterList = CalculateRequestModels(moduleApiRules, subscriptionApiRules);

            if (result.OutPutFilterList == null)
                _logger.LogInformation("BROutPutFilterCalcRequest Res: Empty");

            if (result.OutPutFilterList != null && !CalculateRequestValue(requestResponse, result.OutPutFilterList))
            {
                _logger.LogInformation("BROutPutFilterCalcRequestValue Res: Empty");
                var firstRecord = result.OutPutFilterList?.Where(x => x.Items.Any(y => y.ExpectedValues.Count == 0)).FirstOrDefault();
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

            result.OutPutFilterList = result.OutPutFilterList?.Where(x => !string.IsNullOrEmpty(x.JsonRequest)).ToList();

            return result;
        }

        #region PrivateMethods

        private ICollection<RuleEngineOutPutFilterModel> CalculateRequestModels(ICollection<BusinessRuleModel> moduleApiRules, ICollection<BusinessRuleModel> subscriptionApiRules)
        {

            try
            {
                var outPutFilterList = new List<RuleEngineOutPutFilterModel>();

                if (moduleApiRules != null && moduleApiRules.Any())
                {
                    foreach (var rule in moduleApiRules)
                    {
                        var outPutFilterRuleEngine = new RuleEngineOutPutFilterModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            outPutFilterRuleEngine.Items.Add(RuleEngineOutPutFilterItemModel.Create(item));

                        outPutFilterList.Add(outPutFilterRuleEngine);
                    }
                }

                if (subscriptionApiRules != null && subscriptionApiRules.Any())
                {
                    foreach (var rule in subscriptionApiRules)
                    {
                        var outPutFilterRuleEngine = new RuleEngineOutPutFilterModel
                        {
                            GeneralError = rule.GeneralError,
                            ErrorStatusCode = rule.ErrorStatusCode,
                            SpecialError = rule.SpecialError,
                            MediatorSteps = rule.MediatorSteps,
                            Title = rule.Title
                        };

                        foreach (var item in rule.BusinessRuleItems)
                            outPutFilterRuleEngine.Items.Add(RuleEngineOutPutFilterItemModel.Create(item));

                        outPutFilterList.Add(outPutFilterRuleEngine);
                    }
                }

                return outPutFilterList.Any() ? outPutFilterList : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalculateRequestOutPutFilter");
                return null;
            }
        }

        private bool CalculateRequestValue(RequestResponseModel requestResponse, ICollection<RuleEngineOutPutFilterModel> outPutFilterList)
        {
            try
            {
                foreach (var outPutFilterObj in outPutFilterList)
                {
                    var inputTypes = outPutFilterObj.Items.Select(s => s.InputPlace).Distinct().ToList();

                    outPutFilterObj.CalculateJson(requestResponse.ResponseBody, requestResponse.RequestType != "Restful");
                    var tempField = string.Join(",", outPutFilterObj.Items.FirstOrDefault(x => x.IsMandetory)?.ExpectedValues ?? new List<string>());
                    foreach (var inputType in inputTypes)
                    {
                        switch (inputType)
                        {
                            case InputPlace.Body:
                                {
                                    outPutFilterObj.CalculateJsonExpectedValue(requestResponse.RequestBodyJson);
                                    break;
                                }
                            case InputPlace.Header:
                                {
                                    outPutFilterObj.CalculateHeaderExpectedValue(requestResponse.RequestHeaders);
                                    break;
                                }
                            case InputPlace.QueryString:
                                {
                                    outPutFilterObj.CalculateQueryStringExpectedValue((NameValueCollection)requestResponse.QueryString);
                                    break;
                                }
                            case InputPlace.ClientEntity:
                                {
                                    outPutFilterObj.CalculateJsonExpectedValue(requestResponse.ClientJson);
                                    break;
                                }
                            case InputPlace.OAuth:
                                {
                                    outPutFilterObj.CalculateOauthTokenExpectedValue(requestResponse.TokenPayload);
                                    break;
                                }
                            case InputPlace.Static:
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }

                    foreach (var item in outPutFilterObj.Items)
                        item.ExpectedValues = item.ExpectedValues.Where(x => !string.IsNullOrEmpty(x?.ToString())).ToList();


                    var mandetoryList = (outPutFilterObj.Items?.Where(x => x.IsMandetory && x.ExpectedValues.Count == 0));
                    if (mandetoryList.Any())
                    {
                        var mandetory = mandetoryList.FirstOrDefault();
                        outPutFilterObj.JsonRequest = mandetory?.SpecificError;
                        _logger.LogError($"Field {tempField} in {outPutFilterObj.Title} is mandetory.");
                        return false;
                    }
                    outPutFilterObj.Items = outPutFilterObj.Items.Where(x => x.ExpectedValues.Count > 0).ToList();
                    if (outPutFilterObj.Items.Count == 0)
                        outPutFilterObj.JsonRequest = null;
                    else
                        outPutFilterObj.JsonRequest = RuleEngineOutPutFilterMediatorModel.Set(outPutFilterObj)?.ToSafeJson();

                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalcReqOutPutFilter");
                return false;
            }
        }

        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;


namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Output
{
    public class BusinessRuleEngineOutput : IBusinessRuleEngineOutput
    {
        private readonly ILogger _logger;

        public BusinessRuleEngineOutput(ILogger<BusinessRuleEngineOutput> logger)
        {
            _logger = logger;
        }
        public RuleEngineOutputModel Calculate(RequestResponseModel requestResponse)
        {
            var moduleApiRules = requestResponse.Module.RequestModuleApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.OuTPut && w.BusinessRuleOutput?.Items != null && w.BusinessRuleOutput.Items.Any()).FirstOrDefault();

            var subscriptionApiRules = requestResponse.SubscriptionApi.BusinessRules
                ?.Where(w => w.RuleType == RuleTemplateType.OuTPut && w.BusinessRuleOutput?.Items != null && w.BusinessRuleOutput.Items.Any()).FirstOrDefault();

            var outputReq = CalculateRequestModels(moduleApiRules, subscriptionApiRules);

            if (outputReq == null)
                _logger.LogInformation("BROutputReq Res: Empty");

            if (outputReq != null && !CalculateRequestValue(requestResponse,outputReq))
                _logger.LogInformation("BROutputReqValue Res: Empty");

            return outputReq;
        }

        #region PrivateMethods

        private RuleEngineOutputModel CalculateRequestModels(BusinessRuleModel moduleApiRule, BusinessRuleModel subscriptionApiRule)
        {
            var resultData = new RuleEngineOutputModel();
            try
            {
                var whiteList = new List<string>();
                var blackList = new List<string>();
                var isBlackList = false;
                if (moduleApiRule != null)
                {
                    if (moduleApiRule.BusinessRuleOutput.IsBlackList)
                    {
                        blackList = moduleApiRule.BusinessRuleOutput.Items;
                        isBlackList = true;
                    }
                    else
                        whiteList = moduleApiRule.BusinessRuleOutput.Items;

                    resultData.Title = moduleApiRule.Title;
                    resultData.SpecialError = moduleApiRule.SpecialError;
                    resultData.ErrorStatusCode = moduleApiRule.ErrorStatusCode;
                    resultData.GeneralError = moduleApiRule.GeneralError;
                    resultData.MediatorSteps = moduleApiRule.MediatorSteps;
                }

                if (subscriptionApiRule != null)
                {
                    if (subscriptionApiRule.BusinessRuleOutput.IsBlackList)
                    {
                        if (blackList.Any())
                        {
                            blackList.AddRange(subscriptionApiRule.BusinessRuleOutput.Items);
                            var temp = blackList.Distinct().ToList();
                            blackList = temp;
                        }
                        else if (whiteList.Any())
                        {
                            var temp = whiteList.Except(subscriptionApiRule.BusinessRuleOutput.Items).ToList();
                            whiteList = temp;
                            isBlackList = false;
                        }
                        else
                        {
                            blackList = subscriptionApiRule.BusinessRuleOutput.Items;
                            isBlackList = true;
                        }
                    }
                    else if (!blackList.Any() && !whiteList.Any())
                    {
                        whiteList = subscriptionApiRule.BusinessRuleOutput.Items;
                        isBlackList = false;
                    }

                    resultData.Title = subscriptionApiRule.Title;
                    resultData.SpecialError = subscriptionApiRule.SpecialError;
                    resultData.ErrorStatusCode = subscriptionApiRule.ErrorStatusCode;
                    resultData.GeneralError = subscriptionApiRule.GeneralError;
                    resultData.MediatorSteps = subscriptionApiRule.MediatorSteps;
                }

                resultData.Items = isBlackList ? blackList : whiteList;
                resultData.IsBlackList = isBlackList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} CalcBROutput");
                return null;
            }

            return resultData;
        }

        private bool CalculateRequestValue(RequestResponseModel requestResponse,RuleEngineOutputModel outputReq)
        {
            try
            {
                outputReq.JsonRequest = RuleEngineOutputMediatorModel.Set(requestResponse.ResponseBody,outputReq).ToSafeJson();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} BROutputReqValue");
                return false;
            }
        }

        #endregion
    }
}

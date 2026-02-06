using Mediator.BusinessRuleService.IsValidAccountLight.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.BusinessRuleService.IsValidAccountLight.Helper
{
    public class CommonHelper
    {
        public static void CheckAccountNumberOrIban(DispatcherMessage dispatcherMessage, string customerDepositsInfo, string accountNumberOrIban, InputRequestModel requestModel, string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                var result = customerDepositsInfo.JsonDeserialize<CustomerAccountsLightVO>();
                if (!result.AccountLightList.AccountLightVO.Any(x => x.AccNum == accountNumberOrIban || x.Iban?.ToUpper() == accountNumberOrIban.ToUpper()))
                {
                    dispatcherMessage.StatusCode = (HttpStatusCode)requestModel.AccountNumber.ErrorStatusCode;
                    dispatcherMessage.EndPointResponse = requestModel.AccountNumber.Common.GeneralError;
                    dispatcherMessage.IsSuccessStatusCode = false;
                }
            }

            dispatcherMessage.IsPreMediationStep = true;

            if (dispatcherMessage.GetExtraValues().Keys.Any(a => a == "MediatorStepKind"))
                dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind =
                    dispatcherMessage.GetExtraValue<MediatorStepKind>("MediatorStepKind");
        }

        public static void ValidateRequests(string accountNumberOrIban, string customerNumber, RuleEngineServiceMediatorModel AccountNumber, RuleEngineServiceMediatorModel CustomerNumber, DispatcherMessage dispatcherMessage, string UserId)
        {
            if ((!string.IsNullOrEmpty(customerNumber) && !IsDigit(customerNumber)))
                throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "CustomerNumber" } });

            if (string.IsNullOrEmpty(accountNumberOrIban))
            {
                dispatcherMessage.EndPointResponse = AccountNumber.SpecificError;
                dispatcherMessage.IsSuccessStatusCode = false;
                dispatcherMessage.StatusCode = (HttpStatusCode)AccountNumber.ErrorStatusCode;
            }
            if (string.IsNullOrEmpty(customerNumber) && string.IsNullOrEmpty(UserId))
            {
                dispatcherMessage.EndPointResponse = CustomerNumber.SpecificError;
                dispatcherMessage.IsSuccessStatusCode = false;
                dispatcherMessage.StatusCode = (HttpStatusCode)CustomerNumber.ErrorStatusCode;
            }
        }

        public async static void SetDataInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string json)
        {
            var accountInfoCacheExpiryTime = SystemSettings.RequestManagerOptions.MediatorOptions["AccountInfoCacheExpiryTime"];
            var cacheExpiryInSecond = long.Parse(accountInfoCacheExpiryTime);
            var expiry = TimeSpan.FromSeconds(cacheExpiryInSecond);

            await requestManager.SetRequestCache(new EsbCacheItemModel
            {
                CacheKey = dispatcherMessage.GetExtraValue<string>("CustomerKey"),
                ExpireTime = expiry,
                EsbCacheItem = new EsbCacheItem
                {
                    Response = json,
                    CacheDateTime = DateTime.Now,
                    Content_Type = "application/json",
                    StatusCode = HttpStatusCode.OK
                }
            },
            dispatcherMessage);
        }

        private static bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }
    }
}

using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.BusinessRuleService.IsValidAccount
{
    public class Mediator : IMediator
    {
        private const string LockName = "DepositsInfoLock";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("MediatorStepKind", dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind);


                // This is for ruleEngine bug Remove after bugfix
                var hasSteps = dispatcherMessage.RequestResponse.Module.RequestModuleApi?.ModuleApiSteps?.Any();
                if (hasSteps.GetValueOrDefault(false))
                    if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind == MediatorStepKind.SelfCallEsb)
                        dispatcherMessage.SetExtraValue("MediatorStepKind", dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind);

                dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind = MediatorStepKind.Standard;

                var reqModel = dispatcherMessage.Body.JsonDeserialize<RequestModel>();

                var accountNumberOrIban = reqModel.AccountNumber.Values?.FirstOrDefault()?.ToString();
                var customerNumber = reqModel.CustomerNumber.Values?.FirstOrDefault()?.ToString();
                var userId = reqModel.BusinessToken?.Values?.FirstOrDefault()?.ToSafeString();
                ValidateRequests(accountNumberOrIban, customerNumber, reqModel.AccountNumber, reqModel.CustomerNumber, dispatcherMessage, userId);

                dispatcherMessage.SetExtraValue("AccountNumberMediatorModel", reqModel.AccountNumber);
                dispatcherMessage.SetExtraValue("AccountNumberOrIban", accountNumberOrIban);

                var key = $"DepositsInfoForCustomer{customerNumber?.Trim()}";
                dispatcherMessage.SetExtraValue("CustomerKey", key);
                var cacheResult = await requestManager.GetCachedRequest(key);

                if (string.IsNullOrEmpty(cacheResult?.Response) && string.IsNullOrEmpty(userId))
                {
                    await cacheService.GetLock(LockName);
                    cacheResult = await requestManager.GetCachedRequest(key);
                    if (string.IsNullOrEmpty(cacheResult?.Response) && string.IsNullOrEmpty(userId))
                    {
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(customerNumber);
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    }
                    else
                    {
                        CheckAccountNumberOrIban(dispatcherMessage, cacheResult?.Response, accountNumberOrIban, reqModel, userId);
                        await cacheService.ReleaseLock(LockName);
                    }
                }
                else
                {
                    CheckAccountNumberOrIban(dispatcherMessage, cacheResult?.Response, accountNumberOrIban, reqModel, userId);
                }
            }
            catch (MediatorException)
            {
                await cacheService.ReleaseLock(LockName);
                throw;
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(LockName);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.GetExtraValues().Keys.Any(a => a == "MediatorStepKind"))
                    dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind =
                        dispatcherMessage.GetExtraValue<MediatorStepKind>("MediatorStepKind");

                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerDepositsInfoVO>());

                var accountNumberMediatorModel = dispatcherMessage.GetExtraValue<RuleEngineServiceMediatorModel>("AccountNumberMediatorModel");

                if (deserializedResult is CustomerDepositsInfoVO)
                {
                    var result = deserializedResult as CustomerDepositsInfoVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    if (result.RsCode.ToLower() == "de_01")
                    {
                        var accountNumberOrIban = dispatcherMessage.GetExtraValue<string>("AccountNumberOrIban");
                        if (!result.DepositInfoVOs.DepositInfoLightVO.Any(x => x.DepositNumber == accountNumberOrIban || x.DepositIban?.ToUpper() == accountNumberOrIban.ToUpper()))
                        {
                            dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberMediatorModel.ErrorStatusCode;
                            dispatcherMessage.EndPointResponse = accountNumberMediatorModel.Common.GeneralError;
                            dispatcherMessage.IsSuccessStatusCode = false;
                        }
                        SetDataInCache(dispatcherMessage, requestManager, result.ToJson());
                    }
                    else
                    {
                        dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberMediatorModel.ErrorStatusCode;
                        dispatcherMessage.IsSuccessStatusCode = false;
                        dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(string.IsNullOrEmpty(result.ErrorMessage) ? message.FaMessage : result.ErrorMessage, message.RsCode);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberMediatorModel.ErrorStatusCode;
                    dispatcherMessage.IsSuccessStatusCode = false;
                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(result.errorMessage, message.RsCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            finally
            {
                await cacheService.ReleaseLock(LockName);
            }
        }

        #region Private Methods
        private static void CheckAccountNumberOrIban(DispatcherMessage dispatcherMessage, string customerDepositsInfo, string accountNumberOrIban, RequestModel requestModel, string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                var result = customerDepositsInfo.JsonDeserialize<CustomerDepositsInfoVO>();
                if (!result.DepositInfoVOs.DepositInfoLightVO.Any(x => x.DepositNumber == accountNumberOrIban || x.DepositIban?.ToUpper() == accountNumberOrIban.ToUpper()))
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

        private string GenerateXmlRequest(string customerNumber)
        {
            var username = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = SystemSettings.RequestManagerOptions.MediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                         <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns"" currentBranch=""{currentBranch}"">
                                             <usecase usePattern=""true"" pattern=""get-customer-deposits-info-light.txt"" subsystem=""deposit"" name=""get-customer-deposits-info-light"">
                                                <request no=""1"">
                                                    <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                                                    <parameter key=""depositNumber"" value="""" type=""constant""/>
                                                </request>
                                              </usecase>
                                             </usecases>
                                          </list>";

        }

        private async void SetDataInCache(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string json)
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

        private string SetUnsuccessfulResult(string message, int rsCode)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message,
            }.ToJson();
        }

        private static void ValidateRequests(string accountNumberOrIban, string customerNumber, RuleEngineServiceMediatorModel AccountNumber, RuleEngineServiceMediatorModel CustomerNumber, DispatcherMessage dispatcherMessage, string UserId)
        {
            if ((!string.IsNullOrEmpty(customerNumber) && !IsDigit(customerNumber)) && string.IsNullOrEmpty(UserId))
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

        private static bool IsDigit(string value)
        {
            return value.All(char.IsDigit);
        }
        #endregion
    }
}

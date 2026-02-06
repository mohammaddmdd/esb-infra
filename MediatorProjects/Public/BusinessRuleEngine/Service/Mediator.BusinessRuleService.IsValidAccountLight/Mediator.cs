using Mediator.BusinessRuleService.IsValidAccountLight.Helper;
using Mediator.BusinessRuleService.IsValidAccountLight.Models;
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
using System.Net;

namespace Mediator.BusinessRuleService.IsValidAccountLight
{
    public class Mediator : IMediator
    {
        private const string LockName = "DepositsInfoLightLock";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("MediatorStepKind", dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind);

                var hasSteps = dispatcherMessage.RequestResponse.Module.RequestModuleApi?.ModuleApiSteps?.Any();
                if (hasSteps.GetValueOrDefault(false))
                    if (dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind == MediatorStepKind.SelfCallEsb)
                        dispatcherMessage.SetExtraValue("MediatorStepKind", dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind);

                dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].MediatorStepKind = MediatorStepKind.Standard;

                var reqModel = dispatcherMessage.Body.JsonDeserialize<InputRequestModel>();

                var accountNumberOrIban = reqModel.AccountNumber.Values?.FirstOrDefault()?.ToString();
                var customerNumber = reqModel.CustomerNumber.Values?.FirstOrDefault()?.ToString();
                var userId = reqModel.BusinessToken?.Values?.FirstOrDefault()?.ToSafeString();
                CommonHelper.ValidateRequests(accountNumberOrIban, customerNumber, reqModel.AccountNumber, reqModel.CustomerNumber, dispatcherMessage, userId);

                dispatcherMessage.SetExtraValue("AccountNumberLightMediatorModel", reqModel.AccountNumber);
                dispatcherMessage.SetExtraValue("AccountNumberOrIban", accountNumberOrIban);

                var key = $"DepositsInfoLightForCustomer{customerNumber?.Trim()}";
                dispatcherMessage.SetExtraValue("CustomerKey", key);
                var cacheResult = await requestManager.GetCachedRequest(key);

                if (string.IsNullOrEmpty(cacheResult?.Response) && string.IsNullOrEmpty(userId))
                {
                    await cacheService.GetLock(LockName);
                    cacheResult = await requestManager.GetCachedRequest(key);
                    if (string.IsNullOrEmpty(cacheResult?.Response) && string.IsNullOrEmpty(userId))
                    {
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, customerNumber);
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    }
                    else
                    {
                        CommonHelper.CheckAccountNumberOrIban(dispatcherMessage, cacheResult?.Response, accountNumberOrIban, reqModel, userId);
                        await cacheService.ReleaseLock(LockName);
                    }
                }
                else
                {
                    CommonHelper.CheckAccountNumberOrIban(dispatcherMessage, cacheResult?.Response, accountNumberOrIban, reqModel, userId);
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
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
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
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerAccountsLightVO>());

                var accountNumberLightMediatorModel = dispatcherMessage.GetExtraValue<RuleEngineServiceMediatorModel>("AccountNumberLightMediatorModel");

                if (deserializedResult is CustomerAccountsLightVO)
                {
                    var result = deserializedResult as CustomerAccountsLightVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    if (result.rsCode.ToLower() == "de_01")
                    {
                        var accountNumberOrIban = dispatcherMessage.GetExtraValue<string>("AccountNumberOrIban");
                        if (!result.AccountLightList.AccountLightVO.Any(x => x.AccNum == accountNumberOrIban || x.Iban?.ToUpper() == accountNumberOrIban.ToUpper()))
                        {
                            dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberLightMediatorModel.ErrorStatusCode;
                            dispatcherMessage.EndPointResponse = accountNumberLightMediatorModel.Common.GeneralError;
                            dispatcherMessage.IsSuccessStatusCode = false;
                        }
                        CommonHelper.SetDataInCache(dispatcherMessage, requestManager, result.ToJson());
                    }
                    else
                    {
                        dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberLightMediatorModel.ErrorStatusCode;
                        dispatcherMessage.IsSuccessStatusCode = false;
                        dispatcherMessage.EndPointResponse = ResultModel.SetUnsuccessfulResult(string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage, message.RsCode);
                    }
                }
                else
                {
                    var result = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.rsCode);
                    dispatcherMessage.StatusCode = (HttpStatusCode)accountNumberLightMediatorModel.ErrorStatusCode;
                    dispatcherMessage.IsSuccessStatusCode = false;
                    dispatcherMessage.EndPointResponse = ResultModel.SetUnsuccessfulResult(result.errorMessage, message.RsCode);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
            finally
            {
                await cacheService.ReleaseLock(LockName);
            }
        }
    }
}

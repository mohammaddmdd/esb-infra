using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Polly;
using static Mediator.BusinessRuleService.IsValidClientAccountNumbers.ResponseModel;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.BusinessRuleService.IsValidClientAccountNumbers
{
    public class Mediator : IMediator
    {
        private const string LockName = "DepositsInfoLock";

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.Body.JsonDeserialize<RequestModel>();

                var customerNumber = dispatcherMessage.Client.CIFNickname;

                var specificError = string.Empty;
                int? errorStatusCode = 400;
                var totalAccounts = new List<object>();
                if (requestModel.AccountNumber?.Values != null && requestModel.AccountNumber.Values.Any())
                {
                    var accountNumbers = requestModel.AccountNumber.Values;

                    if (requestModel.IsSourceAccount?.Values != null && requestModel.IsSourceAccount.Values.Any())
                    {
                        var isSourceAccountList = requestModel.IsSourceAccount.Values;

                        for (int i = 0; i < isSourceAccountList.Count; i++)
                            if ((bool)isSourceAccountList[i] == true)
                                totalAccounts.Add(accountNumbers[i]);
                    }
                    else
                        totalAccounts = accountNumbers;

                    specificError = requestModel.AccountNumber.SpecificError;
                    errorStatusCode = requestModel.AccountNumber.ErrorStatusCode ?? errorStatusCode;
                }

                if (requestModel.SourceAccountNumber?.Values != null && requestModel.SourceAccountNumber.Values.Any())
                {
                    totalAccounts.AddRange(requestModel.SourceAccountNumber?.Values);
                    specificError = requestModel.SourceAccountNumber.SpecificError;
                    errorStatusCode = requestModel.SourceAccountNumber.ErrorStatusCode ?? errorStatusCode;
                }
                if (requestModel.DestinationAccountNumber?.Values != null && requestModel.DestinationAccountNumber.Values.Any())
                {
                    totalAccounts.AddRange(requestModel.DestinationAccountNumber?.Values);
                    specificError = requestModel.DestinationAccountNumber.SpecificError;
                    errorStatusCode = requestModel.DestinationAccountNumber.ErrorStatusCode ?? errorStatusCode;
                }

                if (!totalAccounts.Any(x => !string.IsNullOrEmpty(x.ToSafeString())))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                dispatcherMessage.SetExtraValue("TotalAccounts", totalAccounts.ConvertAll(x => x.ToSafeString()));
                dispatcherMessage.SetExtraValue("SpecificError", specificError);
                dispatcherMessage.SetExtraValue("ErrorStatusCode", errorStatusCode);

                var key = $"DepositsInfoForCustomer{customerNumber.Trim()}";
                dispatcherMessage.SetExtraValue("CustomerKey", key);
                var cacheResult = await requestManager.GetCachedRequest(key);
                if (string.IsNullOrEmpty(cacheResult?.Response))
                {
                    await cacheService.GetLock(LockName);
                    cacheResult = await requestManager.GetCachedRequest(key);

                    if (string.IsNullOrEmpty(cacheResult?.Response))
                    {
                        dispatcherMessage.X_Www_Form_Urlencoded_Content = GenerateXmlRequest(customerNumber);
                        dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    }
                    else
                    {
                        await CheckAccountNumberOrIban(dispatcherMessage, requestManager, cacheResult.Response, totalAccounts, requestModel, specificError);
                        await cacheService.ReleaseLock(LockName);
                    }
                }
                else
                {
                    await CheckAccountNumberOrIban(dispatcherMessage, requestManager, cacheResult.Response, totalAccounts, requestModel, specificError);
                }
            }
            catch (MediatorException ex)
            {
                logger.LogInformation(ex.Message, ex);
                await cacheService.ReleaseLock(LockName);
                SetUnsuccessfulResult(dispatcherMessage, ex.Message, ex.RsCode);
            }
            catch (Exception ex)
            {
                await cacheService.ReleaseLock(LockName);
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CustomerDepositsInfoVO>());

                var totalAccountsExtraValue = dispatcherMessage.GetExtraValue<List<string>>("TotalAccounts");

                if (deserializedResult is CustomerDepositsInfoVO result)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    if (message.RsCode == 1)
                    {
                        var accounts = result.DepositInfoVOs.DepositInfoLightVO.SelectMany(x => new List<string> { x.DepositNumber, x.DepositIban });
                        var isValid = !totalAccountsExtraValue.Except(accounts).Any();

                        if (!isValid)
                        {
                            var specificError = dispatcherMessage.GetExtraValue<string>("SpecificError");
                            if (string.IsNullOrEmpty(specificError))
                            {
                                message = await requestManager.GetResultMessageByRsCode(2986);
                                dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
                            }
                            else
                            {
                                dispatcherMessage.EndPointResponse = specificError;
                                dispatcherMessage.IsSuccessStatusCode = false;
                            }
                        }
                        SetDataInCache(dispatcherMessage, requestManager, result.ToJson());
                    }
                    else
                        await CreateFailedResult(dispatcherMessage, requestManager);
                }
                else
                    await CreateFailedResult(dispatcherMessage, requestManager);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
            }
            finally
            {
                await cacheService.ReleaseLock(LockName);
            }
        }

        private async Task CheckAccountNumberOrIban(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string customerDepositsInfo, List<object> totalAccountsExtraValue, RequestModel requestModel, string specificError)
        {
            var result = customerDepositsInfo.JsonDeserialize<CustomerDepositsInfoVO>();
            var accounts = result.DepositInfoVOs.DepositInfoLightVO.SelectMany(x => new List<string> { x.DepositNumber, x.DepositIban });
            var isValid = !totalAccountsExtraValue.Except(accounts).Any();

            if (!isValid)
            {
                if (string.IsNullOrEmpty(specificError))
                {
                    var message = await requestManager.GetResultMessageByRsCode(2986);
                    dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, message.RsCode);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = specificError;
                    dispatcherMessage.IsSuccessStatusCode = false;
                }
            }
            dispatcherMessage.IsPreMediationStep = true;
        }

        private async Task CreateFailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            Message message;
            message = await requestManager.GetResultMessageByRsCode(2987);
            dispatcherMessage.EndPointResponse = SetUnsuccessfulResult(dispatcherMessage, message.FaMessage, 0);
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

        private string SetUnsuccessfulResult(DispatcherMessage dispatcher, string message, int rsCode)
        {

            dispatcher.StatusCode = dispatcher.GetExtraValue<int?>("ErrorStatusCode") == null ? HttpStatusCode.BadRequest : (HttpStatusCode)dispatcher.GetExtraValue<int?>("ErrorStatusCode");
            dispatcher.IsSuccessStatusCode = false;

            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = message
            }.ToJson();
        }
    }
}

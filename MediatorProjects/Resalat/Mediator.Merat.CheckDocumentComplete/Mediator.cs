using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Merat.CheckDocumentComplete
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            if (requestItem.NationalId.Length != 10)
                throw new MediatorException("InvalidNationalId", 1038);

            var options = await requestManager.GetMediatorServiceOptions();
            var userName = options["MeratUserName"];
            var password = options["MeratPassword"];

            dispatcherMessage.RequestHeaders.Add("user", new string[] { userName });
            dispatcherMessage.RequestHeaders.Add("pass", new string[] { password });

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "nationalCode" , requestItem.NationalId }
            };
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (response.Data.Result != null)
                {
                    if (!string.IsNullOrEmpty(response.Data.Result.Fa))
                        await SetfailedResult(dispatcherMessage, requestManager, 1122);
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = new SuccessResult()
                        {
                            IsSuccess = true,
                            RsCode = message.RsCode,
                            Message = message.FaMessage,
                            ResultData = new ResultData()
                            {
                                Name = response.Data.Result.Name,
                                FamilyName = response.Data.Result.FamilyName,
                                NationalId = response.Data.Result.NationalCode,
                                DebtCeiling = response.Data.Result.DebtCeiling.ToSafeString(),
                                RepayMonthlyInstallment = response.Data.Result.RepayMonthlyInstallment.ToSafeString(),
                                DebtCelingExpired = response.Data.Result.DebtCelingExpired.ToSafeString(),
                                RepayMonthlyInstallmentExpired = response.Data.Result.RepayMonthlyInstallmentExpired.ToSafeString(),
                                ShamsiDate = response.Meta.ShamsiDate
                            }
                        }.ToJson();
                    }
                }
                else
                {
                    if (response.Data.Message != null && !(response.Data.Message is String))
                    {
                        var message = response.Data.Message.ToString().JsonDeserialize<Message>();

                        if (message.En.ToLower().Contains("invalid input data"))
                            await SetfailedResult(dispatcherMessage, requestManager, 1676);
                        if (message.En.ToLower().Contains("wrong username or password"))
                            await SetfailedResult(dispatcherMessage, requestManager, 1015);
                    }
                    else
                        await SetfailedResult(dispatcherMessage, requestManager, 0);
                }

                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("outflowCatch", ex);
                throw new MediatorException("OutflowExc", 0);
            }

        }

        private async Task SetfailedResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int RsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(RsCode);
            dispatcherMessage.EndPointResponse = new FailedResult()
            {
                IsSuccess = false,
                RsCode = message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}

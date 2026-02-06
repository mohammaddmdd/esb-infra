using Mediator.In.ModernBanking.TransferMoney.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using System.Net;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.TransferMoney
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateToken(dispatcherMessage);
                await ValidateTransactionId(dispatcherMessage, requestManager, requestModel.TransactionId);
                dispatcherMessage.SecondaryBodyBytes = requestModel.GenerateRequestBodyBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    unsuccessResponseModel.Message = message.FaMessage;
                    message = await requestManager.GetResultMessageByRsCode(1650);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, null, unsuccessResponseModel);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (unsuccessResponseModel.Code.ToUpper() != "INTERNAL_SERVER_ERROR")
                    {
                        message.FaMessage = unsuccessResponseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }

            dispatcherMessage.ContentType = "application/json";
        }

        #region Private methods
        private void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
        }

        private static async Task ValidateTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string transactionId)
        {
            var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(transactionId, dispatcherMessage.Client);
            if (!isSuccess)
                throw new MediatorException("Invalid transaction id format", rsCode);
        }
        #endregion
    }
}

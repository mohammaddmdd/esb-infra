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
using Mediator.In.ModernBanking.IssuePayaRequest.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Apache.NMS.ActiveMQ.Commands;

namespace Mediator.In.ModernBanking.IssuePayaRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateToken(dispatcherMessage);
                await ValidateTransactionId(requestManager, dispatcherMessage, requestModel.TransactionId);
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
                else if (dispatcherMessage.StatusCode == HttpStatusCode.GatewayTimeout)
                {
                    var unsuccessResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (unsuccessResponseModel.Code.ToUpper() != "CONNECTION_CORETIMEOUT")
                    {
                        message.FaMessage = unsuccessResponseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    AddReverseTransaction(dispatcherMessage);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    AddReverseTransaction(dispatcherMessage);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
        #region Private methods
        private void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
        }
        private static async Task ValidateTransactionId(IRequestManager requestManager, DispatcherMessage dispatcherMessage, string transactionId)
        {
            var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(transactionId, dispatcherMessage.Client);
            if (!isSuccess)
                throw new MediatorException("Invalid transaction id format", rsCode);
            dispatcherMessage.SetExtraValue("TransactionId", transactionId);
        }
        private void AddReverseTransaction(DispatcherMessage dispatcherMessage)
        {
            var transactionId = dispatcherMessage.GetExtraValue<string>("TransactionId");
            dispatcherMessage.Transactions.Add(new Transaction<ReverseJobInfo>(transactionId, dispatcherMessage.ClientId, new ReverseJobInfo(), TransactionKind.Reverse));
        }
        #endregion
    }
}
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.ModernBanking.BlockModernUserAccess
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            var authHeader = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");
            if (IsBadRequest(requestItem))
                throw new MediatorException("InvalidInputData", 1038);

            if (!string.IsNullOrEmpty(requestItem.TransactionId))
            {
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(requestItem.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTidFormat", rsCode);
            }

            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
                {
                    { "Authorization", new[] { authHeader } }
                };

            dispatcherMessage.SecondaryBodyBytes = new
            {
                requestItem.CustomerNumber,
                requestItem.Username,
                requestItem.AuthenticationMethod,
                requestItem.Subsystem,
                requestItem.Reason
            }.ToJson().ConvertToBytes();

            dispatcherMessage.HttpMethod = HttpMethodType.Delete;
            dispatcherMessage.ContentType = "application/json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await cacheService.DeleteKey("ModernBankingToken");
                    logger.MediatorOutFlowData(dispatcherMessage.EndPointResponse);
                    dispatcherMessage.MediatorIndex--;
                    return;
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code);

                    if (!string.IsNullOrEmpty(response.validations?.inputAuthenticationMethod[0]))
                    {
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, response.validations?.inputAuthenticationMethod[0]);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, response.message);
                    }
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, response.message);
                }
                else
                {
                    throw new MediatorException("UnHandledResponse", 0);
                }
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch(dispatcherMessage.EndPointResponse + "  " + dispatcherMessage.StatusCode, ex);
                throw new MediatorException("CastingEx", 0);
            }

            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }
        private string SetErrorResult(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = errorMessage
            }.ToJson();
        }

        private bool IsBadRequest(RequestModel requestItem)
        {
            return
                   !string.IsNullOrEmpty(requestItem.AuthenticationMethod.ToString())
                   && !Enum.IsDefined(typeof(AuthenticationMethod), requestItem.AuthenticationMethod) ||
                   !string.IsNullOrEmpty(requestItem.Subsystem.ToString())
                   && !Enum.IsDefined(typeof(Subsystem), requestItem.Subsystem);
        }
    }
}

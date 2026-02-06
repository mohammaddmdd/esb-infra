using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Text;
using System.Collections.Generic;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.ModernBanking.GetPassword
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            if (!string.IsNullOrEmpty(requestItem.TransactionId))
            {
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(requestItem.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                    throw new MediatorException("InvalidTidFormat", rsCode);
            }

            if (IsBadRequest(requestItem))
                throw new MediatorException("InvalidInputData", 1038);

            var modernBankingToken = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");

            if (string.IsNullOrEmpty(modernBankingToken))
            {
                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                dispatcherMessage.IsPreMediationStep = true;
            }
            else
            {
                if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                    dispatcherMessage.RequestHeaders.Add("Authorization", new[] { modernBankingToken });
                else
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { modernBankingToken };

                dispatcherMessage.SecondaryBodyBytes = new
                {
                    requestItem.CustomerNumber,
                    requestItem.Username,
                    requestItem.AuthenticationMethod,
                    requestItem.Subsystem
                }.ToJson().ConvertToBytes(); ;

                dispatcherMessage.ContentType = "application/json";
            }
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
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                    return;
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code);

                    if (!string.IsNullOrEmpty(response.validations?.inputAuthenticationMethod[0]))
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, response.validations?.inputAuthenticationMethod[0]);
                    else
                        dispatcherMessage.EndPointResponse = SetErrorResult(message, response.message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("ModernBanking", response.code);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, response.message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = SetErrorResult(message, message.FaMessage);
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
                   !Enum.IsDefined(typeof(AuthenticationMethod), requestItem.AuthenticationMethod) ||
                   !Enum.IsDefined(typeof(Subsystem), requestItem.Subsystem);
        }

    }
}

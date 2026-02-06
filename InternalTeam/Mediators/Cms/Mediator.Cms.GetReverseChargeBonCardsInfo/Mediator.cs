using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Cms.GetReverseChargeBonCardsInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(request.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(rsCode);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CMSHttpUsername"];
                var password = mediatorOptions["CMSHttpPassword"];

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                {"serviceName","getReverseChargeBonCardsInfo"},
                {"userName", username},
                {"password",password},
                {"transactionId", request.TransactionId}
                };

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            {
                try
                {
                    ResponseModel responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                    responseModel.ResultData.OrganizationName = responseModel.OrganizationName;
                    responseModel.ResultData.OrganizationCode = responseModel.OrganizationCode;
                    
                    if (message.RsCode == 1)
                    {

                        dispatcherMessage.EndPointResponse = new
                        {
                            message.RsCode,
                            IsSuccess = true,
                            responseModel.Message,
                            responseModel.ResultData,

                        }.ToJson();
                    }
                    else
                        dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, responseModel.Message);

                    dispatcherMessage.ContentType = "application/json";
                }
                catch (Exception ex)
                {
                    logger.MediatorOutFlowCatch(ex.Message, ex);
                    throw new MediatorException(ex.Message, 0);
                }
            }
        }
        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }

}

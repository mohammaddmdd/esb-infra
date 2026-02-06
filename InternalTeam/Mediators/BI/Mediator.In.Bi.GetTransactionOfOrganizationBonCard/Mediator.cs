using Mediator.In.Bi.GetTransactionOfOrganizationBonCard.Models;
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
using System.Net;

namespace Mediator.In.Bi.GetTransactionOfOrganizationBonCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                OutputRequest.Create(inputRequest, dispatcherMessage, logger);
                dispatcherMessage.EndPointModel.EndPointUri += dispatcherMessage.ApiOptions["In-BI-GetTransactionOfOrganizationBonCardKey"];
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (response == null)
                    throw new MediatorException("GetTransactionOfOrganizationBonCardResponseIsNull", 0);

                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    if (response.ResultData?.Result != null && response.ResultData.Result.Any())
                        message = await requestManager.GetResultMessageByRsCode(1);
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        response = null;
                    }
                }
                else
                {
                    message = await requestManager.GetResultMessageByRsCode(0);
                    response = null;
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
                dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
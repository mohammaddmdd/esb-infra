using Mediator.In.Cms.UpdateCustomerInfo.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Cms.UpdateCustomerInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var (isSuccess, rsCode) = await requestManager.CheckTransactionIdFormat(inputRequestModel.TransactionId, dispatcherMessage.Client);
                if (!isSuccess)
                {
                    throw new MediatorException("Invaid TransactionId", rsCode);
                }
                OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModel>();
                if (responseModel == null)
                    throw new MediatorException("UpdateCustomerInfo endpoint response is null!", 0);

                var message = await requestManager.GetThirdPartyResultMessages("cms", responseModel?.ServiceRsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
using Mediator.In.Cms.AddCardServiceItem.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Cms.AddCardServiceItem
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
                OutputRequestModel.Create(inputRequestModel, dispatcherMessage);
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = new ServiceBus.ApiGateway.Core.Business.Models.Message();
                if (responseModel.ServiceRsCode == 1)
                {
                      message = await requestManager.GetResultMessageByRsCode(1);
                }
                else
                {
                      message = await requestManager.GetThirdPartyResultMessages("CMS", responseModel.ServiceRsCode.ToSafeString());
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }
                }
                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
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

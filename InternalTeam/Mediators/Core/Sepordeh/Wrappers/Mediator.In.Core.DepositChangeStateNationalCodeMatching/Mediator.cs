using Mediator.In.Core.DepositChangeStateNationalCodeMatching.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.DepositChangeStateNationalCodeMatching
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputReq = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                if (string.IsNullOrEmpty(inputReq.NationalId))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                dispatcherMessage.SecondaryBodyBytes = new OutputRequestModel
                {
                    DepositOrIbanNumber = inputReq.DepositNumber,
                    NationalId = inputReq.NationalId,
                }.ToSafeJson().ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;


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
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (!response.IsSuccess)
                {
                    dispatcherMessage.FlowState = false; 
                    return; 
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}

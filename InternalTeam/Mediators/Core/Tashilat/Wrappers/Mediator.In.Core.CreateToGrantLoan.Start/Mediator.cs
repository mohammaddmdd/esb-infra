using Mediator.In.Core.CreateToGrantLoan.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.CreateToGrantLoan.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var hasValue = dispatcherMessage.StaticValues.TryGetValue(key: "Esb-In-CreateToGrantLoanWhiteCustomer", out string isWhiteCustomer);
                
                if (!string.IsNullOrWhiteSpace(inputRequestModel.RequestNumberForSamat) && hasValue && isWhiteCustomer.ToSafeBool())
                {
                    dispatcherMessage.SecondaryBodyBytes = new
                    {
                        TraceNumber = inputRequestModel.RequestNumberForSamat
                    }.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                }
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
                if (!responseModel.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = responseModel.ToSafeJson();
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}

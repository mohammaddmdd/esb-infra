using Mediator.In.Core.SearchCustomerAddress.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.SearchCustomerAddress.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var searchRealCustomerByNationalCode = dispatcherMessage.GetExtraValue<string>($"ResultData");
                var searchCustomerByNumber = dispatcherMessage.GetExtraValue<string>($"resultMessage");

                if (!string.IsNullOrEmpty(searchRealCustomerByNationalCode))
                {
                    var serializedResult = searchRealCustomerByNationalCode.JsonDeserialize<ResponseModel>();
                    dispatcherMessage.EndPointResponse = ResultModel.Set(serializedResult);
                }
                else if (!string.IsNullOrEmpty(searchCustomerByNumber))
                {
                    var serializedResult = searchCustomerByNumber.JsonDeserialize<ResponseModel>();
                    dispatcherMessage.EndPointResponse = ResultModel.Set(serializedResult);
                }
                else
                    throw new MediatorException("GetExtraValue is null.", 0);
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
    }
}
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

namespace Mediator.Core.GetCustomerShahabId.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                if (string.IsNullOrEmpty(requestModel.CustomerNumber) && string.IsNullOrEmpty(requestModel.NationalId))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                    dispatcherMessage.FlowState = false;
                    return;
                }

                if (!string.IsNullOrEmpty(requestModel.CustomerNumber))
                {
                    if (!string.IsNullOrEmpty(requestModel.NationalId))
                        dispatcherMessage.SetExtraValue("NationalId", requestModel.NationalId);

                    dispatcherMessage.SetExtraValue("CustomerNumber", requestModel.CustomerNumber);
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.SearchCustomerByNumber");
                }
                else
                    dispatcherMessage.SetExtraValue("NationalId", requestModel.NationalId);

            }
            catch (MediatorException)
            {
              throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowException", ex);
                throw new MediatorException("InflowException", 0);
            }
        }
    }
}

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

namespace Mediator.FanapPayment.ChargePurchase.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var registerResponse = dispatcherMessage.GetExtraValue<string>("RayanMehrRegisterResponse");
                if (string.IsNullOrEmpty(registerResponse))
                    throw new MediatorException("EmptyExtraValue", 0);

                var response = registerResponse.JsonDeserialize<RegisterResponseModel>();

                if (!response.IsSuccess)
                {
                    dispatcherMessage.EndPointResponse = new
                    {
                        invoiceId = inputItem.InvoiceId,
                        responseCode = "-2",
                        responseMessage = "Error On Request Parameters",
                    }.ToJson();
                    return;
                }

                dispatcherMessage.EndPointResponse = new
                {
                    transactionId = response.ResultData.EChargeId,
                    invoiceId = inputItem.InvoiceId,
                    responseCode = "0",
                    responseMessage = "Success"
                }.ToJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("inflowExc", ex);
                throw new MediatorException("InflowExc", 0);
            }
        }
    }
}

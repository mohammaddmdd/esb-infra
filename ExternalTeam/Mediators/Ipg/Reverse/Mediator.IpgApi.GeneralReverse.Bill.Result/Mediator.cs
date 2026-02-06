using Mediator.IpgApi.GeneralReverse.Bill.Result.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.IpgApi.GeneralReverse.Bill.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestBody = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.IPGAPI.GENERALREVERSE");
                var internalRequest = requestBody?.JsonDeserialize<InputRequest>();

                if (internalRequest==null)
                    throw new MediatorException("InputNull", 1038);

                var reverseObj = BillPaymentTransaction.Set(internalRequest);
               
                dispatcherMessage.Transactions.Add(new Transaction<BillPaymentTransaction>(null, dispatcherMessage.ClientId, reverseObj, TransactionKind.BillPaymentReverse)
                {
                    ExtraData = internalRequest.ResultData.TransactionId,
                    RsCode=internalRequest.RsCode                    
                });
                dispatcherMessage.EndPointResponse = requestBody;
                dispatcherMessage.IsPreMediationStep = true;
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
    }
}

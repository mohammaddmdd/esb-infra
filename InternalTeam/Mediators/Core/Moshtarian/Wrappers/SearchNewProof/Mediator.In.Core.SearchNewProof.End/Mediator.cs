using Mediator.In.Core.SearchNewProof.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchNewProof.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.ContentType = "application/json";
                var searchNewProofResponse = dispatcherMessage.GetExtraValue<string>("SearchNewProofResponse");
                var inquiryOnlineDepositNumberResponse = dispatcherMessage.GetExtraValue<string>("InquiryOnlineDepositNumberResponse");

                var mainResult = searchNewProofResponse.JsonDeserialize<SearchNewProofResultModel>();
                var inquiryOnlineResult = inquiryOnlineDepositNumberResponse.JsonDeserialize<InquiryOnlineDepositNumberResultModel>();
                if (inquiryOnlineResult.IsSuccess)
                    mainResult.ResultData.OnlineDepositNumbers = inquiryOnlineResult.ResultData.Select(x => x.DepositNumber).ToList();
                dispatcherMessage.EndPointResponse = mainResult.ToSafeJson();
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

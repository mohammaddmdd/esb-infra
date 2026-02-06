using Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models.SubModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var satnaResultStr = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.TRANSFERSATNAREQUEST");
                var satnaResult = satnaResultStr?.JsonDeserialize<SatnaResult>();
                var saftehResult = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.SAFTEH.FINALIZEPUBLISHREQUESTPROMISSORY").JsonDeserialize<SaftehResult>();
                dispatcherMessage.EndPointResponse = Models.Result.Set(saftehResult, satnaResult).ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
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
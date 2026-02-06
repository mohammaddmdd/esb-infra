using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.PromissoryFinalize.Result.Shared;
using Mediator.Ex.Safteh.PromissoryFinalize.Result.Models;
using EsbResult = Mediator.Ex.Safteh.PromissoryFinalize.Result.Models.Result;

//ESBEX-2753
namespace Mediator.Ex.Safteh.PromissoryFinalize.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var satnaInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferSatnaRequest}")?.JsonDeserialize<SatnaInputRequest>();
                var saftehInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.RequestFinalize}")?.JsonDeserialize<SaftehInputRequest>();
                
                dispatcherMessage.EndPointResponse = EsbResult.Set(saftehInputRequest, satnaInputRequest).ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message,(int)RsCodeType.UnknownError);
            }
        }
    }
}
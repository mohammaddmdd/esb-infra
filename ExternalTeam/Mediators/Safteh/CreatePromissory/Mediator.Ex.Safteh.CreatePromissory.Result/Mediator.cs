using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Ex.Safteh.CreatePromissory.Result.Shared;
using Mediator.Ex.Safteh.CreatePromissory.Result.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using EsbResult = Mediator.Ex.Safteh.CreatePromissory.Result.Models.Result;

namespace Mediator.Ex.Safteh.CreatePromissory.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var unsignedIssuePdfInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.UnsignedIssuePdf}")?.JsonDeserialize<UnsignedIssuePdfInputRequest>();
                var createPromissoryInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.CreatePromissory}")?.JsonDeserialize<CreatePromissoryInputRequest>();

                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                var result = EsbResult.Create(message, unsignedIssuePdfInputRequest, createPromissoryInputRequest);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Shared;
using Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard.Models;

//ESBEX-3380
namespace Mediator.Proxy.SabteAhval.GetPersonImageWithoutNationalCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.GsbAddress, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    var outputRequest = OutputRequest.Create(inputRequest);
                    dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("ResponseIsEmpty", (int)RsCodeType.UnknownError);

                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase) ||
                    dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.GsbAddress, StringComparison.OrdinalIgnoreCase)
                   )
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);
                    var result = Result.Create(response);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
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
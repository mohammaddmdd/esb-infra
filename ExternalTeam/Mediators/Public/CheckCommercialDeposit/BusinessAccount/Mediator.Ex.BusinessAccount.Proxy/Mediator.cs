using Mediator.Ex.BusinessAccount.Proxy.Extensions;
using Mediator.Ex.BusinessAccount.Proxy.Helpers;
using Mediator.Ex.BusinessAccount.Proxy.Models;
using Mediator.Ex.BusinessAccount.Proxy.Shares;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.BusinessAccount.Proxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var uriSegments = dispatcherMessage.RequestResponse?.RequestUri?.Segments;

                if (uriSegments == null || !uriSegments.Any() || uriSegments.Count() != 4)
                    throw new MediatorException("InvalidUrl", (int)RsCodeType.UnknownError);

                var inputRequest = InputRequest.Set(uriSegments);
                inputRequest.Validate();

                var podIbanPattern = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PodIbanPattern); 
                var isPodIban = inputRequest.ShebaID.IsPodIban(podIbanPattern);
                                
                var outputRequest = OutputRequest.Create(inputRequest);

                string endpointConfig = null;
                if (isPodIban)
                    endpointConfig = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PodUri);
                else
                    endpointConfig = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.CoreUri);


                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.SetEndPoint(endpointConfig, true);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}

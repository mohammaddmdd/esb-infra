using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.SabteAhval.GetPersonImage.Models;
using Mediator.Proxy.SabteAhval.GetPersonImage.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Linq;

//ESBEX-2869, 3380
namespace Mediator.Proxy.SabteAhval.GetPersonImage
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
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

                var uri = dispatcherMessage.EndPointModel.EndPointUri;
                if (uri.Contains(MediatorConst.SitaadURI, StringComparison.OrdinalIgnoreCase) || uri.Contains(MediatorConst.NixURI, StringComparison.OrdinalIgnoreCase))
                {                    
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                    if (response is null)
                        throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);                                                          
                    else if (response.RsCode == (int)RsCodeType.InvalidServerResponse)
                        dispatcherMessage.EndPointResponse = FailedResult.Set(await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).ToSafeJson();
                    else
                        dispatcherMessage.EndPointResponse = SuccessResult.Set(response).ToSafeJson();

                    dispatcherMessage.ContentType = "application/json";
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
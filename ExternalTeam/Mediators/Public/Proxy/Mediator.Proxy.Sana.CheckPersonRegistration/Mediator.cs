using Mediator.Proxy.Sana.CheckPersonRegisteration.Shared;
using Mediator.Proxy.Sana.CheckPersonRegisteration.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;


namespace Mediator.Proxy.Sana.CheckPersonRegisteration
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                var inputRequest = JsonConvert.DeserializeObject<object>(body)?.ToSafeString().JsonDeserialize<InputRequest>();
                dispatcherMessage.SecondaryBodyBytes = inputRequest.ToSafeJson().ConvertToBytes();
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
                if (dispatcherMessage.EndPointModel.EndPointUri.Contains(MediatorConst.SitaadAddress, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                        throw new MediatorException("ProxyResponseIsEmpty", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);

                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>() ?? throw new MediatorException("ProxyResponseIsNull", (await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError)).RsCode);

                    Result result;
                    var moduleSection = dispatcherMessage.ModuleSection;
                    if (moduleSection.Equals(MediatorConst.Sana, StringComparison.OrdinalIgnoreCase))
                        result = SanaResult.Set(response);
                    else
                        result = SitaadResult.Set(response);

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
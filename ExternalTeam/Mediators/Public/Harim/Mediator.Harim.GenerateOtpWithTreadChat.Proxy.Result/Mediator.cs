using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Shares;
using Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models;
using ESBResult = Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models.Result;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var proxyResult = dispatcherMessage.GetExtraValue<string>($"{GenerateOtpProxyResultConst.Response}-{GenerateOtpProxyResultConst.ProxyV2MediatorName}");

                if (string.IsNullOrWhiteSpace(proxyResult))
                    throw new MediatorException("endpoint is null", (int)RsCodeType.UnknownError);

                var response = proxyResult.JsonDeserialize<Response>();
                var message = response.ResultData != null && response.ResultData.Any(r => r.IsSuccess)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                var result = ESBResult.Create(message);

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = GenerateOtpProxyResultConst.JsonContentType;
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
    }
}

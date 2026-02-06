using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Proxy.SmsSwitch.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Result = Mediator.Proxy.SmsSwitch.Models.Result;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Proxy.SmsSwitch
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.BodyBytes.ConvertToString();
                if (string.IsNullOrEmpty(body))
                    throw new MediatorException("InputNull", 1038);

                body = body.StartsWith('[') ? body : '[' + body + ']';

                if (dispatcherMessage.ApiOptions.TryGetValue(MediatorConst.TestMode, out var testMode) && !string.IsNullOrWhiteSpace(testMode) && testMode.ToSafeBool())
                {
                    var result = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success));
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
                else
                {
                    var smsSenderKind = dispatcherMessage.ApiOptions[MediatorConst.SmsSenderKind];
                    var path = dispatcherMessage.StaticValues.GetValue(smsSenderKind);
                    dispatcherMessage.SetEndPoint(uri: path, append: true);
                    dispatcherMessage.SecondaryBodyBytes = body.ConvertToBytes();
                }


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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSyncQueueRequest)
                {
                    var result = Result.CreateSuccess(await requestManager.GetResultMessageByRsCode((int)RsCodeType.Success));
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                    dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
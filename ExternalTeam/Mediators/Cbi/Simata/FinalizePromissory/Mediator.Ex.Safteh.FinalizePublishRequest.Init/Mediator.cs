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
using Mediator.Ex.Safteh.FinalizePublishRequest.Init.Models;
using Mediator.Ex.Safteh.FinalizePublishRequest.Init.Shares;

namespace Mediator.Ex.Safteh.FinalizePublishRequest.Init
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue(MediatorConst.SsoDisplayData, out var ssoDisplayData))
                    inputRequest.DataToBeDisplayed = ssoDisplayData;

                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSignMediator}", outputRequest.ToSafeJson());
                dispatcherMessage.IsPreMediationStep = true;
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
    }
}

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.DeleteRequest.Init.Shares;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Safteh.DeleteRequest.Init.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ex.Safteh.DeleteRequest.Init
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
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.BankSignMediator}", outputRequest.ToSafeJson());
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

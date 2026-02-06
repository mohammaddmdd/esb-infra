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
using Mediator.Ex.Safteh.EndorsementFinalize.Init.Models;
using Mediator.Ex.Safteh.EndorsementFinalize.Init.Shared;

namespace Mediator.Ex.Safteh.EndorsementFinalize.Init
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) && dispatcherMessage.StaticValues.TryGetValue(SimataConst.SsoBankSignDisplayData, out var ssoDisplayData))
                    inputRequest.DataToBeDisplayed = ssoDisplayData;

                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.SetExtraValue($"REQUEST-{SimataConst.BankSign}", outputRequest.ToSafeJson());
                dispatcherMessage.ContentType = SimataConst.JsonContentType;
                dispatcherMessage.IsPreMediationStep = true;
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
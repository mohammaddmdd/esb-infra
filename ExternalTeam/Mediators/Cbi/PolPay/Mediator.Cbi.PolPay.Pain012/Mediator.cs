using HeaderHelper = Mediator.Cbi.PolPay.Pain012.Helpers.HeaderHelper;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Cbi.PolPay.Pain012.Shared;
using Mediator.Cbi.PolPay.Pain012.Models;
using Microsoft.Extensions.Logging;

//ESBEX-3324
namespace Mediator.Cbi.PolPay.Pain012
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.MessageType, MediatorConst.Pain012 },
                    { MediatorConst.MessageId, inputRequest.MessageIdentification }
                };
                HeaderHelper.AddRequestHeaders(dispatcherMessage, headers);

                var outputRequest = OutputRequest.Create(inputRequest);
                dispatcherMessage.SetExtraValue(MediatorConst.PaymentXmlRequest, outputRequest);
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

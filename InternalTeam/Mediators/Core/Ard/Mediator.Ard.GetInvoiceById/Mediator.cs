using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Ard.GetInvoiceByTokenId
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<GetInvoiceByTokenIdRequest>();

                var invoice = await cacheService.GetInvoiceByToken(requestItem.TokenId);
                if (invoice == null)
                    throw new MediatorException("Allowed payment time is over.", 1074);

                var resultMessage = await requestManager.GetResultMessageByRsCode(1);
                var result = new GetInvoiceByTokenIdResult
                {
                    IsSuccess = true,
                    Message = resultMessage.FaMessage,
                    RsCode = resultMessage.RsCode,
                    ResultData = invoice
                };

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.EndPointResponse = result.ToJson();
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex.Message, ex);
                throw new MediatorException(ex.Message, ex.RsCode);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}

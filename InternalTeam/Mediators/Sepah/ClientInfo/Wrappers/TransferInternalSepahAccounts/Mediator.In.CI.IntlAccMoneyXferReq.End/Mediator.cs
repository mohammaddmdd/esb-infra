using Mediator.In.CI.IntlAccMoneyXferReq.End.Helpers;
using Mediator.In.CI.IntlAccMoneyXferReq.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.CI.IntlAccMoneyXferReq.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;

                string billPaymentResultValue = dispatcherMessage.GetExtraValue<string>("BillPaymentResult") ?? throw new MediatorException("BillPaymentResult is null", 0);
                var billPaymentResult = billPaymentResultValue.JsonDeserialize<BillPaymentResult>();

                var issueDocumentValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT") ?? throw new MediatorException("IssueDocument response is null", 0);
                var baseResultModel = issueDocumentValue.JsonDeserialize<BaseResultModel>();

                dispatcherMessage.EndPointResponse = Helper.GenerateTypedResponse(baseResultModel.RsCode, dispatcherMessage, billPaymentResult);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
    }
}

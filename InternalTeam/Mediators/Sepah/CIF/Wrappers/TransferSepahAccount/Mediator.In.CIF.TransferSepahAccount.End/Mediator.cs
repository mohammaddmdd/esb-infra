using Mediator.In.CIF.TransferSepahAccount.End.Helpers;
using Mediator.In.CIF.TransferSepahAccount.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.CIF.TransferSepahAccount.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var refNumber = dispatcherMessage.GetExtraValue<string>("refNumber");

                string billPaymentResultValue = dispatcherMessage.GetExtraValue<string>("BillPaymentResult") ?? throw new MediatorException("BillPaymentResult is null", 0);
                var billPaymentResult = billPaymentResultValue.JsonDeserialize<BillPaymentResult>();

                var issueDocumentValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT") ?? throw new MediatorException("IssueDocument response is null", 0);
                var baseResultModel = issueDocumentValue.JsonDeserialize<BaseResultModel>();

                dispatcherMessage.EndPointResponse = Helper.CreateSepahResult(billPaymentResult, rsCode: baseResultModel.RsCode, refNumber, dispatcherMessage);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Mediator.In.CIF.TransferSepahAccount.End failed.");
                var item = new GeneralVO
                {
                    errorMessage = exception.Message,
                    rsCode = "UNSUCCESSFUL"
                };
                dispatcherMessage.EndPointResponse = Helper.GetBadResponseString(item);
                dispatcherMessage.FlowState = false;
            }
        }
    }
}
